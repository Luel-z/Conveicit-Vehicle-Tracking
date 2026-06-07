using ConveicitVehicleTracking.Application.DTOs;
using ConveicitVehicleTracking.Application.Services.Interfaces;
using ConveicitVehicleTracking.Domain.Interfaces;

namespace ConveicitVehicleTracking.Application.Services.Implementations;

public class PositionService : IPositionService
{
    private readonly IPositionRepository _positionRepository;
    private readonly IVehicleRepository _vehicleRepository;

    public PositionService(
        IPositionRepository positionRepository,
        IVehicleRepository vehicleRepository
    )
    {
        _positionRepository = positionRepository;
        _vehicleRepository = vehicleRepository;
    }

    public async Task<PositionResponseDto> GetCurrentPositionAsync(Guid vehicleId)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId)
            ?? throw new KeyNotFoundException("Vehicle not found.");
        
        var position = await _positionRepository.GetLatestByVehicleIdAsync(vehicleId)
            ?? throw new KeyNotFoundException("No positions recorded for this vehicle.");

        return new PositionResponseDto
        {
            Id = position.Id,
            VehicleId = position.VehicleId,
            Latitude = position.Latitude,
            Longitude = position.Longitude,
            RecordedAt = position.RecordedAt
        };
    }

    public async Task<PaginatedResponseDto<PositionResponseDto>> GetPositionsAsync(
        Guid vehicleId,
        DateTime? from,
        DateTime? to,
        PaginationQueryDto pagination
    )
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId)
            ?? throw new KeyNotFoundException("Vehicle not found.");

        var (items, totalCount) = await _positionRepository.GetByVehicleIdAsync(
            vehicleId, from, to, pagination.Page, pagination.PageSize
        );

        return new PaginatedResponseDto<PositionResponseDto>
        {
            Data = items.Select(p => new PositionResponseDto
            {
                Id = p.Id,
                VehicleId = p.VehicleId,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                RecordedAt = p.RecordedAt
            }),
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount =totalCount
        };
    }
}