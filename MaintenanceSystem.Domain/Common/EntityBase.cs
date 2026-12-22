using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceSystem.Domain.Common
{
    public abstract class EntityBase
    {
        public DateTime FechaCreacion { get; protected set; }= DateTime.UtcNow;

        public DateTime? FechaModificacion { get; protected set; }

        public void ActualizarFechaModificacion()
        {
            FechaModificacion = DateTime.UtcNow;
        }
    }
}
