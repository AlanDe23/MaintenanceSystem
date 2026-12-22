namespace MaintenanceSystem.Application.DTOs.Plantas;

public class PlantaRespuestaDto
{
    public int IdPlanta { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool Activa { get; set; }
}
