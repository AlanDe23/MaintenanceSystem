using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface ITipoMantenimientoRepository : IRepository<TipoMantenimiento>
{
    Task<List<TipoMantenimiento>> ObtenerActivosAsync();

    Task<TipoMantenimiento?> ObtenerPorNombreAsync(string nombre);

    Task<bool> ExisteNombreAsync(string nombre);
}