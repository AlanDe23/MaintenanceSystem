using MaintenanceSystem.Domain.Common;
using MaintenanceSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceSystem.Domain.Entities
{
 public class PeriodoSemanal : EntityBase
    {
        public int IdPeriodo { get; set; }

        public DateOnly FechaInicio { get; set; }

        public DateOnly FechaFin { get; set; }

        public EstadoPeriodo Estado { get; set; } = EstadoPeriodo.Abierto;

        public ICollection<ProduccionSemanal> Producciones { get; set; }  = new List<ProduccionSemanal>();
    }
}
