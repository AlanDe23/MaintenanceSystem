using MaintenanceSystem.Application.DTOs.Maquinas;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IMaquinaService
{
    Task<MaquinaRespuestaDto> CrearAsync(CrearMaquinaDto dto, CancellationToken cancellationToken = default);

    Task<MaquinaRespuestaDto> ObtenerPorIdAsync( int id, CancellationToken cancellationToken = default);

    Task<List<MaquinaRespuestaDto>> ObtenerTodasAsync( CancellationToken cancellationToken = default);

    Task<List<MaquinaRespuestaDto>> ObtenerPorPlantaAsync( int idPlanta, CancellationToken cancellationToken = default);

    Task<List<MaquinaRespuestaDto>> ObtenerActivasPorPlantaAsync( int idPlanta, CancellationToken cancellationToken = default);

    Task ActualizarAsync( int id,ActualizarMaquinaDto dto, CancellationToken cancellationToken = default);

    Task DesactivarAsync( int id, CancellationToken cancellationToken = default);
}
