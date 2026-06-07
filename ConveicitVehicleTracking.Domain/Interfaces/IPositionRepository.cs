using ConveicitVehicleTracking.Domain.Models;

namespace ConveicitVehicleTracking.Domain.Interfaces;

public interface IPositionRepository
{
    Task<Position?> GetLatestByVehicleIdAsync(Guid vehicleId);
    Task<(IEnumerable<Position> Items, int TotalCount)> GetByVehicleIdAsync(
        Guid vehicleId,
        DateTime? from,
        DateTime? to,
        int page,
        int pageSize
    );
    Task<Position> CreateAsync(Position position);
}