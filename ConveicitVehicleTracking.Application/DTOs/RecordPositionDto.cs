namespace ConveicitVehicleTracking.Application.DTOs;



public class RecordPositionDto
{
    public double Latitude { get; set; } 
    public double Longitude{ get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}