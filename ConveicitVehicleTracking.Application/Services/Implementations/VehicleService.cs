using ConveicitVehicleTracking.Application.DTOs;
using ConveicitVehicleTracking.Application.Services.Interfaces;
using ConveicitVehicleTracking.Domain.Interfaces;
using ConveicitVehicleTracking.Domain.Models;

namespace ConveicitVehicleTracking.Application.Services.Implementations;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IPositionRepository _positionRepository;

    public VehicleService(
        IVehicleRepository vehicleRepository,
        IPositionRepository positionRepository
    )
    {
        _vehicleRepository =  vehicleRepository;
        _positionRepository = positionRepository;
    }

    public async Task<VehicleResponseDto> RegisterAsync(RegisterVehicleDto dto)
    {
        if(await _vehicleRepository.ExistsAsync(dto.LicensePlate))
            throw new InvalidOperationException("A vehicle with this license plate exists.");

        var vehicle = new Vehicle
        {
            LicensePlate = dto.LicensePlate,
            Model = dto.Model,
            DeviceToken = Guid.NewGuid().ToString()
        };

        await _vehicleRepository.CreateAsync(vehicle);

        return new VehicleResponseDto
        {
            Id = vehicle.Id,
            LicensePlate = vehicle.LicensePlate,
            Model = vehicle.Model,
            DeviceToken = vehicle.DeviceToken,
            CreatedAt = vehicle.CreatedAt
        };
    }

    public async Task RecordPositionAsync(Guid vehicleId, string deviceToken, RecordPositionDto dto)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId)
            ?? throw new KeyNotFoundException("Vehicle not found");

        if (vehicle.DeviceToken != deviceToken)
            throw new UnauthorizedAccessException("Invalid device token.");

        var position = new Position
        {
            VehicleId = vehicleId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            RecordedAt = dto.RecordedAt
        };

        await _positionRepository.CreateAsync(position);
    }

    public async Task<PaginatedResponseDto<VehicleResponseDto>> GetAllAsync(
        PaginationQueryDto pagination
    )
    {
        var (items, totalCount) = await _vehicleRepository.GetAllAsync(
            pagination.Page, pagination.PageSize
        );

        return new PaginatedResponseDto<VehicleResponseDto>
        {
            Data = items.Select(v => new VehicleResponseDto
            {
                Id = v.Id,
                LicensePlate = v.LicensePlate,
                Model = v.Model,
                DeviceToken = v.DeviceToken,
                CreatedAt = v.CreatedAt
            }),
            Page = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        };
    }
}