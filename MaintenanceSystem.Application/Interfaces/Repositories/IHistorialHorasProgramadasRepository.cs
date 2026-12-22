using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IHistorialHorasProgramadasRepository : IRepository<HistorialHorasProgramadas>
{
    Task<List<HistorialHorasProgramadas>> ObtenerPorProduccionAsync(int idProduccion);

    Task<List<HistorialHorasProgramadas>> ObtenerPorUsuarioAsync(int idUsuario);

    Task<List<HistorialHorasProgramadas>> ObtenerPorPeriodoAsync(int idPeriodo);

    Task<List<HistorialHorasProgramadas>> ObtenerPorPeriodoYPlantaAsync(int idPeriodo, int idPlanta);
}