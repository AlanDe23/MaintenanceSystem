using MaintenanceSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceSystem.Domain.Entities
{

    public class Especialidad : EntityBase
    {
        public int IdEspecialidad { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public bool Activa { get; set; } = true;

        public ICollection<ActividadMantenimiento> Actividades { get; set; }  = new List<ActividadMantenimiento>();
    }
}
