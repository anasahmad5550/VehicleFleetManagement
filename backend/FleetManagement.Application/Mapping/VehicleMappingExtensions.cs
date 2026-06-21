using FleetManagement.Application.DTOs;
using FleetManagement.Domain.Entities;

namespace FleetManagement.Application.Mapping;

/// <summary>Lightweight manual mapping between Vehicle entities and DTOs.</summary>
public static class VehicleMappingExtensions
{
    public static VehicleDto ToDto(this Vehicle v) => new()
    {
        Id = v.Id,
        Make = v.Make,
        Model = v.Model,
        Year = v.Year,
        VehicleType = v.VehicleType,
        Color = v.Color,
        Vin = v.Vin,
        Mileage = v.Mileage,
        FuelType = v.FuelType,
        Status = v.Status,
        Price = v.Price
    };

    public static Vehicle ToEntity(this CreateVehicleDto dto) => new()
    {
        Make = dto.Make.Trim(),
        Model = dto.Model.Trim(),
        Year = dto.Year,
        VehicleType = dto.VehicleType,
        Color = dto.Color.Trim(),
        Vin = dto.Vin.Trim().ToUpperInvariant(),
        Mileage = dto.Mileage,
        FuelType = dto.FuelType,
        Status = dto.Status,
        Price = dto.Price
    };

    public static void ApplyUpdate(this Vehicle entity, UpdateVehicleDto dto)
    {
        entity.Make = dto.Make.Trim();
        entity.Model = dto.Model.Trim();
        entity.Year = dto.Year;
        entity.VehicleType = dto.VehicleType;
        entity.Color = dto.Color.Trim();
        entity.Vin = dto.Vin.Trim().ToUpperInvariant();
        entity.Mileage = dto.Mileage;
        entity.FuelType = dto.FuelType;
        entity.Status = dto.Status;
        entity.Price = dto.Price;
        entity.UpdatedAtUtc = DateTime.UtcNow;
    }
}
