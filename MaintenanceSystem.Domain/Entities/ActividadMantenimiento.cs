using MaintenanceSystem.Domain.Common;
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Domain.Entities
{
    public class ActividadMantenimiento : EntityBase
    {
        public int IdActividad { get; set; }

        public int IdProduccion { get; set; }

        public int IdTipoMantenimiento { get; set; }

        public int IdEspecialidad { get; set; }

        public int IdTecnico { get; set; }

        public DateTime FechaActividad { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public string? Causa { get; set; }


        public decimal TiempoReparacionHoras { get; set; }

        public decimal TiempoParadaHoras { get; set; }

        public EstadoActividad Estado { get; set; } = EstadoActividad.Pendiente;

        public ProduccionSemanal Produccion { get; set; } = null!;

        public TipoMantenimiento TipoMantenimiento { get; set; } = null!;

        public Especialidad Especialidad { get; set; } = null!;

        public Tecnico Tecnico { get; set; } = null!;
    }
}