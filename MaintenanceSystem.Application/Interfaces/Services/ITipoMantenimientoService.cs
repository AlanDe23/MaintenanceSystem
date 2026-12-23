using MaintenanceSystem.Application.DTOs.TiposMantenimiento;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface ITipoMantenimientoService
{
    Task<TipoMantenimientoRespuestaDto> CrearAsync(CrearTipoMantenimientoDto dto,CancellationToken cancellationToken = default);

    Task<TipoMantenimientoRespuestaDto> ObtenerPorIdAsync( int id,CancellationToken cancellationToken = default);

    Task<List<TipoMantenimientoRespuestaDto>> ObtenerTodosAsync( CancellationToken cancellationToken = default);

    Task<List<TipoMantenimientoRespuestaDto>> ObtenerActivosAsync( CancellationToken cancellationToken = default);

    Task ActualizarAsync( int id, ActualizarTipoMantenimientoDto dto, CancellationToken cancellationToken = default);

    Task DesactivarAsync( int id, CancellationToken cancellationToken = default);
}