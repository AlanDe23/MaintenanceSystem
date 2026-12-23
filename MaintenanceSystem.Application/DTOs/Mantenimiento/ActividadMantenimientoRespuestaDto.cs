
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.DTOs.ActividadesMantenimiento;

public class ActividadMantenimientoRespuestaDto
{
    public int IdActividad { get; set; }

    public int IdProduccion { get; set; }

    public int IdPeriodo { get; set; }

    public int IdMaquina { get; set; }

    public string CodigoMaquina { get; set; } = string.Empty;

    public string NombreMaquina { get; set; } = string.Empty;

    public int IdTipoMantenimiento { get; set; }

    public string NombreTipoMantenimiento { get; set; } = string.Empty;

    public int IdEspecialidad { get; set; }

    public string NombreEspecialidad { get; set; } = string.Empty;

    public int IdTecnico { get; set; }

    public string NombreTecnico { get; set; } = string.Empty;

    public DateTime FechaActividad { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public string? Causa { get; set; }

    public decimal TiempoReparacionMinutos { get; set; }

    public decimal TiempoParadaMinutos { get; set; }

    public EstadoActividad Estado { get; set; }
}
