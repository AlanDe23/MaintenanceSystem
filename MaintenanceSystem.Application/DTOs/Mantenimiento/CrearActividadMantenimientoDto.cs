
using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.ActividadesMantenimiento;

public class CrearActividadMantenimientoDto
{
    [Range(1, int.MaxValue)]
    public int IdProduccion { get; set; }

    [Range(1, int.MaxValue)]
    public int IdTipoMantenimiento { get; set; }

    [Range(1, int.MaxValue)]
    public int IdEspecialidad { get; set; }

    [Range(1, int.MaxValue)]
    public int IdTecnico { get; set; }

    public DateTime FechaActividad { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Descripcion { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Causa { get; set; }

    [Range(0, 100000)]
    public decimal TiempoReparacionMinutos { get; set; }

    [Range(0, 100000)]
    public decimal TiempoParadaMinutos { get; set; }
}
