
using MaintenanceSystem.Application.DTOs.Reportes;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Application.Services;

public class ReporteMantenimientoService : IReporteMantenimientoService
{
    private readonly IUnitOfWork _unitOfWork;

    private const decimal NivelServicioMinimo = 85m;

    public ReporteMantenimientoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ReporteSemanalPlantaRespuestaDto> ObtenerReporteSemanalPorPlantaAsync(
        int idPeriodo,
        int idPlanta,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var planta = await _unitOfWork.Plantas.ObtenerPorIdAsync(
            new object[] { idPlanta },
            cancellationToken);

        if (planta is null)
            throw new NotFoundException("La planta no existe.");

        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(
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

            // Todas las actividades se conservan para el detalle.
            var actividadesMaquina = actividades
                .Where(a => a.Produccion.IdMaquina == maquina.IdMaquina)
                .ToList();

            // Solamente las actividades completadas participan
            // en los cálculos de los indicadores.
            var actividadesCompletadas = actividadesMaquina
                .Where(a => a.Estado == EstadoActividad.Completada)
                .ToList();

            decimal horasProgramadas = produccion?.HorasProgramadas ?? 0m;

            decimal tiempoReparacion = actividadesCompletadas
                .Sum(a => a.TiempoReparacionHoras);

            decimal tiempoParada = actividadesCompletadas
                .Sum(a => a.TiempoParadaHoras);

            // Cálculo de disponibilidad.
            decimal? disponibilidad = null;

            if (horasProgramadas > 0)
            {
                disponibilidad = decimal.Round(
                    ((horasProgramadas - tiempoParada) / horasProgramadas) * 100m,
                    2);
            }

            // Cálculo del nivel de servicio.
            decimal? nivelServicio = null;
            bool? cumpleNivelServicio = null;

            if (horasProgramadas > 0)
            {
                decimal nivelCalculado =
                    ((horasProgramadas - tiempoReparacion)
                    / horasProgramadas) * 100m;

                nivelServicio = decimal.Round(
                    Math.Max(0m, nivelCalculado),
                    2);

                cumpleNivelServicio =
                    nivelServicio >= NivelServicioMinimo;
            }

            detalleMaquinas.Add(new ReporteMaquinaRespuestaDto
            {
                IdMaquina = maquina.IdMaquina,
                CodigoMaquina = maquina.Codigo ?? string.Empty,
                NombreMaquina = maquina.Nombre,

                HorasProgramadas = horasProgramadas,

                // Cantidad de mantenimientos completados.
                TotalActividades = actividadesCompletadas.Count,

                TiempoReparacionHoras = tiempoReparacion,
                TiempoParadaHoras = tiempoParada,

                DisponibilidadPorcentaje = disponibilidad,

                NivelServicioPorcentaje = nivelServicio,
                CumpleNivelServicio = cumpleNivelServicio,

                // Se conservan todas las actividades en el detalle.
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
                        TiempoReparacionHoras = a.TiempoReparacionHoras,
                        TiempoParadaHoras = a.TiempoParadaHoras,
                        Estado = a.Estado.ToString()
                    })
                    .ToList(),

                Causas = string.Join(
                    Environment.NewLine,
                    actividadesMaquina
                        .Where(a => !string.IsNullOrWhiteSpace(a.Causa))
                        .Select(a => a.Causa!)
                        .Distinct())
            });
        }

        // Totales generales de la planta.
        decimal totalHorasProgramadas = detalleMaquinas
            .Sum(m => m.HorasProgramadas);

        decimal totalTiempoReparacion = detalleMaquinas
            .Sum(m => m.TiempoReparacionHoras);

        decimal totalTiempoParada = detalleMaquinas
            .Sum(m => m.TiempoParadaHoras);

        int totalActividades = detalleMaquinas
            .Sum(m => m.TotalActividades);

        // Disponibilidad general.
        decimal? disponibilidadGeneral = null;

        if (totalHorasProgramadas > 0)
        {
            disponibilidadGeneral = decimal.Round(
                ((totalHorasProgramadas - totalTiempoParada)
                    / totalHorasProgramadas) * 100m,
                2);
        }

        // Nivel de servicio general.
        decimal? nivelServicioGeneral = null;
        bool? cumpleNivelServicioGeneral = null;

        if (totalHorasProgramadas > 0)
        {
            decimal nivelCalculado =
                ((totalHorasProgramadas - totalTiempoReparacion)
                / totalHorasProgramadas) * 100m;

            nivelServicioGeneral = decimal.Round(
                Math.Max(0m, nivelCalculado),
                2);

            cumpleNivelServicioGeneral =
                nivelServicioGeneral >= NivelServicioMinimo;
        }

        return new ReporteSemanalPlantaRespuestaDto
        {
            IdPeriodo = periodo.IdPeriodo,
            IdPlanta = planta.IdPlanta,

            CodigoPlanta = planta.Codigo ?? string.Empty,
            NombrePlanta = planta.Nombre,

            FechaInicio = periodo.FechaInicio,
            FechaFin = periodo.FechaFin,

            TotalMaquinas = detalleMaquinas.Count,

            TotalHorasProgramadas = totalHorasProgramadas,

            TotalActividades = totalActividades,

            TotalTiempoReparacionHoras = totalTiempoReparacion,
            TotalTiempoParadaHoras = totalTiempoParada,

            DisponibilidadPorcentaje = disponibilidadGeneral,

            NivelServicioPorcentaje = nivelServicioGeneral,
            CumpleNivelServicio = cumpleNivelServicioGeneral,

            Maquinas = detalleMaquinas
        };
    }
}
