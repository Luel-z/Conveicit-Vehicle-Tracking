using ConveicitVehicleTracking.Domain.Models;

namespace ConveicitVehicleTracking.Domain.Interfaces;

public interface IVehicleRepository
{
    Task<Vehicle?> GetByIdAsync(Guid id);
    Task<Vehicle?> GetByLicensePlateAsync(string licensePlate);
    Task<(IEnumerable<Vehicle> Items, int TotalCount)> GetAllAsync(int page, int pageSize);
    Task<Vehicle> CreateAsync(Vehicle vehicle);
    Task<bool> ExistsAsync(String licensePlate);
}