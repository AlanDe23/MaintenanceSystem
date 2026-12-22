using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class HistorialHorasProgramadasRepository : Repository<HistorialHorasProgramadas>, IHistorialHorasProgramadasRepository
{
    public HistorialHorasProgramadasRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<List<HistorialHorasProgramadas>> ObtenerPorProduccionAsync(int idProduccion)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(h => h.Usuario)
            .Where(h => h.IdProduccion == idProduccion)
            .OrderByDescending(h => h.FechaCreacion)
            .ToListAsync();
    }

    public async Task<List<HistorialHorasProgramadas>> ObtenerPorUsuarioAsync( int idUsuario)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(h => h.Produccion)
            .ThenInclude(p => p.Maquina)
            .Where(h => h.IdUsuario == idUsuario)
            .OrderByDescending(h => h.FechaCreacion)
            .ToListAsync();
    }

    public async Task<List<HistorialHorasProgramadas>> ObtenerPorPeriodoAsync(int idPeriodo)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(h => h.Produccion) .ThenInclude(p => p.Maquina)
            .Include(h => h.Usuario)
            .Where(h => h.Produccion.IdPeriodo == idPeriodo)
            .OrderByDescending(h => h.FechaCreacion)
            .ToListAsync();
    }

    public async Task<List<HistorialHorasProgramadas>> ObtenerPorPeriodoYPlantaAsync(
        int idPeriodo,
        int idPlanta)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(h => h.Produccion)
            .ThenInclude(p => p.Maquina)
            .Include(h => h.Usuario)
            .Where(h =>
                h.Produccion.IdPeriodo == idPeriodo &&
                h.Produccion.Maquina.IdPlanta == idPlanta)
            .OrderByDescending(h => h.FechaCreacion)
            .ToListAsync();
    }
}