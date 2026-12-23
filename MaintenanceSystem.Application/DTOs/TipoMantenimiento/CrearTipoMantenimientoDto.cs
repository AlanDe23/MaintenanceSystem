using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.TiposMantenimiento;

public class CrearTipoMantenimientoDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Descripcion { get; set; }
}