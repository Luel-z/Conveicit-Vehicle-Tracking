namespace ConveicitVehicleTracking.Application.DTOs;

public class VehicleResponseDto
{
    public Guid Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string DeviceToken { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}