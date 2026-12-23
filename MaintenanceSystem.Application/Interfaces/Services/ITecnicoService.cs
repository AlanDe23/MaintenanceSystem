using MaintenanceSystem.Application.DTOs.Tecnicos;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface ITecnicoService
{
    Task<TecnicoRespuestaDto> CrearAsync( CrearTecnicoDto dto,  CancellationToken cancellationToken = default);

    Task<TecnicoRespuestaDto> ObtenerPorIdAsync( int id,  CancellationToken cancellationToken = default);

    Task<List<TecnicoRespuestaDto>> ObtenerTodosAsync( CancellationToken cancellationToken = default);

    Task<List<TecnicoRespuestaDto>> ObtenerActivosAsync( CancellationToken cancellationToken = default);

    Task ActualizarAsync(int id, ActualizarTecnicoDto dto, CancellationToken cancellationToken = default);

    Task DesactivarAsync( int id,CancellationToken cancellationToken = default);
}