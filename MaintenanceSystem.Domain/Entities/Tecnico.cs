using MaintenanceSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MaintenanceSystem.Domain.Entities
{
    public class Tecnico : EntityBase
    {
        public int IdTecnico { get; set; }

        [Column("IdEspecialidad")]
        public int IdEspecialidad { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Telefono { get; set; }

        public bool Activo { get; set; } = true;

        [ForeignKey("IdEspecialidad")]
        public Especialidad Especialidad { get; set; } = null!;

        public ICollection<ActividadMantenimiento> Actividades { get; set; }   = new List<ActividadMantenimiento>();
    }
}
