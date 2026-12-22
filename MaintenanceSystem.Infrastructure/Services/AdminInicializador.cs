using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Application.Settings;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace MaintenanceSystem.Infrastructure.Services;

public class AdminInicializador
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly AdminInicialSettings _settings;

    public AdminInicializador(
        ApplicationDbContext context,
        IPasswordHasherService passwordHasher,
        IOptions<AdminInicialSettings> settings)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _settings = settings.Value;
    }

    public async Task InicializarAsync(
        CancellationToken cancellationToken = default)
    {
        // Si ya existe un usuario, no creamos otro administrador.
        if (await _context.Usuarios.AnyAsync(cancellationToken))
            return;

        if (string.IsNullOrWhiteSpace(_settings.Nombre) ||
            string.IsNullOrWhiteSpace(_settings.NombreUsuario) ||
            string.IsNullOrWhiteSpace(_settings.Password))
        {
            throw new InvalidOperationException(
                "La configuración del administrador inicial está incompleta.");
        }

        var usuario = new Usuario
        {
            Nombre = _settings.Nombre.Trim(),
            NombreUsuario = _settings.NombreUsuario.Trim(),
            Activo = true,
            IntentosFallidos = 0
        };

        usuario.PasswordHash = _passwordHasher.HashPassword(
            usuario,
            _settings.Password);

        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync(cancellationToken);
    }
}