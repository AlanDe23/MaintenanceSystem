using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace MaintenanceSystem.Infrastructure.Services;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public PasswordHasherService()
    {
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    public string HashPassword(Usuario usuario, string password)
    {
        return _passwordHasher.HashPassword(usuario, password);
    }

    public bool VerificarPassword( Usuario usuario, string passwordHash,string passwordIngresada)
    {
        var resultado = _passwordHasher.VerifyHashedPassword( usuario,  passwordHash, passwordIngresada);

        return resultado != PasswordVerificationResult.Failed;
    }
}
