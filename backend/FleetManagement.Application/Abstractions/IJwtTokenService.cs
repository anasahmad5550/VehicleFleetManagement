using FleetManagement.Domain.Entities;

namespace FleetManagement.Application.Abstractions;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(User user);
}
