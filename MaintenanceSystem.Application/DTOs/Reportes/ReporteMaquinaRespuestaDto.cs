
namespace MaintenanceSystem.Application.DTOs.Reportes;

public class ReporteMaquinaRespuestaDto
{
    public int IdMaquina { get; set; }

    public string CodigoMaquina { get; set; } = string.Empty;

    public string NombreMaquina { get; set; } = string.Empty;

    public decimal HorasProgramadas { get; set; }

    public string Causas { get; set; } = string.Empty;

    public int TotalActividades { get; set; }

    public decimal TiempoReparacionMinutos { get; set; }

    public decimal TiempoParadaMinutos { get; set; }

    public decimal? DisponibilidadPorcentaje { get; set; }
    public List<ReporteActividadRespuestaDto> Actividades { get; set; } = new();
}
