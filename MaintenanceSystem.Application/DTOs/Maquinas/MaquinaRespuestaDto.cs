namespace MaintenanceSystem.Application.DTOs.Maquinas;

public class MaquinaRespuestaDto
{
    public int IdMaquina { get; set; }

    public int IdPlanta { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public bool Activa { get; set; }
}