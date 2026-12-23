
using MaintenanceSystem.Application.DTOs.Dashboard;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardMantenimientoRespuestaDto>ObtenerPorPeriodoYPlantaAsync(int idPeriodo, int idPlanta, CancellationToken cancellationToken = default)
    {

        var planta = await _unitOfWork.Plantas
            .ObtenerPorIdAsync(
                new object[] { idPlanta },
                cancellationToken);

        if (planta is null)
            throw new NotFoundException("La planta no existe.");

 
        var periodo = await _unitOfWork.Periodos
            .ObtenerPorIdAsync(
                new object[] { idPeriodo },
                cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");


        var maquinas = await _unitOfWork.Maquinas
            .ObtenerActivasPorPlantaAsync(idPlanta);


        var producciones = await _unitOfWork.Producciones
            .ObtenerPorPeriodoYPlantaAsync(idPeriodo, idPlanta);

  
        var actividades = await _unitOfWork.Actividades
            .ObtenerPorPeriodoYPlantaAsync(idPeriodo, idPlanta);


        decimal totalHorasProgramadas = producciones
            .Sum(p => p.HorasProgramadas);

        int actividadesPendientes = actividades.Count(
            a => a.Estado == EstadoActividad.Pendiente);

        int actividadesEnProceso = actividades.Count(
            a => a.Estado == EstadoActividad.EnProceso);

        int actividadesCompletadas = actividades.Count(
            a => a.Estado == EstadoActividad.Completada);

        int actividadesCanceladas = actividades.Count(
            a => a.Estado == EstadoActividad.Cancelada);

        var actividadesOperativas = actividades
            .Where(a => a.Estado != EstadoActividad.Cancelada)
            .ToList();

        decimal totalTiempoReparacion = actividadesOperativas
            .Sum(a => a.TiempoReparacionMinutos);

        decimal totalTiempoParada = actividadesOperativas
            .Sum(a => a.TiempoParadaMinutos);


        decimal? disponibilidad = null;

        if (totalHorasProgramadas > 0)
        {
            decimal horasParada = totalTiempoParada / 60m;

            disponibilidad = decimal.Round(
                ((totalHorasProgramadas - horasParada)
                    / totalHorasProgramadas) * 100m,
                2);
        }

      
        return new DashboardMantenimientoRespuestaDto
        {
            IdPeriodo = periodo.IdPeriodo,
            IdPlanta = planta.IdPlanta,
            NombrePlanta = planta.Nombre,
            FechaInicio = periodo.FechaInicio,
            FechaFin = periodo.FechaFin,

            TotalMaquinas = maquinas.Count,

            TotalHorasProgramadas = totalHorasProgramadas,

            TotalActividades = actividades.Count,

            ActividadesPendientes = actividadesPendientes,
            ActividadesEnProceso = actividadesEnProceso,
            ActividadesCompletadas = actividadesCompletadas,
            ActividadesCanceladas = actividadesCanceladas,

            TotalTiempoReparacionMinutos = totalTiempoReparacion,
            TotalTiempoParadaMinutos = totalTiempoParada,

            DisponibilidadPorcentaje = disponibilidad
        };
    }
}
