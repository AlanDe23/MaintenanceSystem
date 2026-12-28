using MaintenanceSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.ActividadesMantenimiento;

public class ActualizarActividadMantenimientoDto
{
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

    [Range(typeof(decimal), "0", "100000")]
    public decimal TiempoReparacionHoras { get; set; }

    [Range(typeof(decimal), "0", "100000")]
    public decimal TiempoParadaHoras { get; set; }

    public EstadoActividad Estado { get; set; }
}