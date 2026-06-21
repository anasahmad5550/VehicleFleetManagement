using FleetManagement.Domain.Enums;

namespace FleetManagement.Application.DTOs;

/// <summary>Vehicle representation returned to clients.</summary>
public class VehicleDto
{
    public Guid Id { get; set; }
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public VehicleType VehicleType { get; set; }
    public string Color { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public int Mileage { get; set; }
    public FuelType FuelType { get; set; }
    public VehicleStatus Status { get; set; }
    public decimal Price { get; set; }
}

/// <summary>Payload to create a vehicle.</summary>
public class CreateVehicleDto
{
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public VehicleType VehicleType { get; set; }
    public string Color { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public int Mileage { get; set; }
    public FuelType FuelType { get; set; }
    public VehicleStatus Status { get; set; }
    public decimal Price { get; set; }
}

/// <summary>Payload to update an existing vehicle.</summary>
public class UpdateVehicleDto
{
    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public VehicleType VehicleType { get; set; }
    public string Color { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public int Mileage { get; set; }
    public FuelType FuelType { get; set; }
    public VehicleStatus Status { get; set; }
    public decimal Price { get; set; }
}
