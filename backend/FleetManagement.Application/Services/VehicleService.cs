using FleetManagement.Application.Abstractions;
using FleetManagement.Application.Common;
using FleetManagement.Application.DTOs;
using FleetManagement.Application.Mapping;

namespace FleetManagement.Application.Services;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _vehicles;
    private readonly IUnitOfWork _unitOfWork;

    public VehicleService(IVehicleRepository vehicles, IUnitOfWork unitOfWork)
    {
        _vehicles = vehicles;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<VehicleDto>> GetVehiclesAsync(VehicleQueryParams query, CancellationToken ct = default)
    {
        var page = await _vehicles.GetPagedAsync(query, ct);
        var items = page.Items.Select(v => v.ToDto()).ToList();
        return new PagedResult<VehicleDto>(items, page.TotalCount, page.Page, page.PageSize);
    }

    public async Task<VehicleDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var vehicle = await _vehicles.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Vehicle '{id}' was not found.");
        return vehicle.ToDto();
    }

    public async Task<VehicleDto> CreateAsync(CreateVehicleDto dto, CancellationToken ct = default)
    {
        var entity = dto.ToEntity();

        if (await _vehicles.VinExistsAsync(entity.Vin, null, ct))
            throw new ConflictException($"A vehicle with VIN '{entity.Vin}' already exists.");

        await _vehicles.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<VehicleDto> UpdateAsync(Guid id, UpdateVehicleDto dto, CancellationToken ct = default)
    {
        var entity = await _vehicles.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Vehicle '{id}' was not found.");

        var newVin = dto.Vin.Trim().ToUpperInvariant();
        if (await _vehicles.VinExistsAsync(newVin, id, ct))
            throw new ConflictException($"A vehicle with VIN '{newVin}' already exists.");

        entity.ApplyUpdate(dto);
        _vehicles.Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _vehicles.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Vehicle '{id}' was not found.");

        _vehicles.Remove(entity);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
