using Microsoft.EntityFrameworkCore;
using ConveicitVehicleTracking.Domain.Interfaces;
using ConveicitVehicleTracking.Domain.Models;
using ConveicitVehicleTracking.Infrastructure.Data;

namespace ConveicitVehicleTracking.Infrastructure.Repositories;

public class PositionRepository : IPositionRepository
{
    private readonly AppDbContext _context;

    public PositionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Position?> GetLatestByVehicleIdAsync(Guid vehicleId)
    {
        return await _context.Positions
            .Where(p => p.VehicleId == vehicleId)
            .OrderByDescending(p => p.RecordedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<(IEnumerable<Position> Items, int TotalCount)> GetByVehicleIdAsync(
        Guid vehicleId,
        DateTime? from,
        DateTime? to,
        int page,
        int pageSize)
    {
        var query = _context.Positions
            .Where(p => p.VehicleId == vehicleId);

        if (from.HasValue)
            query = query.Where(p => p.RecordedAt >=
                DateTime.SpecifyKind(from!.Value, DateTimeKind.Utc));

        if (to.HasValue)
            query = query.Where(p => p.RecordedAt <=
                DateTime.SpecifyKind(to!.Value, DateTimeKind.Utc));

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.RecordedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<Position> CreateAsync(Position position)
    {
        _context.Positions.Add(position);
        await _context.SaveChangesAsync();
        return position;
    }
}