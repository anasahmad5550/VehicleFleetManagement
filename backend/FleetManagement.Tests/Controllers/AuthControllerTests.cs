using System.Security.Claims;
using FleetManagement.API.Controllers;
using FleetManagement.Application.DTOs;
using FleetManagement.Application.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FleetManagement.Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authMock = new();
    private readonly AuthController _sut;

    private static readonly AuthResponse FakeAuthResponse = new()
    {
        Token = "fake.jwt.token",
        ExpiresAtUtc = DateTime.UtcNow.AddHours(2),
        User = new UserDto { Id = Guid.NewGuid(), FullName = "Fleet Administrator", Email = "admin@fleet.com" }
    };

    public AuthControllerTests()
    {
        _sut = new AuthController(_authMock.Object);
    }

    // ── POST /api/auth/register ───────────────────────────────────────────────

    [Fact]
    public async Task Register_ValidRequest_ReturnsOkWithToken()
    {
        var req = new RegisterRequest { FullName = "New User", Email = "new@x.com", Password = "pass" };
        _authMock.Setup(a => a.RegisterAsync(req, default)).ReturnsAsync(FakeAuthResponse);

        var result = await _sut.Register(req, default);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(FakeAuthResponse);
    }

    // ── POST /api/auth/login ──────────────────────────────────────────────────

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        var req = new LoginRequest { Email = "admin@fleet.com", Password = "Test@123" };
        _authMock.Setup(a => a.LoginAsync(req, default)).ReturnsAsync(FakeAuthResponse);

        var result = await _sut.Login(req, default);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<AuthResponse>().Subject;
        body.Token.Should().Be("fake.jwt.token");
        body.User.Email.Should().Be("admin@fleet.com");
    }

    // ── GET /api/auth/me ──────────────────────────────────────────────────────

    [Fact]
    public async Task Me_AuthenticatedUser_ReturnsUserDto()
    {
        var userDto = FakeAuthResponse.User;
        _authMock.Setup(a => a.GetByEmailAsync("admin@fleet.com", default)).ReturnsAsync(userDto);

        // Simulate an authenticated ClaimsPrincipal on the controller's HttpContext.
        _sut.ControllerContext = BuildContextWithEmail("admin@fleet.com");

        var result = await _sut.Me(default);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<UserDto>().Subject;
        body.Email.Should().Be("admin@fleet.com");
        body.FullName.Should().Be("Fleet Administrator");
    }

    [Fact]
    public async Task Me_MissingEmailClaim_ReturnsUnauthorized()
    {
        // Principal with no email claim.
        _sut.ControllerContext = BuildContextWithEmail(null);

        var result = await _sut.Me(default);

        result.Result.Should().BeOfType<UnauthorizedResult>();
    }

    // ── helpers ───────────────────────────────────────────────────────────────

    private static ControllerContext BuildContextWithEmail(string? email)
    {
        var claims = email is null
            ? Array.Empty<Claim>()
            : new[] { new Claim(ClaimTypes.Email, email) };

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestScheme"));
        return new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }
}
