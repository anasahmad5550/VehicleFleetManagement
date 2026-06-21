using FleetManagement.Application.Common;
using FleetManagement.Application.DTOs;
using FleetManagement.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FleetManagement.API.Controllers;

[ApiController]
[Authorize]
[Route("api/vehicles")]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicles;

    public VehiclesController(IVehicleService vehicles) => _vehicles = vehicles;

    [HttpGet]
    public async Task<ActionResult<PagedResult<VehicleDto>>> GetAll([FromQuery] VehicleQueryParams query, CancellationToken ct)
    {
        var result = await _vehicles.GetVehiclesAsync(query, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VehicleDto>> GetById(Guid id, CancellationToken ct)
    {
        var vehicle = await _vehicles.GetByIdAsync(id, ct);
        return Ok(vehicle);
    }

    [HttpPost]
    public async Task<ActionResult<VehicleDto>> Create(CreateVehicleDto dto, CancellationToken ct)
    {
        var created = await _vehicles.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VehicleDto>> Update(Guid id, UpdateVehicleDto dto, CancellationToken ct)
    {
        var updated = await _vehicles.UpdateAsync(id, dto, ct);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _vehicles.DeleteAsync(id, ct);
        return NoContent();
    }
}
