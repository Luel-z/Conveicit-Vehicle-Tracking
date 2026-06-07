using ConveicitVehicleTracking.Application.DTOs;

namespace ConveicitVehicleTracking.Application.Services.Interfaces;

public interface IPositionService
{
    Task<PositionResponseDto> GetCurrentPositionAsync(Guid vehicleId);
    Task<PaginatedResponseDto<PositionResponseDto>> GetPositionsAsync(
        Guid vehicleId,
        DateTime? from,
        DateTime? to,
        PaginationQueryDto pagination
    );
}