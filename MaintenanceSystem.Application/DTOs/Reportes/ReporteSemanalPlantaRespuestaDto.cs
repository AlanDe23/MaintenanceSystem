namespace MaintenanceSystem.Application.DTOs.Reportes;

public class ReporteSemanalPlantaRespuestaDto
{
    public int IdPeriodo { get; set; }

    public int IdPlanta { get; set; }

    public string CodigoPlanta { get; set; } = string.Empty;

    public string NombrePlanta { get; set; } = string.Empty;

    public decimal? NivelServicioPorcentaje { get; set; }

    public bool? CumpleNivelServicio { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int TotalMaquinas { get; set; }

    public decimal TotalHorasProgramadas { get; set; }

    public int TotalActividades { get; set; }

    public decimal TotalTiempoReparacionHoras { get; set; }

    public decimal TotalTiempoParadaHoras { get; set; }

    public decimal? DisponibilidadPorcentaje { get; set; }

    public List<ReporteMaquinaRespuestaDto> Maquinas { get; set; }
        = new();
}