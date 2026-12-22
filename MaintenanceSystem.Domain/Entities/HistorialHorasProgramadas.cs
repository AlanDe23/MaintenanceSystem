using MaintenanceSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceSystem.Domain.Entities
{
    public class HistorialHorasProgramadas : EntityBase
    {
        public int IdHistorial { get; set; }

        public int IdProduccion { get; set; }

        public decimal HorasAnteriores { get; set; }

        public decimal HorasNuevas { get; set; }

        public int IdUsuario { get; set; }

        public string? Motivo { get; set; }


        public ProduccionSemanal Produccion { get; set; } = null!;

        public Usuario Usuario { get; set; } = null!;
    }
}
