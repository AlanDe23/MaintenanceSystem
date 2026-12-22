using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IPeriodoSemanalRepository : IRepository<PeriodoSemanal>
{
    Task<PeriodoSemanal?> ObtenerPorFechaInicioAsync(DateOnly fechaInicio);

    Task<PeriodoSemanal?> ObtenerPorFechaAsync(DateOnly fecha);

    Task<List<PeriodoSemanal>> ObtenerAbiertosAsync();

    Task<List<PeriodoSemanal>> ObtenerCerradosAsync();

    Task<bool> ExistePeriodoAsync(DateOnly fechaInicio);
}  


