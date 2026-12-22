
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class PlantaRepository : Repository<Planta>, IPlantaRepository
{
    public PlantaRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<Planta>> ObtenerActivasAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.Activa)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<Planta?> ObtenerPorCodigoAsync(string codigo)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Codigo == codigo);
    }

    public async Task<bool> ExisteCodigoAsync(string codigo)
    {
        return await _dbSet
            .AnyAsync(p => p.Codigo == codigo);
    }
}
