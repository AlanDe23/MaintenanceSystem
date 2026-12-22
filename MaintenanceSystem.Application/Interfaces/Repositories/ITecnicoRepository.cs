
using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface ITecnicoRepository : IRepository<Tecnico>
{
    Task<List<Tecnico>> ObtenerActivosAsync();

    Task<List<Tecnico>> BuscarPorNombreAsync(string nombre);

    Task<bool> ExisteNombreAsync(string nombre);
}
