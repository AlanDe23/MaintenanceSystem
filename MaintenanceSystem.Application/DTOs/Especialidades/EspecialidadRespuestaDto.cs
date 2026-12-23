namespace MaintenanceSystem.Application.DTOs.Especialidades;

public class EspecialidadRespuestaDto
{
    public int IdEspecialidad { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public bool Activa { get; set; }
}