
using MaintenanceSystem.Application.DTOs.Dashboard;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardMantenimientoRespuestaDto> ObtenerPorPeriodoYPlantaAsync( int idPeriodo, int idPlanta, CancellationToken cancellationToken = default);
}
