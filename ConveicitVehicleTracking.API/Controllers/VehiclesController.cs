using Microsoft.AspNetCore.Mvc;
using ConveicitVehicleTracking.Application.DTOs;
using ConveicitVehicleTracking.Application.Services.Interfaces;

namespace ConveicitVehicleTracking.API.Controllers;

[ApiController]
[Route("api/vehicles")]
public class VehiclesController : ControllerBase
{
    private readonly IVehicleService _vehicleService;

    public VehiclesController(IVehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    // POST api/vehicles/register
    [HttpPost("register")]
    public async Task<ActionResult<VehicleResponseDto>> Register(RegisterVehicleDto dto)
    {
        try
        {
            var result = await _vehicleService.RegisterAsync(dto);
            return CreatedAtAction(nameof(Register), result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    // POST api/vehicles/{id}/position
    [HttpPost("{id}/position")]
    public async Task<ActionResult> RecordPosition(
        Guid id,
        RecordPositionDto dto,
        [FromHeader(Name = "X-Device-Token")] string deviceToken)
    {
        try
        {
            await _vehicleService.RecordPositionAsync(id, deviceToken, dto);
            return Created();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}