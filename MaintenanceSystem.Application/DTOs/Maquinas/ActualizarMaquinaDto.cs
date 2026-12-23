using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.Maquinas;

public class ActualizarMaquinaDto
{
    [Required]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }
}