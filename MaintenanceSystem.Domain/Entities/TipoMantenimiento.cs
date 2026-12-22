using MaintenanceSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceSystem.Domain.Entities
{
    public class TipoMantenimiento : EntityBase
    {
        public int IdTipoMantenimiento { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<ActividadMantenimiento> Actividades { get; set; } = new List<ActividadMantenimiento>();
    }
}
