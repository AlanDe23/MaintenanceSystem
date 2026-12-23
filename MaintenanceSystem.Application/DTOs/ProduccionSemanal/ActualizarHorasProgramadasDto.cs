using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.ProduccionesSemanales;

public class ActualizarHorasProgramadasDto
{
    [Range(0, 168, ErrorMessage = "Las horas programadas deben estar entre 0 y 168.")]
    public decimal HorasProgramadas { get; set; }

    [MaxLength(500)]
    public string? Motivo { get; set; }
}