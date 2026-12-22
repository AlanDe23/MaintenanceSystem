using MaintenanceSystem.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceSystem.Domain.Entities
{
    public class Usuario : EntityBase
    {
        public int IdUsuario { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string NombreUsuario { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public int IntentosFallidos { get; set; }

        public DateTime? BloqueadoHasta { get; set; }

        public ICollection<HistorialHorasProgramadas> HistorialHoras { get; set; } = new List<HistorialHorasProgramadas>();


        public ICollection<RefreshToken> RefreshTokens { get; set; }  = new List<RefreshToken>();
    }
}
