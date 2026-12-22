using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class EspecialidadRepository
    : Repository<Especialidad>, IEspecialidadRepository
{
    public EspecialidadRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<Especialidad>> ObtenerActivasAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(e => e.Activa)
            .OrderBy(e => e.Nombre)
            .ToListAsync();
    }

    public async Task<Especialidad?> ObtenerPorNombreAsync(string nombre)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Nombre == nombre);
    }

    public async Task<bool> ExisteNombreAsync(string nombre)
    {
        return await _dbSet
            .AnyAsync(e => e.Nombre == nombre);
    }
}