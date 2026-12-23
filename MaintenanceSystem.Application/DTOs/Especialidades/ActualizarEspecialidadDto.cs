using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.Especialidades;

public class ActualizarEspecialidadDto
{
    [Required(ErrorMessage = "El nombre de la especialidad es obligatorio.")]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;
}