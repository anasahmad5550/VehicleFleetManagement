using FleetManagement.Application.Common;
using FleetManagement.Application.DTOs;
using FleetManagement.Domain.Entities;

namespace FleetManagement.Application.Abstractions;

public interface IVehicleRepository
{
    Task<PagedResult<Vehicle>> GetPagedAsync(VehicleQueryParams query, CancellationToken ct = default);
    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> VinExistsAsync(string vin, Guid? excludeId = null, CancellationToken ct = default);
    Task AddAsync(Vehicle vehicle, CancellationToken ct = default);
    void Update(Vehicle vehicle);
    void Remove(Vehicle vehicle);
}
