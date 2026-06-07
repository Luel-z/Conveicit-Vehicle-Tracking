using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ConveicitVehicleTracking.Application.DTOs;
using ConveicitVehicleTracking.Application.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace ConveicitVehicleTracking.Application.Services.Implementations;

public class AuthService : IAuthService
{
    public string? Login(LoginDto dto)
    {
        var adminUsername = Environment.GetEnvironmentVariable("ADMIN_USERNAME");
        var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");

        if(dto.Username != adminUsername || dto.Password != adminPassword)
            return null;

        return GenerateJwtToken();
    }

    private string GenerateJwtToken()
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("JWT_KEY")!)
        );
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "admin"),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var token = new JwtSecurityToken(
            issuer: Environment.GetEnvironmentVariable("JWT_ISSUER"),
            audience: Environment.GetEnvironmentVariable("JWT_AUDIENCE"),
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}