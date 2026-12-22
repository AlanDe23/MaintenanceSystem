using MaintenanceSystem.Application.DTOs.Plantas;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IPlantaService
{
    Task<PlantaRespuestaDto> CrearAsync(CrearPlantaDto dto,CancellationToken cancellationToken = default);

    Task<PlantaRespuestaDto?> ObtenerPorIdAsync( int idPlanta, CancellationToken cancellationToken = default);

    Task<List<PlantaRespuestaDto>> ObtenerTodasAsync( CancellationToken cancellationToken = default);

    Task<List<PlantaRespuestaDto>> ObtenerActivasAsync( CancellationToken cancellationToken = default);

    Task ActualizarAsync( int idPlanta, ActualizarPlantaDto dto, CancellationToken cancellationToken = default);

    Task DesactivarAsync(int idPlanta, CancellationToken cancellationToken = default);
}