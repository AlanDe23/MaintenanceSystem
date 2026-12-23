namespace MaintenanceSystem.Application.DTOs.TiposMantenimiento;

public class TipoMantenimientoRespuestaDto
{
    public int IdTipoMantenimiento { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }
}