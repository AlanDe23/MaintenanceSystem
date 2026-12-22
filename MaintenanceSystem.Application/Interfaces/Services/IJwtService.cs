using MaintenanceSystem.Application.DTOs.Autenticacion;
using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IJwtService
{
    TokenRespuestaDto GenerarAccessToken(Usuario usuario);
}