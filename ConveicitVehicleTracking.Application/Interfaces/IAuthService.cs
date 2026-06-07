using ConveicitVehicleTracking.Application.DTOs;

namespace ConveicitVehicleTracking.Application.Services.Interfaces;

public interface IAuthService
{
    string? Login(LoginDto dto);
}