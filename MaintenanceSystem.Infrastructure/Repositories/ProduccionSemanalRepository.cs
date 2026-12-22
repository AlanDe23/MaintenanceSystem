using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class ProduccionSemanalRepository
    : Repository<ProduccionSemanal>, IProduccionSemanalRepository
{
    public ProduccionSemanalRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<ProduccionSemanal?> ObtenerPorPeriodoYMaquinaAsync(
        int idPeriodo,
        int idMaquina)
    {
        return await _dbSet
            .AsNoTracking().FirstOrDefaultAsync(p =>
                p.IdPeriodo == idPeriodo &&
                p.IdMaquina == idMaquina);
    }

    public async Task<List<ProduccionSemanal>> ObtenerPorPeriodoAsync(int idPeriodo)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.Maquina)
            .Where(p => p.IdPeriodo == idPeriodo)
            .OrderBy(p => p.Maquina.Nombre)
            .ToListAsync();
    }

    public async Task<List<ProduccionSemanal>> ObtenerPorMaquinaAsync(int idMaquina)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.Periodo)
            .Where(p => p.IdMaquina == idMaquina)
            .OrderByDescending(p => p.Periodo.FechaInicio)
            .ToListAsync();
    }

    public async Task<List<ProduccionSemanal>> ObtenerPorPeriodoYPlantaAsync(
        int idPeriodo,
        int idPlanta)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.Maquina)
            .Where(p =>
                p.IdPeriodo == idPeriodo &&
                p.Maquina.IdPlanta == idPlanta)
            .OrderBy(p => p.Maquina.Nombre)
            .ToListAsync();
    }

    public async Task<bool> ExisteProduccionAsync(int idPeriodo, int idMaquina)
    {
        return await _dbSet
            .AnyAsync(p =>
                p.IdPeriodo == idPeriodo &&
                p.IdMaquina == idMaquina);
    }
}