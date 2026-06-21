namespace FleetManagement.Application.Abstractions;

/// <summary>Commits changes tracked across repositories in a single transaction.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
