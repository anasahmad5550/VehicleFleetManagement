using FleetManagement.Domain.Entities;
using FleetManagement.Domain.Enums;

namespace FleetManagement.Tests.Helpers;

/// <summary>Creates consistent test objects so test data stays DRY.</summary>
internal static class VehicleFactory
{
    public static Vehicle CreateCamry(string vin = "JT2BF22K1W0123456") => new()
    {
        Id = Guid.NewGuid(),
        Make = "Toyota",
        Model = "Camry",
        Year = 2023,
        VehicleType = VehicleType.Sedan,
        Color = "Silver",
        Vin = vin,
        Mileage = 18250,
        FuelType = FuelType.Petrol,
        Status = VehicleStatus.Available,
        Price = 24500.00m
    };

    public static User CreateAdminUser(string passwordHash = "$2a$12$fakehash") => new()
    {
        Id = Guid.NewGuid(),
        FullName = "Fleet Administrator",
        Email = "admin@fleet.com",
        PasswordHash = passwordHash
    };
}
