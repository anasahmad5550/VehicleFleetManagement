using FleetManagement.Application.Common;
using FleetManagement.Application.DTOs;

namespace FleetManagement.Application.Services;

public interface IVehicleService
{
    Task<PagedResult<VehicleDto>> GetVehiclesAsync(VehicleQueryParams query, CancellationToken ct = default);
    Task<VehicleDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<VehicleDto> CreateAsync(CreateVehicleDto dto, CancellationToken ct = default);
    Task<VehicleDto> UpdateAsync(Guid id, UpdateVehicleDto dto, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
