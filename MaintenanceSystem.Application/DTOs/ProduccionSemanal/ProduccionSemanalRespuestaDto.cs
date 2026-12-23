namespace MaintenanceSystem.Application.DTOs.ProduccionesSemanales;

public class ProduccionSemanalRespuestaDto
{
    public int IdProduccion { get; set; }

    public int IdPeriodo { get; set; }

    public int IdMaquina { get; set; }

    public string CodigoMaquina { get; set; } = string.Empty;

    public string NombreMaquina { get; set; } = string.Empty;

    public decimal HorasProgramadas { get; set; }
}