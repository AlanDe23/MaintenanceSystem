namespace MaintenanceSystem.Application.DTOs.Autenticacion;

public class LoginRespuestaDto
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime FechaExpiracion { get; set; }

    public string RefreshToken { get; set; } = string.Empty;
}
