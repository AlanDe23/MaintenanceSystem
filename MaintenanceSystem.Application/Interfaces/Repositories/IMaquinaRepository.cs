
using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IMaquinaRepository : IRepository<Maquina>
{
    Task<List<Maquina>> ObtenerPorPlantaAsync(int idPlanta);

    Task<List<Maquina>> ObtenerActivasPorPlantaAsync(int idPlanta);

    Task<Maquina?> ObtenerPorCodigoAsync(int idPlanta, string codigo);

    Task<bool> ExisteCodigoAsync(int idPlanta, string codigo);
}
