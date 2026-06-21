using FleetManagement.Domain.Common;
using FleetManagement.Domain.Enums;

namespace FleetManagement.Domain.Entities;

/// <summary>
/// A vehicle in the managed fleet. Holds exactly the ten properties required by the spec.
/// </summary>
public class Vehicle : BaseEntity
{
    /// <summary>1. Manufacturer, e.g. Toyota, Honda, Ford, BMW.</summary>
    public string Make { get; set; } = string.Empty;

    /// <summary>2. Model name, e.g. Camry, Civic, F-150, 3 Series.</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>3. Manufacturing year (four-digit integer, e.g. 2024).</summary>
    public int Year { get; set; }

    /// <summary>4. Body style (Sedan, SUV, Truck, Coupe, Van).</summary>
    public VehicleType VehicleType { get; set; }

    /// <summary>5. Exterior color, e.g. Black, White, Silver, Red, Blue.</summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>6. Vehicle Identification Number — must be unique.</summary>
    public string Vin { get; set; } = string.Empty;

    /// <summary>7. Odometer reading in kilometers.</summary>
    public int Mileage { get; set; }

    /// <summary>8. Fuel source (Petrol, Diesel, Electric, Hybrid).</summary>
    public FuelType FuelType { get; set; }

    /// <summary>9. Lifecycle status (Available, Sold, Maintenance).</summary>
    public VehicleStatus Status { get; set; }

    /// <summary>10. Monetary value in USD (e.g. 24500.00).</summary>
    public decimal Price { get; set; }
}
