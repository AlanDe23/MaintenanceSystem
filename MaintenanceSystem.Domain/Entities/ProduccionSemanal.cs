using MaintenanceSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceSystem.Domain.Entities
{
    public class ProduccionSemanal : EntityBase
    {
        public int IdProduccion { get; set; }

        public int IdPeriodo { get; set; }

        public int IdMaquina { get; set; }

        public decimal HorasProgramadas { get; set; }


        public PeriodoSemanal Periodo { get; set; } = null!;

        public Maquina Maquina { get; set; } = null!;

        public ICollection<ActividadMantenimiento> Actividades { get; set; }= new List<ActividadMantenimiento>();

        public ICollection<HistorialHorasProgramadas> HistorialHoras { get; set; }= new List<HistorialHorasProgramadas>();
    }
}
