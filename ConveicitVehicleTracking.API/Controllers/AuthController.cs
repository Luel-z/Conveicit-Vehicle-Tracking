using Microsoft.AspNetCore.Mvc;
using ConveicitVehicleTracking.Application.DTOs;
using ConveicitVehicleTracking.Application.Services.Interfaces;

namespace ConveicitVehicleTracking.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST api/auth/login
    [HttpPost("login")]
    public ActionResult<string> Login(LoginDto dto)
    {
        var token = _authService.Login(dto);

        if (token == null)
            return Unauthorized("Invalid credentials.");

        return Ok(new { token });
    }
}