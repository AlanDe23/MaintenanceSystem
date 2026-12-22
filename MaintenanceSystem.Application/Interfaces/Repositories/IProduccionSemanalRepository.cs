using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IProduccionSemanalRepository : IRepository<ProduccionSemanal>
{
    Task<ProduccionSemanal?> ObtenerPorPeriodoYMaquinaAsync( int idPeriodo, int idMaquina);

    Task<List<ProduccionSemanal>> ObtenerPorPeriodoAsync(int idPeriodo);

    Task<List<ProduccionSemanal>> ObtenerPorMaquinaAsync(int idMaquina);

    Task<List<ProduccionSemanal>> ObtenerPorPeriodoYPlantaAsync( int idPeriodo,  int idPlanta);

    Task<bool> ExisteProduccionAsync(int idPeriodo, int idMaquina);
}