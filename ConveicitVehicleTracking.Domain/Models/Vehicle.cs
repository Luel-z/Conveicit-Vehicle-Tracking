namespace ConveicitVehicleTracking.Domain.Models;

public class Vehicle
{
    public Guid Id { get; set; } =Guid.NewGuid();
    public string LicensePlate { get; set; } = string.Empty;
    public string DeviceToken { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Position> Positions { get; set; } = new List<Position>();
}