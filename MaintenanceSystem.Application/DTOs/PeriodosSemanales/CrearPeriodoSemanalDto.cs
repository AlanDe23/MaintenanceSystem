using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.PeriodosSemanales;

public class CrearPeriodoSemanalDto
{
    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateOnly FechaInicio { get; set; }
}

