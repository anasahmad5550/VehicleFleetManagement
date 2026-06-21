using FleetManagement.API.Controllers;
using FleetManagement.Application.Common;
using FleetManagement.Application.DTOs;
using FleetManagement.Application.Services;
using FleetManagement.Domain.Enums;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FleetManagement.Tests.Controllers;

public class VehiclesControllerTests
{
    private readonly Mock<IVehicleService> _serviceMock = new();
    private readonly VehiclesController _sut;

    public VehiclesControllerTests()
    {
        _sut = new VehiclesController(_serviceMock.Object);
    }

    private static VehicleDto SampleDto(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(),
        Make = "Toyota", Model = "Camry", Year = 2023,
        VehicleType = VehicleType.Sedan, Color = "Silver",
        Vin = "JT2BF22K1W0123456", Mileage = 18250,
        FuelType = FuelType.Petrol, Status = VehicleStatus.Available, Price = 24500m
    };

    // ── GET /api/vehicles ─────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ReturnsOkWithPagedResult()
    {
        var query = new VehicleQueryParams { Page = 1, PageSize = 6 };
        var dto = SampleDto();
        _serviceMock.Setup(s => s.GetVehiclesAsync(query, default))
            .ReturnsAsync(new PagedResult<VehicleDto>([dto], 1, 1, 6));

        var result = await _sut.GetAll(query, default);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<PagedResult<VehicleDto>>().Subject;
        body.Items.Should().HaveCount(1);
        body.TotalCount.Should().Be(1);
    }

    // ── GET /api/vehicles/{id} ────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_ReturnsOk()
    {
        var dto = SampleDto();
        _serviceMock.Setup(s => s.GetByIdAsync(dto.Id, default)).ReturnsAsync(dto);

        var result = await _sut.GetById(dto.Id, default);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    // ── POST /api/vehicles ────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidPayload_ReturnsCreatedAtAction()
    {
        var createDto = new CreateVehicleDto
        {
            Make = "Toyota", Model = "Camry", Year = 2023,
            VehicleType = VehicleType.Sedan, Color = "Silver",
            Vin = "JT2BF22K1W0123456", Mileage = 18250,
            FuelType = FuelType.Petrol, Status = VehicleStatus.Available, Price = 24500m
        };
        var returned = SampleDto();
        _serviceMock.Setup(s => s.CreateAsync(createDto, default)).ReturnsAsync(returned);

        var result = await _sut.Create(createDto, default);

        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(VehiclesController.GetById));
        created.Value.Should().BeEquivalentTo(returned);
    }

    // ── PUT /api/vehicles/{id} ────────────────────────────────────────────────

    [Fact]
    public async Task Update_ExistingId_ReturnsOkWithUpdated()
    {
        var id = Guid.NewGuid();
        var updateDto = new UpdateVehicleDto
        {
            Make = "Toyota", Model = "Camry XSE", Year = 2023,
            VehicleType = VehicleType.Sedan, Color = "White",
            Vin = "JT2BF22K1W0123456", Mileage = 20000,
            FuelType = FuelType.Petrol, Status = VehicleStatus.Available, Price = 26000m
        };
        var updated = SampleDto(id);
        updated.Model = "Camry XSE";
        updated.Color = "White";
        updated.Price = 26000m;
        _serviceMock.Setup(s => s.UpdateAsync(id, updateDto, default)).ReturnsAsync(updated);

        var result = await _sut.Update(id, updateDto, default);

        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var body = ok.Value.Should().BeOfType<VehicleDto>().Subject;
        body.Model.Should().Be("Camry XSE");
        body.Price.Should().Be(26000m);
    }

    // ── DELETE /api/vehicles/{id} ─────────────────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_ReturnsNoContent()
    {
        var id = Guid.NewGuid();
        _serviceMock.Setup(s => s.DeleteAsync(id, default)).Returns(Task.CompletedTask);

        var result = await _sut.Delete(id, default);

        result.Should().BeOfType<NoContentResult>();
        _serviceMock.Verify(s => s.DeleteAsync(id, default), Times.Once);
    }
}
