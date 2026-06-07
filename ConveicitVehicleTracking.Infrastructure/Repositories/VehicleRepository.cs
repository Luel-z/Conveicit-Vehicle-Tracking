using Microsoft.EntityFrameworkCore;
using ConveicitVehicleTracking.Domain.Interfaces;
using ConveicitVehicleTracking.Domain.Models;
using ConveicitVehicleTracking.Infrastructure.Data;

namespace ConveicitVehicleTracking.Infrastructure.Repositories;

public class VehicleRepository :IVehicleRepository
{
    private readonly AppDbContext _context;

    public VehicleRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Vehicle?> GetByIdAsync(Guid id)
    {
        return await _context.Vehicles.FindAsync(id);
    }

    public async Task<Vehicle?> GetByLicensePlateAsync(string licensePlate)
    {
        return await _context.Vehicles
            .FirstOrDefaultAsync(v => v.LicensePlate == licensePlate);
    }

    public async Task<(IEnumerable<Vehicle> Items, int TotalCount)> GetAllAsync(int page, int pageSize)
    {
        var totalCount = await _context.Vehicles.CountAsync();

        var items = await _context.Vehicles
            .OrderBy(v => v.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Vehicle> CreateAsync(Vehicle vehicle)
    {
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return vehicle;
    }

    public async Task<bool> ExistsAsync(string licensePlate)
    {
        return await _context.Vehicles
            .AnyAsync(v => v.LicensePlate == licensePlate);
    }
}