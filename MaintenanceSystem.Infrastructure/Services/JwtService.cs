using MaintenanceSystem.Application.DTOs.Autenticacion;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Application.Settings;
using MaintenanceSystem.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MaintenanceSystem.Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly JwtSettings _settings;

    public JwtService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    public TokenRespuestaDto GenerarAccessToken(Usuario usuario)
    {
        var clave = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_settings.SecretKey));

        var credenciales = new SigningCredentials(
            clave,
            SecurityAlgorithms.HmacSha256);

        var fechaExpiracion = DateTime.UtcNow.AddMinutes(
            _settings.AccessTokenExpirationMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, usuario.Rol.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: fechaExpiracion,
            signingCredentials: credenciales
        );

        return new TokenRespuestaDto
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            FechaExpiracion = fechaExpiracion
        };
    }
}