
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class MaquinaRepository : Repository<Maquina>, IMaquinaRepository
{
    public MaquinaRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<Maquina>> ObtenerPorPlantaAsync(int idPlanta)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(m => m.IdPlanta == idPlanta)
            .OrderBy(m => m.Nombre)
            .ToListAsync();
    }

    public async Task<List<Maquina>> ObtenerActivasPorPlantaAsync(int idPlanta)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(m => m.IdPlanta == idPlanta && m.Activa)
            .OrderBy(m => m.Nombre)
            .ToListAsync();
    }

    public async Task<Maquina?> ObtenerPorCodigoAsync(int idPlanta, string codigo)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(m =>  m.IdPlanta == idPlanta && m.Codigo == codigo);
    }

    public async Task<bool> ExisteCodigoAsync(int idPlanta, string codigo)
    {
        return await _dbSet .AnyAsync(m => m.IdPlanta == idPlanta &&  m.Codigo == codigo);
    }
}
