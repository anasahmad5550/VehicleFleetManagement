using FleetManagement.Application.Abstractions;
using FleetManagement.Domain.Entities;
using FleetManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FleetManagement.Infrastructure.Persistence;

/// <summary>
/// Applies migrations and seeds the default test user plus sample vehicles.
/// Idempotent: safe to run on every startup.
/// </summary>
public static class DbSeeder
{
    public const string TestUserEmail = "admin@fleet.com";
    public const string TestUserPassword = "Test@123";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.MigrateAsync(ct);

        if (!await db.Users.AnyAsync(ct))
        {
            db.Users.Add(new User
            {
                FullName = "Fleet Administrator",
                Email = TestUserEmail,
                PasswordHash = hasher.Hash(TestUserPassword)
            });
        }

        if (!await db.Vehicles.AnyAsync(ct))
        {
            db.Vehicles.AddRange(SampleVehicles());
        }

        await db.SaveChangesAsync(ct);
    }

    private static IEnumerable<Vehicle> SampleVehicles() => new[]
    {
        new Vehicle
        {
            Make = "Toyota", Model = "Camry", Year = 2023, VehicleType = VehicleType.Sedan,
            Color = "Silver", Vin = "JT2BF22K1W0123456", Mileage = 18250,
            FuelType = FuelType.Petrol, Status = VehicleStatus.Available, Price = 24500.00m
        },
        new Vehicle
        {
            Make = "Ford", Model = "F-150", Year = 2022, VehicleType = VehicleType.Truck,
            Color = "Black", Vin = "1FTFW1ET5DFA12345", Mileage = 41200,
            FuelType = FuelType.Diesel, Status = VehicleStatus.Maintenance, Price = 38900.00m
        },
        new Vehicle
        {
            Make = "Tesla", Model = "Model 3", Year = 2024, VehicleType = VehicleType.Sedan,
            Color = "White", Vin = "5YJ3E1EA7KF000316", Mileage = 5400,
            FuelType = FuelType.Electric, Status = VehicleStatus.Available, Price = 41990.00m
        },
        new Vehicle
        {
            Make = "BMW", Model = "X5", Year = 2021, VehicleType = VehicleType.SUV,
            Color = "Blue", Vin = "5UXCR6C09M9A12345", Mileage = 52300,
            FuelType = FuelType.Hybrid, Status = VehicleStatus.Sold, Price = 47250.00m
        },
        new Vehicle
        {
            Make = "Honda", Model = "Odyssey", Year = 2020, VehicleType = VehicleType.Van,
            Color = "Red", Vin = "5FNRL6H97LB012345", Mileage = 63800,
            FuelType = FuelType.Petrol, Status = VehicleStatus.Available, Price = 28750.00m
        }
    };
}
