
using MaintenanceSystem.Application.DTOs.ActividadesMantenimiento;
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IActividadMantenimientoService
{
    Task<ActividadMantenimientoRespuestaDto> CrearAsync(CrearActividadMantenimientoDto dto, CancellationToken cancellationToken = default);

    Task<ActividadMantenimientoRespuestaDto> ObtenerPorIdAsync( int id, CancellationToken cancellationToken = default);

    Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorProduccionAsync( int idProduccion,CancellationToken cancellationToken = default);

    Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorPeriodoAsync( int idPeriodo, CancellationToken cancellationToken = default);

    Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorPeriodoYPlantaAsync(  int idPeriodo,  int idPlanta,   CancellationToken cancellationToken = default);

    Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorMaquinaAsync( int idMaquina, CancellationToken cancellationToken = default);

    Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorTecnicoAsync( int idTecnico, CancellationToken cancellationToken = default);

    Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorEstadoAsync(EstadoActividad estado, CancellationToken cancellationToken = default);

    Task<ActividadMantenimientoRespuestaDto> ActualizarAsync( int id, ActualizarActividadMantenimientoDto dto,  CancellationToken cancellationToken = default);
    Task CancelarAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> CambiarEstadoAsync(int id, CambiarEstadoActividadDto dto, CancellationToken cancellationToken = default
);

}
