using MaintenanceSystem.Application.DTOs.Especialidades;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IEspecialidadService
{
    Task<EspecialidadRespuestaDto> CrearAsync( CrearEspecialidadDto dto, CancellationToken cancellationToken = default);

    Task<EspecialidadRespuestaDto> ObtenerPorIdAsync( int id, CancellationToken cancellationToken = default);

    Task<List<EspecialidadRespuestaDto>> ObtenerTodasAsync( CancellationToken cancellationToken = default);

    Task<List<EspecialidadRespuestaDto>> ObtenerActivasAsync(CancellationToken cancellationToken = default);

    Task ActualizarAsync( int id, ActualizarEspecialidadDto dto, CancellationToken cancellationToken = default);

    Task DesactivarAsync( int id, CancellationToken cancellationToken = default);
}