using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.Tecnicos;

public class ActualizarTecnicoDto
{
    [Required(ErrorMessage = "El nombre del técnico es obligatorio.")]
    [MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    public int IdEspecialidad { get; set; }

    [MaxLength(20)]
    public string? Telefono { get; set; }
}