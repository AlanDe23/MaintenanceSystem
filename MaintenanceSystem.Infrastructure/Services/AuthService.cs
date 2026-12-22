using MaintenanceSystem.Application.DTOs.Autenticacion;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using MaintenanceSystem.Application.Settings;
using Microsoft.Extensions.Options;
using System.Data;
using Mapster;

namespace MaintenanceSystem.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly JwtSettings _jwtSettings;

    private const int MaximoIntentosFallidos = 5;
    private const int MinutosBloqueo = 15;

    public AuthService(
        ApplicationDbContext context,
        IPasswordHasherService passwordHasher,
        IJwtService jwtService,
        IOptions<JwtSettings> jwtSettings)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<LoginRespuestaDto> LoginAsync(
        LoginDto dto,
        CancellationToken cancellationToken = default)
    {
        string nombreUsuario = dto.NombreUsuario.Trim();

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(
                x => x.NombreUsuario == nombreUsuario,
                cancellationToken);

        if (usuario is null || !usuario.Activo)
            throw new AuthenticationException(
                "Credenciales incorrectas.");

        DateTime ahora = DateTime.UtcNow;

        if (usuario.BloqueadoHasta.HasValue)
        {
            if (usuario.BloqueadoHasta.Value > ahora)
                throw new AuthenticationException(
                    "La cuenta está bloqueada temporalmente.");

            usuario.BloqueadoHasta = null;
            usuario.IntentosFallidos = 0;
        }

        bool passwordValido = _passwordHasher.VerificarPassword(
            usuario,
            usuario.PasswordHash,
            dto.Password);

        if (!passwordValido)
        {
            usuario.IntentosFallidos++;

            if (usuario.IntentosFallidos >= MaximoIntentosFallidos)
            {
                usuario.BloqueadoHasta = ahora.AddMinutes(
                    MinutosBloqueo);
            }

            await _context.SaveChangesAsync(cancellationToken);

            throw new AuthenticationException(
                usuario.BloqueadoHasta.HasValue
                    ? "La cuenta está bloqueada temporalmente."
                    : "Credenciales incorrectas.");
        }

        usuario.IntentosFallidos = 0;
        usuario.BloqueadoHasta = null;

        var accessToken = _jwtService.GenerarAccessToken(usuario);

        string refreshToken = GenerarRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            IdUsuario = usuario.IdUsuario,
            TokenHash = CalcularHash(refreshToken),
            FechaCreacion = ahora,
            FechaExpiracion = ahora.AddDays(  _jwtSettings.RefreshTokenExpirationDays),
            Revocado = false
        };

        await _context.RefreshTokens.AddAsync(
            refreshTokenEntity,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        var respuesta = accessToken.Adapt<LoginRespuestaDto>();

        respuesta.RefreshToken = refreshToken;

        return respuesta;
    }

    private static string GenerarRefreshToken()
    {
        byte[] bytes = new byte[64];

        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);

        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    private static string CalcularHash(string token)
    {
        byte[] bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(bytes);
    }


    public async Task<RefreshTokenRespuestaDto> RenovarTokenAsync(RefreshTokenDto dto,  CancellationToken cancellationToken = default)
    {
        string tokenHash = CalcularHash(dto.RefreshToken);

        // Obtenemos la estrategia de reintentos de SQL Server.
        var estrategia = _context.Database.CreateExecutionStrategy();

        return await estrategia.ExecuteAsync(async () =>
        {
            // La transacción debe crearse dentro de la estrategia.
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken);

            var refreshToken = await _context.RefreshTokens
                .Include(x => x.Usuario)
                .FirstOrDefaultAsync(
                    x => x.TokenHash == tokenHash,
                    cancellationToken);

            DateTime ahora = DateTime.UtcNow;

            if (refreshToken is null ||
                refreshToken.Revocado ||
                refreshToken.FechaExpiracion <= ahora ||
                !refreshToken.Usuario.Activo)
            {
                throw new AuthenticationException(
                    "El Refresh Token no es válido o ha expirado.");
            }

            // Revocamos el Refresh Token anterior.
            refreshToken.Revocado = true;

            // Generamos un nuevo Access Token.
            var accessToken = _jwtService.GenerarAccessToken(
                refreshToken.Usuario);

            // Generamos un nuevo Refresh Token.
            string nuevoRefreshToken = GenerarRefreshToken();

            var nuevaEntidad = new RefreshToken
            {
                IdUsuario = refreshToken.IdUsuario,
                TokenHash = CalcularHash(nuevoRefreshToken),
                FechaCreacion = ahora,
                FechaExpiracion = ahora.AddDays(
                    _jwtSettings.RefreshTokenExpirationDays),
                Revocado = false
            };

            await _context.RefreshTokens.AddAsync(
                nuevaEntidad,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            // Mapeo automático con Mapster.
            var respuesta = accessToken.Adapt<RefreshTokenRespuestaDto>();
            respuesta.RefreshToken = nuevoRefreshToken;

            return respuesta;
        });
    }


    public async Task CerrarSesionAsync(RefreshTokenDto dto,CancellationToken cancellationToken = default)
    {
        string tokenHash = CalcularHash(dto.RefreshToken);

        var refreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(
                x => x.TokenHash == tokenHash,
                cancellationToken);

        // El cierre de sesión es idempotente.
        // Si el token no existe o ya fue revocado, no hacemos nada.
        if (refreshToken is null || refreshToken.Revocado)
            return;

        refreshToken.Revocado = true;

        await _context.SaveChangesAsync(cancellationToken);
    }


}