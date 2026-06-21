using FleetManagement.Domain.Common;

namespace FleetManagement.Domain.Entities;

/// <summary>
/// An application user able to authenticate and manage the fleet.
/// </summary>
public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;

    /// <summary>Unique login identifier.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Securely hashed password (BCrypt). The plaintext is never stored.</summary>
    public string PasswordHash { get; set; } = string.Empty;
}
