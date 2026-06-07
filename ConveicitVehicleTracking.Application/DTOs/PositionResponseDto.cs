namespace ConveicitVehicleTracking.Application.DTOs;

public class PositionResponseDto
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime RecordedAt { get; set; }
}