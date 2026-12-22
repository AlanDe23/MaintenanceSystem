using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.DTOs.Autenticacion;

public class RefreshTokenDto
{
    [Required(ErrorMessage = "El Refresh Token es obligatorio.")]
    public string RefreshToken { get; set; } = string.Empty;
}