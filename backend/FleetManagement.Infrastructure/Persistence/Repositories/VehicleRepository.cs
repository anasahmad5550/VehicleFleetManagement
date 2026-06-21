using System.Linq.Expressions;
using FleetManagement.Application.Abstractions;
using FleetManagement.Application.Common;
using FleetManagement.Application.DTOs;
using FleetManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Infrastructure.Persistence.Repositories;

public class VehicleRepository : IVehicleRepository
{
    private readonly AppDbContext _db;

    public VehicleRepository(AppDbContext db) => _db = db;

    public async Task<PagedResult<Vehicle>> GetPagedAsync(VehicleQueryParams query, CancellationToken ct = default)
    {
        IQueryable<Vehicle> q = _db.Vehicles.AsNoTracking();

        // Global keyword search across Make, Model, Color, and VIN.
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            q = q.Where(v =>
                EF.Functions.Like(v.Make, $"%{term}%") ||
                EF.Functions.Like(v.Model, $"%{term}%") ||
                EF.Functions.Like(v.Color, $"%{term}%") ||
                EF.Functions.Like(v.Vin, $"%{term}%"));
        }

        var totalCount = await q.CountAsync(ct);

        q = ApplySort(q, query.SortBy, query.SortDir);

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Vehicle>(items, totalCount, query.Page, query.PageSize);
    }

    public Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Vehicles.FirstOrDefaultAsync(v => v.Id == id, ct);

    public Task<bool> VinExistsAsync(string vin, Guid? excludeId = null, CancellationToken ct = default) =>
        _db.Vehicles.AnyAsync(v => v.Vin == vin && (excludeId == null || v.Id != excludeId), ct);

    public async Task AddAsync(Vehicle vehicle, CancellationToken ct = default) =>
        await _db.Vehicles.AddAsync(vehicle, ct);

    public void Update(Vehicle vehicle) => _db.Vehicles.Update(vehicle);

    public void Remove(Vehicle vehicle) => _db.Vehicles.Remove(vehicle);

    private static IQueryable<Vehicle> ApplySort(IQueryable<Vehicle> q, string? sortBy, string? sortDir)
    {
        var descending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        Expression<Func<Vehicle, object>> keySelector = (sortBy?.Trim().ToLowerInvariant()) switch
        {
            "make" => v => v.Make,
            "model" => v => v.Model,
            "year" => v => v.Year,
            "vehicletype" => v => v.VehicleType,
            "color" => v => v.Color,
            "vin" => v => v.Vin,
            "mileage" => v => v.Mileage,
            "fueltype" => v => v.FuelType,
            "status" => v => v.Status,
            "price" => v => v.Price,
            _ => v => v.CreatedAtUtc
        };

        return descending ? q.OrderByDescending(keySelector) : q.OrderBy(keySelector);
    }
}
