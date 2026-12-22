using MaintenanceSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceSystem.Domain.Entities
{
    public class Planta : EntityBase
    {
        public int IdPlanta { get; set; }

        public string? Codigo { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public bool Activa { get; set; } = true;

        public ICollection<Maquina> Maquinas { get; set; } = new List<Maquina>();
    }
}
