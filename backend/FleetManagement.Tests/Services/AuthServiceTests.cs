using FleetManagement.Application.Abstractions;
using FleetManagement.Application.Common;
using FleetManagement.Application.DTOs;
using FleetManagement.Application.Services;
using FleetManagement.Domain.Entities;
using FleetManagement.Tests.Helpers;
using FluentAssertions;
using Moq;

namespace FleetManagement.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IPasswordHasher> _hasherMock = new();
    private readonly Mock<IJwtTokenService> _jwtMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly AuthService _sut;

    private static readonly DateTime FakeExpiry = DateTime.UtcNow.AddHours(2);
    private const string FakeToken = "jwt.token.string";

    public AuthServiceTests()
    {
        _jwtMock.Setup(j => j.CreateToken(It.IsAny<User>())).Returns((FakeToken, FakeExpiry));
        _sut = new AuthService(_userRepoMock.Object, _hasherMock.Object, _jwtMock.Object, _uowMock.Object);
    }

    // ── Register ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task RegisterAsync_NewEmail_CreatesUserAndReturnsToken()
    {
        _userRepoMock.Setup(r => r.EmailExistsAsync("new@test.com", default)).ReturnsAsync(false);
        _hasherMock.Setup(h => h.Hash("Secret@1")).Returns("$2a$12$hashed");

        var result = await _sut.RegisterAsync(new RegisterRequest
        {
            FullName = "New User",
            Email = "new@test.com",
            Password = "Secret@1"
        });

        result.Token.Should().Be(FakeToken);
        result.User.Email.Should().Be("new@test.com");
        _userRepoMock.Verify(r => r.AddAsync(
            It.Is<User>(u => u.Email == "new@test.com" && u.PasswordHash == "$2a$12$hashed"),
            default), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ExistingEmail_ThrowsConflictException()
    {
        _userRepoMock.Setup(r => r.EmailExistsAsync("existing@test.com", default)).ReturnsAsync(true);

        Func<Task> act = () => _sut.RegisterAsync(new RegisterRequest
        {
            FullName = "Dupe", Email = "existing@test.com", Password = "pass"
        });

        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*existing@test.com*");
        _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>(), default), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_NormalizesEmailToLowercase()
    {
        _userRepoMock.Setup(r => r.EmailExistsAsync("upper@test.com", default)).ReturnsAsync(false);
        _hasherMock.Setup(h => h.Hash(It.IsAny<string>())).Returns("hash");

        await _sut.RegisterAsync(new RegisterRequest
        {
            FullName = "Upper", Email = "UPPER@TEST.COM", Password = "pass"
        });

        _userRepoMock.Verify(r => r.AddAsync(
            It.Is<User>(u => u.Email == "upper@test.com"),
            default), Times.Once);
    }

    // ── Login ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task LoginAsync_CorrectCredentials_ReturnsToken()
    {
        var user = VehicleFactory.CreateAdminUser("$2a$12$hash");
        _userRepoMock.Setup(r => r.GetByEmailAsync("admin@fleet.com", default)).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("Test@123", "$2a$12$hash")).Returns(true);

        var result = await _sut.LoginAsync(new LoginRequest
        {
            Email = "admin@fleet.com",
            Password = "Test@123"
        });

        result.Token.Should().Be(FakeToken);
        result.ExpiresAtUtc.Should().Be(FakeExpiry);
        result.User.FullName.Should().Be("Fleet Administrator");
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsAuthenticationException()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), default)).ReturnsAsync((User?)null);

        Func<Task> act = () => _sut.LoginAsync(new LoginRequest { Email = "ghost@x.com", Password = "p" });

        await act.Should().ThrowAsync<AuthenticationException>()
            .WithMessage("Invalid email or password.");
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsAuthenticationException()
    {
        var user = VehicleFactory.CreateAdminUser("$2a$12$hash");
        _userRepoMock.Setup(r => r.GetByEmailAsync("admin@fleet.com", default)).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("WrongPass", "$2a$12$hash")).Returns(false);

        Func<Task> act = () => _sut.LoginAsync(new LoginRequest
        {
            Email = "admin@fleet.com",
            Password = "WrongPass"
        });

        await act.Should().ThrowAsync<AuthenticationException>()
            .WithMessage("Invalid email or password.");
    }

    [Fact]
    public async Task LoginAsync_NormalizesEmailBeforeLookup()
    {
        var user = VehicleFactory.CreateAdminUser("$2a$12$hash");
        _userRepoMock.Setup(r => r.GetByEmailAsync("admin@fleet.com", default)).ReturnsAsync(user);
        _hasherMock.Setup(h => h.Verify("Test@123", "$2a$12$hash")).Returns(true);

        // Send mixed-case email; lookup must normalise before hitting repo.
        await _sut.LoginAsync(new LoginRequest { Email = "ADMIN@FLEET.COM", Password = "Test@123" });

        _userRepoMock.Verify(r => r.GetByEmailAsync("admin@fleet.com", default), Times.Once);
    }

    // ── GetByEmailAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task GetByEmailAsync_ExistingUser_ReturnsUserDto()
    {
        var user = VehicleFactory.CreateAdminUser();
        _userRepoMock.Setup(r => r.GetByEmailAsync("admin@fleet.com", default)).ReturnsAsync(user);

        var result = await _sut.GetByEmailAsync("admin@fleet.com");

        result.Email.Should().Be("admin@fleet.com");
        result.FullName.Should().Be("Fleet Administrator");
    }

    [Fact]
    public async Task GetByEmailAsync_MissingUser_ThrowsNotFoundException()
    {
        _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>(), default)).ReturnsAsync((User?)null);

        Func<Task> act = () => _sut.GetByEmailAsync("nobody@x.com");

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
