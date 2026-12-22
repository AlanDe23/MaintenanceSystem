using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IPasswordHasherService
{
    string HashPassword(Usuario usuario, string password);

    bool VerificarPassword(Usuario usuario,string passwordHash,string passwordIngresada);
}