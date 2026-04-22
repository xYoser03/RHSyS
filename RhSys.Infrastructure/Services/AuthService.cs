using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RhSys.Application.Interfaces;
using RhSys.Domain.Entities;

namespace RhSys.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;

    public AuthService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerarToken(Empleado empleado)
    {
        // Los "claims" son los datos que van dentro del token JWT
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, empleado.Id.ToString()),
            new Claim(ClaimTypes.Email, empleado.Email),
            new Claim(ClaimTypes.Name, $"{empleado.Nombre} {empleado.Apellido}")
        };

        // La clave secreta viene del appsettings.json — nunca hardcodeada
        var key    = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds  = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer:   _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims:   claims,
            expires:  DateTime.UtcNow.AddMinutes(15), // token válido solo 15 minutos
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string HashearPassword(string password)
    {
        // BCrypt genera un salt aleatorio y lo incluye en el hash automáticamente
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerificarPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    public string GenerarRefreshToken()
    {
        // Token seguro de 64 bytes aleatorios
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }
}
