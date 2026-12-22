using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class TipoMantenimientoRepository
    : Repository<TipoMantenimiento>, ITipoMantenimientoRepository
{
    public TipoMantenimientoRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<TipoMantenimiento>> ObtenerActivosAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(t => t.Activo)
            .OrderBy(t => t.Nombre)
            .ToListAsync();
    }

    public async Task<TipoMantenimiento?> ObtenerPorNombreAsync(string nombre)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Nombre == nombre);
    }

    public async Task<bool> ExisteNombreAsync(string nombre)
    {
        return await _dbSet
            .AnyAsync(t => t.Nombre == nombre);
    }
}