using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConveicitVehicleTracking.Data;
using ConveicitVehicleTracking.DTOs;
using System.Globalization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ConveicitVehicleTracking.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("vehicles/{id}/position")]
    public async Task<ActionResult<PositionResponseDto>> GetCurrentPosition(Guid id)
    {
        var vehicles = await _context.Vehicles.FindAsync(id);
        if(vehicles == null)
            return NotFound("Vehicle not found.");

        var position = await _context.Positions
            .Where(p => p.VehicleId == id)
            .OrderByDescending(p => p.RecordedAt)
            .FirstOrDefaultAsync();

        if(position == null)
            return NotFound("No position recorded for this vehicle.");

        return Ok(new PositionResponseDto
        {
            Id = position.Id,
            VehicleId = position.VehicleId,
            Latitude = position.Latitude,
            Longitude = position.Longitude,
            RecordedAt = position.RecordedAt
        });
    }

    [HttpGet("vehicles/{id}/positions")]
    public async Task<ActionResult<PaginatedResponseDto<PositionResponseDto>>> GetPositions(
        Guid id,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] PaginationQueryDto pagination)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if(vehicle == null)
            return NotFound("Vehicle not found.");
        
        var query = _context.Positions
            .Where(p => p.VehicleId == id);

        if(from.HasValue)
            query = query.Where(p => p.RecordedAt >= DateTime.SpecifyKind(from.Value, DateTimeKind.Utc));

        if(to.HasValue)
            query = query.Where(p => p.RecordedAt <= DateTime.SpecifyKind(to.Value, DateTimeKind.Utc));

        var totalCount = await query.CountAsync();

        var positions = await query
            .OrderBy(p => p.RecordedAt)
            .Skip((pagination.page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(p => new PositionResponseDto
            {
                Id = p.Id,
                VehicleId = p.VehicleId,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                RecordedAt = p.RecordedAt
            })
            .ToListAsync();

        return Ok(new PaginatedResponseDto<PositionResponseDto>
        {
            Data = positions,
            Page = pagination.page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        });
    }

    [HttpGet("vehicles")]
    public async Task<ActionResult<PaginatedResponseDto<VehicleResponseDto>>> GetAllVehicles(
        [FromQuery] PaginationQueryDto pagination)
    {
        var totalCount = await _context.Vehicles.CountAsync();

        var vehicles = await _context.Vehicles
            .OrderBy(v => v.CreatedAt)
            .Skip((pagination.page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(v => new VehicleResponseDto
            {
                Id = v.Id,
                LicensePlate = v.LicensePlate,
                Model = v.Model,
                DeviceToken = v.DeviceToken,
                CreatedAt = v.CreatedAt
            })
            .ToListAsync();

        return Ok(new PaginatedResponseDto<VehicleResponseDto>
        {
            Data = vehicles,
            Page = pagination.page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount
        });
    }
}