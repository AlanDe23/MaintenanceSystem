namespace MaintenanceSystem.Application.DTOs.Reportes;

public class ReporteActividadRespuestaDto
{
    public int IdActividad { get; set; }

    public string TipoMantenimiento { get; set; } = string.Empty;

    public string Especialidad { get; set; } = string.Empty;

    public string Tecnico { get; set; } = string.Empty;

    public DateTime FechaActividad { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public string? Causa { get; set; }

    public int TiempoReparacionMinutos { get; set; }

    public int TiempoParadaMinutos { get; set; }

    public string Estado { get; set; } = string.Empty;
}