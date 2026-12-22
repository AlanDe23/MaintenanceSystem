namespace MaintenanceSystem.Application.DTOs.Autenticacion;

public class TokenRespuestaDto
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime FechaExpiracion { get; set; }
}