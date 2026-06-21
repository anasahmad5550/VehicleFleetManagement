using FleetManagement.Application.Abstractions;
using FleetManagement.Application.Common;
using FleetManagement.Application.DTOs;
using FleetManagement.Application.Services;
using FleetManagement.Domain.Entities;
using FleetManagement.Tests.Helpers;
using FluentAssertions;
using Moq;

namespace FleetManagement.Tests.Services;

public class VehicleServiceTests
{
    private readonly Mock<IVehicleRepository> _repoMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly VehicleService _sut;

    public VehicleServiceTests()
    {
        _sut = new VehicleService(_repoMock.Object, _uowMock.Object);
    }

    // ── GetVehiclesAsync ──────────────────────────────────────────────────────

    [Fact]
    public async Task GetVehiclesAsync_ReturnsMappedPagedResult()
    {
        var vehicle = VehicleFactory.CreateCamry();
        var query = new VehicleQueryParams { Page = 1, PageSize = 6 };
        _repoMock.Setup(r => r.GetPagedAsync(query, default))
            .ReturnsAsync(new PagedResult<Vehicle>([vehicle], 1, 1, 6));

        var result = await _sut.GetVehiclesAsync(query);

        result.Items.Should().HaveCount(1);
        result.Items[0].Make.Should().Be("Toyota");
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetVehiclesAsync_EmptyList_ReturnsZeroItems()
    {
        var query = new VehicleQueryParams { Page = 1, PageSize = 6 };
        _repoMock.Setup(r => r.GetPagedAsync(query, default))
            .ReturnsAsync(new PagedResult<Vehicle>([], 0, 1, 6));

        var result = await _sut.GetVehiclesAsync(query);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    // ── GetByIdAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsDto()
    {
        var vehicle = VehicleFactory.CreateCamry();
        _repoMock.Setup(r => r.GetByIdAsync(vehicle.Id, default)).ReturnsAsync(vehicle);

        var result = await _sut.GetByIdAsync(vehicle.Id);

        result.Id.Should().Be(vehicle.Id);
        result.Vin.Should().Be(vehicle.Vin);
    }

    [Fact]
    public async Task GetByIdAsync_MissingId_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Vehicle?)null);

        Func<Task> act = () => _sut.GetByIdAsync(Guid.NewGuid());

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ── CreateAsync ───────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidPayload_AddsAndReturnsDto()
    {
        var dto = new CreateVehicleDto
        {
            Make = "Toyota", Model = "Camry", Year = 2023,
            VehicleType = Domain.Enums.VehicleType.Sedan,
            Color = "Silver", Vin = "JT2BF22K1W0123456", Mileage = 18250,
            FuelType = Domain.Enums.FuelType.Petrol,
            Status = Domain.Enums.VehicleStatus.Available, Price = 24500m
        };
        _repoMock.Setup(r => r.VinExistsAsync("JT2BF22K1W0123456", null, default)).ReturnsAsync(false);

        var result = await _sut.CreateAsync(dto);

        result.Make.Should().Be("Toyota");
        result.Vin.Should().Be("JT2BF22K1W0123456");
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Vehicle>(), default), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateVin_ThrowsConflictException()
    {
        var dto = new CreateVehicleDto
        {
            Make = "Ford", Model = "F150", Year = 2022,
            VehicleType = Domain.Enums.VehicleType.Truck,
            Color = "Black", Vin = "DUPLICATE00123456", Mileage = 0,
            FuelType = Domain.Enums.FuelType.Diesel,
            Status = Domain.Enums.VehicleStatus.Available, Price = 38000m
        };
        _repoMock.Setup(r => r.VinExistsAsync("DUPLICATE00123456", null, default)).ReturnsAsync(true);

        Func<Task> act = () => _sut.CreateAsync(dto);

        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*DUPLICATE00123456*");
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Vehicle>(), default), Times.Never);
    }

    // ── UpdateAsync ───────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingVehicle_UpdatesAndReturns()
    {
        var vehicle = VehicleFactory.CreateCamry();
        var dto = new UpdateVehicleDto
        {
            Make = "Toyota", Model = "Camry XSE", Year = 2023,
            VehicleType = Domain.Enums.VehicleType.Sedan,
            Color = "White", Vin = vehicle.Vin, Mileage = 20000,
            FuelType = Domain.Enums.FuelType.Petrol,
            Status = Domain.Enums.VehicleStatus.Available, Price = 26000m
        };
        _repoMock.Setup(r => r.GetByIdAsync(vehicle.Id, default)).ReturnsAsync(vehicle);
        _repoMock.Setup(r => r.VinExistsAsync(vehicle.Vin, vehicle.Id, default)).ReturnsAsync(false);

        var result = await _sut.UpdateAsync(vehicle.Id, dto);

        result.Model.Should().Be("Camry XSE");
        result.Color.Should().Be("White");
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NotFound_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Vehicle?)null);

        Func<Task> act = () => _sut.UpdateAsync(Guid.NewGuid(), new UpdateVehicleDto
        {
            Make = "x", Model = "x", Year = 2020, Color = "x", Vin = "VALIDVIN123456789",
            VehicleType = Domain.Enums.VehicleType.Sedan,
            FuelType = Domain.Enums.FuelType.Petrol,
            Status = Domain.Enums.VehicleStatus.Available, Price = 1m
        });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_VinTakenByOtherVehicle_ThrowsConflictException()
    {
        var vehicle = VehicleFactory.CreateCamry();
        var dto = new UpdateVehicleDto
        {
            Make = "Toyota", Model = "Camry", Year = 2023,
            VehicleType = Domain.Enums.VehicleType.Sedan,
            Color = "Silver", Vin = "TAKENVIN1234567", Mileage = 0,
            FuelType = Domain.Enums.FuelType.Petrol,
            Status = Domain.Enums.VehicleStatus.Available, Price = 24500m
        };
        _repoMock.Setup(r => r.GetByIdAsync(vehicle.Id, default)).ReturnsAsync(vehicle);
        _repoMock.Setup(r => r.VinExistsAsync("TAKENVIN1234567", vehicle.Id, default)).ReturnsAsync(true);

        Func<Task> act = () => _sut.UpdateAsync(vehicle.Id, dto);

        await act.Should().ThrowAsync<ConflictException>();
    }

    // ── DeleteAsync ───────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingVehicle_RemovesIt()
    {
        var vehicle = VehicleFactory.CreateCamry();
        _repoMock.Setup(r => r.GetByIdAsync(vehicle.Id, default)).ReturnsAsync(vehicle);

        await _sut.DeleteAsync(vehicle.Id);

        _repoMock.Verify(r => r.Remove(vehicle), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NotFound_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), default)).ReturnsAsync((Vehicle?)null);

        Func<Task> act = () => _sut.DeleteAsync(Guid.NewGuid());

        await act.Should().ThrowAsync<NotFoundException>();
        _repoMock.Verify(r => r.Remove(It.IsAny<Vehicle>()), Times.Never);
    }
}
