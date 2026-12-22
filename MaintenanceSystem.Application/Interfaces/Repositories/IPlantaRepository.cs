
using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IPlantaRepository : IRepository<Planta>
{
    Task<List<Planta>> ObtenerActivasAsync();

    Task<Planta?> ObtenerPorCodigoAsync(string codigo);

    Task<bool> ExisteCodigoAsync(string codigo);
}
