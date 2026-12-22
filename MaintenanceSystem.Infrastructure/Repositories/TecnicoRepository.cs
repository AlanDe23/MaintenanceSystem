
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class TecnicoRepository : Repository<Tecnico>, ITecnicoRepository
{
    public TecnicoRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<Tecnico>> ObtenerActivosAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(t => t.Activo)
            .OrderBy(t => t.Nombre)
            .ToListAsync();
    }

    public async Task<List<Tecnico>> BuscarPorNombreAsync(string nombre)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(t => t.Nombre.Contains(nombre))
            .OrderBy(t => t.Nombre)
            .ToListAsync();
    }

    public async Task<bool> ExisteNombreAsync(string nombre)
    {
        return await _dbSet
            .AnyAsync(t => t.Nombre == nombre);
    }
}
