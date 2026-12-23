using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.DTOs.PeriodosSemanales;

public class PeriodoSemanalRespuestaDto
{
    public int IdPeriodo { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public EstadoPeriodo Estado { get; set; }
}