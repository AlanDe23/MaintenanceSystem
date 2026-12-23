using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.ProduccionesSemanales;

public class GenerarProduccionSemanalDto
{
    [Required]
    public int IdPeriodo { get; set; }

    [Required]
    public int IdPlanta { get; set; }
}