using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ConveicitVehicleTracking.Application.DTOs;
using ConveicitVehicleTracking.Application.Services.Interfaces;

namespace ConveicitVehicleTracking.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly IVehicleService _vehicleService;
    private readonly IPositionService _positionService;

    public AdminController(
        IVehicleService vehicleService,
        IPositionService positionService)
    {
        _vehicleService = vehicleService;
        _positionService = positionService;
    }

    // GET api/admin/vehicles
    [HttpGet("vehicles")]
    public async Task<ActionResult<PaginatedResponseDto<VehicleResponseDto>>> GetAllVehicles(
        [FromQuery] PaginationQueryDto pagination)
    {
        var result = await _vehicleService.GetAllAsync(pagination);
        return Ok(result);
    }

    // GET api/admin/vehicles/{id}/position
    [HttpGet("vehicles/{id}/position")]
    public async Task<ActionResult<PositionResponseDto>> GetCurrentPosition(Guid id)
    {
        try
        {
            var result = await _positionService.GetCurrentPositionAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // GET api/admin/vehicles/{id}/positions
    [HttpGet("vehicles/{id}/positions")]
    public async Task<ActionResult<PaginatedResponseDto<PositionResponseDto>>> GetPositions(
        Guid id,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] PaginationQueryDto pagination)
    {
        try
        {
            var result = await _positionService.GetPositionsAsync(id, from, to, pagination);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}