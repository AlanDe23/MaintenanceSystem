using MaintenanceSystem.Application.DTOs.ProduccionesSemanales;

namespace MaintenanceSystem.Application.Interfaces.Services;

public interface IProduccionSemanalService
{
    Task<List<ProduccionSemanalRespuestaDto>> GenerarAsync( GenerarProduccionSemanalDto dto,  CancellationToken cancellationToken = default);

    Task<ProduccionSemanalRespuestaDto> ObtenerPorIdAsync(  int id,  CancellationToken cancellationToken = default);

    Task<List<ProduccionSemanalRespuestaDto>> ObtenerPorPeriodoAsync( int idPeriodo,CancellationToken cancellationToken = default);

    Task<List<ProduccionSemanalRespuestaDto>> ObtenerPorPeriodoYPlantaAsync(int idPeriodo, int idPlanta, CancellationToken cancellationToken = default);

    Task<List<ProduccionSemanalRespuestaDto>> ObtenerPorMaquinaAsync( int idMaquina, CancellationToken cancellationToken = default);

    Task ActualizarHorasProgramadasAsync(int id, ActualizarHorasProgramadasDto dto, int idUsuario,CancellationToken cancellationToken = default);
}