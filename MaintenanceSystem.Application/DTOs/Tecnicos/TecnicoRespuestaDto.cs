namespace MaintenanceSystem.Application.DTOs.Tecnicos;

public class TecnicoRespuestaDto
{
    public int IdTecnico { get; set; }

    public int IdEspecialidad { get; set; }


    public string Nombre { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public bool Activo { get; set; }
}