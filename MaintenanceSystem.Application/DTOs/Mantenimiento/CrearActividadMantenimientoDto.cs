using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.ActividadesMantenimiento
{
    public class CrearActividadMantenimientoDto
    {
        [Required]
        public int IdProduccion { get; set; }

        [Required]
        public int IdTipoMantenimiento { get; set; }

        [Required]
        public int IdEspecialidad { get; set; }

        [Required]
        public int IdTecnico { get; set; }

        [Required]
        public DateTime FechaActividad { get; set; }

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        public string? Causa { get; set; }

        [Range(typeof(decimal), "0", "100000")]
        public decimal TiempoReparacionHoras { get; set; }

        [Range(typeof(decimal), "0", "100000")]
        public decimal TiempoParadaHoras { get; set; }
    }
}