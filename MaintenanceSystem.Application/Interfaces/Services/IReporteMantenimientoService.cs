
using MaintenanceSystem.Application.DTOs.Reportes;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IReporteMantenimientoService
{
    Task<ReporteSemanalPlantaRespuestaDto> ObtenerReporteSemanalPorPlantaAsync( int idPeriodo, int idPlanta,CancellationToken cancellationToken = default);
}
