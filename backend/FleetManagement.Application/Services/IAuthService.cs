using FleetManagement.Application.DTOs;

namespace FleetManagement.Application.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<UserDto> GetByEmailAsync(string email, CancellationToken ct = default);
}
