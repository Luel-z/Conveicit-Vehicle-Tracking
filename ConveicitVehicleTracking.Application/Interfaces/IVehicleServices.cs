using ConveicitVehicleTracking.Application.DTOs;

namespace ConveicitVehicleTracking.Application.Services.Interfaces;

public interface IVehicleService
{
    Task<VehicleResponseDto> RegisterAsync(RegisterVehicleDto dto);
    Task RecordPositionAsync(Guid vehicleId, string deviceToken,RecordPositionDto dto);
    Task <PaginatedResponseDto<VehicleResponseDto>> GetAllAsync(PaginationQueryDto pagination);
}