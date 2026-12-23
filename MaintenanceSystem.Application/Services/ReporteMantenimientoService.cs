
using MaintenanceSystem.Application.DTOs.Reportes;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.Services;

public class ReporteMantenimientoService : IReporteMantenimientoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReporteMantenimientoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }



    public async Task<ReporteSemanalPlantaRespuestaDto>
        ObtenerReporteSemanalPorPlantaAsync(
            int idPeriodo,
            int idPlanta,
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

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

        var detalleMaquinas = new List<ReporteMaquinaRespuestaDto>();

        foreach (var maquina in maquinas)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var produccion = producciones.FirstOrDefault(
                p => p.IdMaquina == maquina.IdMaquina);

            var actividadesMaquina = actividades
                .Where(a => a.Produccion.IdMaquina == maquina.IdMaquina)
                .ToList();

            var actividadesOperativas = actividadesMaquina
                .Where(a => a.Estado != EstadoActividad.Cancelada)
                .ToList();

            decimal horasProgramadas = produccion?.HorasProgramadas ?? 0m;

            decimal tiempoReparacion = actividadesOperativas
                .Sum(a => a.TiempoReparacionMinutos);

            decimal tiempoParada = actividadesOperativas
                .Sum(a => a.TiempoParadaMinutos);

            decimal? disponibilidad = null;

            if (horasProgramadas > 0)
            {
                decimal horasParada = tiempoParada / 60m;

                disponibilidad = decimal.Round(
                    ((horasProgramadas - horasParada) / horasProgramadas) * 100m,
                    2);
            }

            detalleMaquinas.Add(new ReporteMaquinaRespuestaDto
            {
                IdMaquina = maquina.IdMaquina,
                CodigoMaquina = maquina.Codigo,
                NombreMaquina = maquina.Nombre,

                HorasProgramadas = horasProgramadas,

                TotalActividades = actividadesMaquina.Count,

                TiempoReparacionMinutos = tiempoReparacion,
                TiempoParadaMinutos = tiempoParada,

                DisponibilidadPorcentaje = disponibilidad,

                Actividades = actividadesMaquina
                    .OrderBy(a => a.FechaActividad)
                    .Select(a => new ReporteActividadRespuestaDto
                    {
                        IdActividad = a.IdActividad,
                        TipoMantenimiento = a.TipoMantenimiento.Nombre,
                        Especialidad = a.Especialidad.Nombre,
                        Tecnico = a.Tecnico.Nombre,
                        FechaActividad = a.FechaActividad,
                        Descripcion = a.Descripcion,
                        Causa = a.Causa,
                        TiempoReparacionMinutos = (int)a.TiempoReparacionMinutos,
                        TiempoParadaMinutos = (int)a.TiempoParadaMinutos,
                        Estado = a.Estado.ToString()
                    })
                    .ToList(),

                Causas = string.Join(
                    Environment.NewLine,
                    actividadesMaquina
                        .Where(a => !string.IsNullOrWhiteSpace(a.Causa))
                        .Select(a => a.Causa)
                        .Distinct())
            });
        }

        decimal totalHorasProgramadas = detalleMaquinas
            .Sum(m => m.HorasProgramadas);

        decimal totalTiempoReparacion = detalleMaquinas
            .Sum(m => m.TiempoReparacionMinutos);

        decimal totalTiempoParada = detalleMaquinas
            .Sum(m => m.TiempoParadaMinutos);

        int totalActividades = detalleMaquinas
            .Sum(m => m.TotalActividades);

        decimal? disponibilidadGeneral = null;

        if (totalHorasProgramadas > 0)
        {
            decimal horasParada = totalTiempoParada / 60m;

            disponibilidadGeneral = decimal.Round(
                ((totalHorasProgramadas - horasParada)
                    / totalHorasProgramadas) * 100m,
                2);
        }

        return new ReporteSemanalPlantaRespuestaDto
        {
            IdPeriodo = periodo.IdPeriodo,
            IdPlanta = planta.IdPlanta,

            CodigoPlanta = planta.Codigo,
            NombrePlanta = planta.Nombre,

            FechaInicio = periodo.FechaInicio,
            FechaFin = periodo.FechaFin,

            TotalMaquinas = detalleMaquinas.Count,

            TotalHorasProgramadas = totalHorasProgramadas,

            TotalActividades = totalActividades,

            TotalTiempoReparacionMinutos = totalTiempoReparacion,
            TotalTiempoParadaMinutos = totalTiempoParada,

            DisponibilidadPorcentaje = disponibilidadGeneral,

            Maquinas = detalleMaquinas
        };
    }


}
