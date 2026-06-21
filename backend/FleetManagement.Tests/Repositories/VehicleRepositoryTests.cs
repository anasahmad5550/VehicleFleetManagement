using FleetManagement.Application.DTOs;
using FleetManagement.Domain.Entities;
using FleetManagement.Domain.Enums;
using FleetManagement.Infrastructure.Persistence;
using FleetManagement.Infrastructure.Persistence.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Tests.Repositories;

/// <summary>
/// Integration-style tests for <see cref="VehicleRepository"/> using the EF Core in-memory
/// provider. They verify the search, sort, and pagination logic end-to-end at the data layer
/// without requiring a real SQL Server instance.
/// </summary>
public class VehicleRepositoryTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly VehicleRepository _sut;

    public VehicleRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique DB per test class
            .Options;

        _db = new AppDbContext(options);
        _sut = new VehicleRepository(_db);
        SeedVehicles();
    }

    private void SeedVehicles()
    {
        _db.Vehicles.AddRange(
            Make("Toyota",  "Camry",   2023, VehicleType.Sedan,  "Silver", "VIN001", 18250, FuelType.Petrol,   VehicleStatus.Available,    24500m),
            Make("Ford",    "F-150",   2022, VehicleType.Truck,   "Black",  "VIN002", 41200, FuelType.Diesel,   VehicleStatus.Maintenance,  38900m),
            Make("Tesla",   "Model3",  2024, VehicleType.Sedan,   "White",  "VIN003",  5400, FuelType.Electric, VehicleStatus.Available,    41990m),
            Make("BMW",     "X5",      2021, VehicleType.SUV,     "Blue",   "VIN004", 52300, FuelType.Hybrid,   VehicleStatus.Sold,         47250m),
            Make("Honda",   "Odyssey", 2020, VehicleType.Van,     "Red",    "VIN005", 63800, FuelType.Petrol,   VehicleStatus.Available,    28750m)
        );
        _db.SaveChanges();
    }

    private static Vehicle Make(
        string make, string model, int year, VehicleType type,
        string color, string vin, int mileage, FuelType fuel,
        VehicleStatus status, decimal price) => new()
    {
        Make = make, Model = model, Year = year, VehicleType = type,
        Color = color, Vin = vin, Mileage = mileage, FuelType = fuel,
        Status = status, Price = price
    };

    // ── Pagination ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetPagedAsync_FirstPageOf3_Returns3Items()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams { Page = 1, PageSize = 3 });

        result.Items.Should().HaveCount(3);
        result.TotalCount.Should().Be(5);
        result.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task GetPagedAsync_SecondPageOf3_Returns2Items()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams { Page = 2, PageSize = 3 });

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(5);
    }

    [Fact]
    public async Task GetPagedAsync_PageBeyondData_ReturnsEmpty()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams { Page = 99, PageSize = 6 });

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(5);
    }

    // ── Search ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetPagedAsync_SearchByMake_FiltersCorrectly()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams { Search = "Toyota", Page = 1, PageSize = 10 });

        result.Items.Should().HaveCount(1);
        result.Items[0].Make.Should().Be("Toyota");
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetPagedAsync_SearchByModel_FiltersCorrectly()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams { Search = "Model3", Page = 1, PageSize = 10 });

        result.Items.Should().HaveCount(1);
        result.Items[0].Make.Should().Be("Tesla");
    }

    [Fact]
    public async Task GetPagedAsync_SearchByColor_FiltersCorrectly()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams { Search = "Black", Page = 1, PageSize = 10 });

        result.Items.Should().HaveCount(1);
        result.Items[0].Make.Should().Be("Ford");
    }

    [Fact]
    public async Task GetPagedAsync_SearchByVin_FiltersCorrectly()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams { Search = "VIN004", Page = 1, PageSize = 10 });

        result.Items.Should().HaveCount(1);
        result.Items[0].Make.Should().Be("BMW");
    }

    [Fact]
    public async Task GetPagedAsync_SearchNoMatch_ReturnsEmpty()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams { Search = "ZZZNOMATCH", Page = 1, PageSize = 10 });

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    // ── Sorting ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetPagedAsync_SortByPriceAsc_ReturnsCheapestFirst()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams
        {
            SortBy = "price", SortDir = "asc", Page = 1, PageSize = 10
        });

        result.Items.First().Price.Should().Be(24500m); // Toyota Camry
        result.Items.Last().Price.Should().Be(47250m);  // BMW X5
    }

    [Fact]
    public async Task GetPagedAsync_SortByPriceDesc_ReturnsMostExpensiveFirst()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams
        {
            SortBy = "price", SortDir = "desc", Page = 1, PageSize = 10
        });

        result.Items.First().Price.Should().Be(47250m); // BMW X5
    }

    [Fact]
    public async Task GetPagedAsync_SortByMakeAsc_ReturnsBMWFirst()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams
        {
            SortBy = "make", SortDir = "asc", Page = 1, PageSize = 10
        });

        result.Items.First().Make.Should().Be("BMW");
    }

    [Fact]
    public async Task GetPagedAsync_SortByYearDesc_Returns2024First()
    {
        var result = await _sut.GetPagedAsync(new VehicleQueryParams
        {
            SortBy = "year", SortDir = "desc", Page = 1, PageSize = 10
        });

        result.Items.First().Year.Should().Be(2024);
    }

    // ── VIN checks ────────────────────────────────────────────────────────────

    [Fact]
    public async Task VinExistsAsync_KnownVin_ReturnsTrue()
    {
        var exists = await _sut.VinExistsAsync("VIN001");
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task VinExistsAsync_UnknownVin_ReturnsFalse()
    {
        var exists = await _sut.VinExistsAsync("UNKNOWN99");
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task VinExistsAsync_SameVinExcludingOwner_ReturnsFalse()
    {
        var vehicle = await _db.Vehicles.FirstAsync(v => v.Vin == "VIN001");
        var exists = await _sut.VinExistsAsync("VIN001", vehicle.Id);
        exists.Should().BeFalse(); // owner excluded → not a conflict
    }

    [Fact]
    public async Task VinExistsAsync_SameVinUsedByOtherVehicle_ReturnsTrue()
    {
        var vehicleA = await _db.Vehicles.FirstAsync(v => v.Vin == "VIN001");
        var vehicleB = await _db.Vehicles.FirstAsync(v => v.Vin == "VIN002");

        // Checking "does VIN001 conflict for vehicleB" — yes, owned by vehicleA.
        var exists = await _sut.VinExistsAsync("VIN001", vehicleB.Id);
        exists.Should().BeTrue();
    }

    // ── CRUD ops ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task AddAsync_NewVehicle_PersistedAfterSave()
    {
        var newVehicle = Make("Kia", "Sorento", 2022, VehicleType.SUV, "Gray", "VIN999", 0, FuelType.Hybrid, VehicleStatus.Available, 32000m);

        await _sut.AddAsync(newVehicle);
        await _db.SaveChangesAsync();

        var all = await _sut.GetPagedAsync(new VehicleQueryParams { Page = 1, PageSize = 20 });
        all.TotalCount.Should().Be(6);
        all.Items.Should().Contain(v => v.Vin == "VIN999");
    }

    [Fact]
    public async Task Remove_ExistingVehicle_GoneAfterSave()
    {
        var vehicle = await _db.Vehicles.FirstAsync(v => v.Vin == "VIN001");

        _sut.Remove(vehicle);
        await _db.SaveChangesAsync();

        var all = await _sut.GetPagedAsync(new VehicleQueryParams { Page = 1, PageSize = 20 });
        all.TotalCount.Should().Be(4);
        all.Items.Should().NotContain(v => v.Vin == "VIN001");
    }

    public void Dispose() => _db.Dispose();
}
