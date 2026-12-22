using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IEspecialidadRepository : IRepository<Especialidad>
{
    Task<List<Especialidad>> ObtenerActivasAsync();

    Task<Especialidad?> ObtenerPorNombreAsync(string nombre);

    Task<bool> ExisteNombreAsync(string nombre);
}