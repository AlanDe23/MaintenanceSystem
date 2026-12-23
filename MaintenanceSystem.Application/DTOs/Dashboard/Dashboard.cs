
namespace MaintenanceSystem.Application.DTOs.Dashboard;

public class DashboardMantenimientoRespuestaDto
{
    public int IdPeriodo { get; set; }

    public int IdPlanta { get; set; }

    public string NombrePlanta { get; set; } = string.Empty;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int TotalMaquinas { get; set; }

    public decimal TotalHorasProgramadas { get; set; }

    public int TotalActividades { get; set; }

    public int ActividadesPendientes { get; set; }

    public int ActividadesEnProceso { get; set; }

    public int ActividadesCompletadas { get; set; }

    public int ActividadesCanceladas { get; set; }

    public decimal TotalTiempoReparacionMinutos { get; set; }

    public decimal TotalTiempoParadaMinutos { get; set; }

    public decimal? DisponibilidadPorcentaje { get; set; }
}
