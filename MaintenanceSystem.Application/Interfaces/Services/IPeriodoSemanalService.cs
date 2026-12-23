using MaintenanceSystem.Application.DTOs.PeriodosSemanales;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IPeriodoSemanalService
{
    Task<PeriodoSemanalRespuestaDto> CrearAsync( CrearPeriodoSemanalDto dto, CancellationToken cancellationToken = default);

    Task<PeriodoSemanalRespuestaDto> ObtenerPorIdAsync(int id,CancellationToken cancellationToken = default);

    Task<List<PeriodoSemanalRespuestaDto>> ObtenerTodosAsync(  CancellationToken cancellationToken = default);

    Task<List<PeriodoSemanalRespuestaDto>> ObtenerAbiertosAsync(CancellationToken cancellationToken = default);

    Task<List<PeriodoSemanalRespuestaDto>> ObtenerCerradosAsync( CancellationToken cancellationToken = default);

    Task CerrarAsync( int id, CancellationToken cancellationToken = default);
}