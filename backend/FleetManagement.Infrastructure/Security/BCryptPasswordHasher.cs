using FleetManagement.Application.Abstractions;

namespace FleetManagement.Infrastructure.Security;

/// <summary>Password hashing backed by BCrypt (work factor 12).</summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

    public bool Verify(string password, string passwordHash) =>
        BCrypt.Net.BCrypt.Verify(password, passwordHash);
}
