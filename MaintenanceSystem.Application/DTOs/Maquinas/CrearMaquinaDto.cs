using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.Maquinas;

public class CrearMaquinaDto
{
    [Required]
    public int IdPlanta { get; set; }

    [Required]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }
}