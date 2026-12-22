using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IActividadMantenimientoRepository : IRepository<ActividadMantenimiento>
{
    Task<List<ActividadMantenimiento>> ObtenerPorProduccionAsync(int idProduccion);

    Task<List<ActividadMantenimiento>> ObtenerPorPeriodoAsync(int idPeriodo);

    Task<List<ActividadMantenimiento>> ObtenerPorMaquinaAsync(int idMaquina);

    Task<List<ActividadMantenimiento>> ObtenerPorTecnicoAsync(int idTecnico);

    Task<List<ActividadMantenimiento>> ObtenerPorEstadoAsync(EstadoActividad estado);

    Task<List<ActividadMantenimiento>> ObtenerPorPeriodoYPlantaAsync( int idPeriodo, int idPlanta);

    Task<decimal> ObtenerTotalTiempoParadaAsync(int idProduccion);

    Task<decimal> ObtenerTotalTiempoReparacionAsync(int idProduccion);
}