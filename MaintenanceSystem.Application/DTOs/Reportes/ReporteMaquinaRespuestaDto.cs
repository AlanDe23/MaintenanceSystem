namespace MaintenanceSystem.Application.DTOs.Reportes;

public class ReporteMaquinaRespuestaDto
{
    public int IdMaquina { get; set; }

    public string CodigoMaquina { get; set; } = string.Empty;

    public string NombreMaquina { get; set; } = string.Empty;

    public decimal HorasProgramadas { get; set; }

    public bool? CumpleNivelServicio { get; set; }

    public decimal? NivelServicioPorcentaje { get; set; }

    public string Causas { get; set; } = string.Empty;

    public int TotalActividades { get; set; }

    public decimal TiempoReparacionHoras { get; set; }

    public decimal TiempoParadaHoras { get; set; }

    public decimal? DisponibilidadPorcentaje { get; set; }

    public List<ReporteActividadRespuestaDto> Actividades { get; set; } = new();
}