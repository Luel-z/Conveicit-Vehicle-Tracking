namespace ConveicitVehicleTracking.Models;

public class Position
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid VehicleId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime RecordedAt { get; set; }

    public Vehicle Vehicle { get; set; } = null!;
}