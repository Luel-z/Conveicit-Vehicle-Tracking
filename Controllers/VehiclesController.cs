using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConveicitVehicleTracking.Data;
using ConveicitVehicleTracking.DTOs;
using ConveicitVehicleTracking.Models;
using System.Diagnostics;

namespace ConveicitVehicleTracking.Controllers;

[ApiController]
[Route("api/vehicles")]
public class VehiclesController : ControllerBase
{
    private readonly AppDbContext _context;

    public VehiclesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<ActionResult<VehicleResponseDto>> Register(RegisterVehicleDto dto)
    {
        if (await _context.Vehicles.AnyAsync(v => v.LicensePlate == dto.LicensePlate))
            return Conflict("A vehicle with this license plate already exists.");
        
        var vehicle = new Vehicle
        {
            LicensePlate = dto.LicensePlate,
            Model = dto.Model,
            DeviceToken = Guid.NewGuid().ToString()
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Register), new VehicleResponseDto
        {
            Id = vehicle.Id,
            LicensePlate = vehicle.LicensePlate,
            Model = vehicle.Model,
            DeviceToken = vehicle.DeviceToken,
            CreatedAt = vehicle.CreatedAt
        });
    }

    [HttpPost("{id}/position")]
    public async Task<ActionResult> RecordPostion(Guid id, RecordPositionDto dto,
        [FromHeader(Name = "X-Device-Token")] string deviceToken)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);

        if(vehicle == null)
            return NotFound("Vehicle not found.");

        if(vehicle.DeviceToken != deviceToken)
            return Unauthorized("Invalid device token.");

        var position = new Position
        {
            VehicleId = id,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            RecordedAt = dto.RecordedAt
        };

        _context.Positions.Add(position);
        await _context.SaveChangesAsync();

        return Created();
    }
}