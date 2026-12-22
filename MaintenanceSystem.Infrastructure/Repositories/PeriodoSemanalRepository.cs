using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class PeriodoSemanalRepository
    : Repository<PeriodoSemanal>, IPeriodoSemanalRepository
{
    public PeriodoSemanalRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<PeriodoSemanal?> ObtenerPorFechaInicioAsync(DateOnly fechaInicio)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.FechaInicio == fechaInicio);
    }

    public async Task<PeriodoSemanal?> ObtenerPorFechaAsync(DateOnly fecha)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p =>
                p.FechaInicio <= fecha &&
                p.FechaFin >= fecha);
    }

    public async Task<List<PeriodoSemanal>> ObtenerAbiertosAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.Estado == EstadoPeriodo.Abierto)
            .OrderByDescending(p => p.FechaInicio)
            .ToListAsync();
    }

    public async Task<List<PeriodoSemanal>> ObtenerCerradosAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.Estado == EstadoPeriodo.Cerrado)
            .OrderByDescending(p => p.FechaInicio)
            .ToListAsync();
    }

    public async Task<bool> ExistePeriodoAsync(DateOnly fechaInicio)
    {
        return await _dbSet
            .AnyAsync(p => p.FechaInicio == fechaInicio);
    }
}