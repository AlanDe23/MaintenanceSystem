namespace MaintenanceSystem.Application.DTOs.Autenticacion;

public class RefreshTokenRespuestaDto
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime FechaExpiracion { get; set; }

    public string RefreshToken { get; set; } = string.Empty;
}