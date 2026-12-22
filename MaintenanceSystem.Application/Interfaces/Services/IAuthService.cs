using MaintenanceSystem.Application.DTOs.Autenticacion;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IAuthService
{
    Task<LoginRespuestaDto> LoginAsync(LoginDto dto,CancellationToken cancellationToken = default);

    Task<RefreshTokenRespuestaDto> RenovarTokenAsync( RefreshTokenDto dto, CancellationToken cancellationToken = default);

    Task CerrarSesionAsync(  RefreshTokenDto dto, CancellationToken cancellationToken = default);
} 