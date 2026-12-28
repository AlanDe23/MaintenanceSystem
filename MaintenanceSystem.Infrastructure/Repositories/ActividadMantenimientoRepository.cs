using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class ActividadMantenimientoRepository
    : Repository<ActividadMantenimiento>, IActividadMantenimientoRepository
{
    public ActividadMantenimientoRepository(ApplicationDbContext context)
        : base(context)
    {
    }
    public async Task<List<ActividadMantenimiento>> ObtenerPorProduccionAsync(int idProduccion)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(a => a.Produccion)
                .ThenInclude(p => p.Maquina)
            .Include(a => a.TipoMantenimiento)
            .Include(a => a.Especialidad)
            .Include(a => a.Tecnico)
            .Where(a => a.IdProduccion == idProduccion)
            .OrderByDescending(a => a.FechaActividad)
            .ToListAsync();
    }

    public async Task<List<ActividadMantenimiento>> ObtenerPorPeriodoAsync(int idPeriodo)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(a => a.Produccion)
            .ThenInclude(p => p.Maquina)
            .Include(a => a.TipoMantenimiento)
            .Include(a => a.Especialidad)
            .Include(a => a.Tecnico)
            .Where(a => a.Produccion.IdPeriodo == idPeriodo)
            .OrderByDescending(a => a.FechaActividad)
            .ToListAsync();
    }

    public async Task<List<ActividadMantenimiento>> ObtenerPorMaquinaAsync(int idMaquina)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(a => a.Produccion)
                .ThenInclude(p => p.Periodo)
            .Include(a => a.Produccion)
                .ThenInclude(p => p.Maquina)
            .Include(a => a.TipoMantenimiento)
            .Include(a => a.Especialidad)
            .Include(a => a.Tecnico)
            .Where(a => a.Produccion.IdMaquina == idMaquina)
            .OrderByDescending(a => a.FechaActividad)
            .ToListAsync();
    }

    public async Task<List<ActividadMantenimiento>> ObtenerPorTecnicoAsync(int idTecnico)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(a => a.Produccion)
                .ThenInclude(p => p.Maquina)
            .Include(a => a.TipoMantenimiento)
            .Include(a => a.Especialidad)
            .Include(a => a.Tecnico)
            .Where(a => a.IdTecnico == idTecnico)
            .OrderByDescending(a => a.FechaActividad)
            .ToListAsync();
    }

    public async Task<List<ActividadMantenimiento>> ObtenerPorEstadoAsync(EstadoActividad estado)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(a => a.Produccion)
                .ThenInclude(p => p.Maquina)
            .Include(a => a.TipoMantenimiento)
            .Include(a => a.Especialidad)
            .Include(a => a.Tecnico)
            .Where(a => a.Estado == estado)
            .OrderByDescending(a => a.FechaActividad)
            .ToListAsync();
    }

    public async Task<List<ActividadMantenimiento>> ObtenerPorPeriodoYPlantaAsync(
        int idPeriodo,
        int idPlanta)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(a => a.Produccion)
                .ThenInclude(p => p.Maquina)
            .Include(a => a.TipoMantenimiento)
            .Include(a => a.Especialidad)
            .Include(a => a.Tecnico)
            .Where(a =>
                a.Produccion.IdPeriodo == idPeriodo &&
                a.Produccion.Maquina.IdPlanta == idPlanta)
            .OrderByDescending(a => a.FechaActividad)
            .ToListAsync();
    }

    public async Task<decimal> ObtenerTotalTiempoParadaAsync(int idProduccion)
    {
        return await _dbSet
            .Where(a => a.IdProduccion == idProduccion)
            .SumAsync(a => (decimal?)a.TiempoParadaHoras    ) ?? 0m;
    }

    public async Task<decimal> ObtenerTotalTiempoReparacionAsync(int idProduccion)
    {
        return await _dbSet
            .Where(a => a.IdProduccion == idProduccion)
            .SumAsync(a => (decimal?)a.TiempoReparacionHoras    ) ?? 0m;
    }
}