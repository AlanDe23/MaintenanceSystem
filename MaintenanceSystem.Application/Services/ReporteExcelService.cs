
using ClosedXML.Excel;
using MaintenanceSystem.Application.Interfaces.Services;

namespace MaintenanceSystem.Infrastructure.Services;

public class ReporteExcelService : IReporteExcelService
{
    private readonly IReporteMantenimientoService _reporteService;

    public ReporteExcelService(
        IReporteMantenimientoService reporteService)
    {
        _reporteService = reporteService;
    }

    public async Task<byte[]> ExportarReporteSemanalPorPlantaAsync(
        int idPeriodo,
        int idPlanta,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var reporte = await _reporteService.ObtenerReporteSemanalPorPlantaAsync(
            idPeriodo,
            idPlanta,
            cancellationToken);

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Reporte semanal");

        // =====================================================
        // TÍTULO PRINCIPAL
        // =====================================================

        worksheet.Range("A1:G1").Merge();

        worksheet.Cell("A1").Value =
            $"DISPONIBILIDAD DE MÁQUINAS - {reporte.CodigoPlanta}";

        AplicarEstiloTitulo(worksheet.Range("A1:G1"));

        worksheet.Row(1).Height = 40;
        worksheet.Row(2).Height = 12;
        worksheet.Row(3).Height = 12;

        worksheet.Row(1).Height = 40;

        // =====================================================
        // INFORMACIÓN DE LA PLANTA
        // =====================================================

        worksheet.Range("A4:B4").Merge();

        worksheet.Cell("A4").Value = "INFORMACIÓN DE LA PLANTA";

        AplicarEstiloTitulo(worksheet.Range("A4:B4"));

        worksheet.Cell("A5").Value = "Código de planta";
        worksheet.Cell("B5").Value = reporte.CodigoPlanta;

        worksheet.Cell("A6").Value = "Nombre de planta";
        worksheet.Cell("B6").Value = reporte.NombrePlanta;

        worksheet.Cell("A7").Value = "Fecha inicial";
        worksheet.Cell("B7").Value =
            reporte.FechaInicio.ToString("dd/MM/yyyy");

        worksheet.Cell("A8").Value = "Fecha final";
        worksheet.Cell("B8").Value =
            reporte.FechaFin.ToString("dd/MM/yyyy");

        AplicarEstiloTabla(worksheet.Range("A5:B8"));

        // =====================================================
        // RESUMEN GENERAL
        // =====================================================

        worksheet.Range("D4:E4").Merge();

        worksheet.Cell("D4").Value = "RESUMEN GENERAL";

        AplicarEstiloTitulo(worksheet.Range("D4:E4"));

        worksheet.Cell("D5").Value = "Total de máquinas";
        worksheet.Cell("E5").Value = reporte.TotalMaquinas;

        worksheet.Cell("D6").Value = "Horas programadas";
        worksheet.Cell("E6").Value = reporte.TotalHorasProgramadas;

        worksheet.Cell("D7").Value = "N.º de mantenimientos";
        worksheet.Cell("E7").Value = reporte.TotalActividades;

        worksheet.Cell("D8").Value = "Tiempo de reparación (min)";
        worksheet.Cell("E8").Value =
            reporte.TotalTiempoReparacionMinutos;

        worksheet.Cell("D9").Value = "Tiempo de parada (min)";
        worksheet.Cell("E9").Value =
            reporte.TotalTiempoParadaMinutos;

        worksheet.Cell("D10").Value = "Disponibilidad (%)";
        worksheet.Cell("E10").Value =
            reporte.DisponibilidadPorcentaje;

        AplicarEstiloTabla(worksheet.Range("D5:E10"));

        worksheet.Range("E6:E9").Style.NumberFormat.Format = "#,##0.00";
        worksheet.Range("E10").Style.NumberFormat.Format = "0.00";

        // =====================================================
        // RESUMEN OPERACIONAL POR MÁQUINA
        // =====================================================

        const int filaTituloMaquinas = 13;
        const int filaEncabezadoMaquinas = 14;

        worksheet.Range(
            filaTituloMaquinas,
            1,
            filaTituloMaquinas,
            7
        ).Merge();

        worksheet.Cell(filaTituloMaquinas, 1).Value =
            "RESUMEN OPERACIONAL POR MÁQUINA";

        AplicarEstiloTitulo(
            worksheet.Range(
                filaTituloMaquinas,
                1,
                filaTituloMaquinas,
                7
            )
        );

        string[] encabezadosMaquinas =
        {
            "Código",
            "Máquina",
            "Horas programadas",
            "N.º mantenimientos",
            "Tiempo reparación (min)",
            "Tiempo parada (min)",
            "Disponibilidad (%)"
        };

        for (int i = 0; i < encabezadosMaquinas.Length; i++)
        {
            worksheet.Cell(filaEncabezadoMaquinas, i + 1).Value =
                encabezadosMaquinas[i];
        }

        AplicarEstiloEncabezado(
            worksheet.Range(
                filaEncabezadoMaquinas,
                1,
                filaEncabezadoMaquinas,
                7
            )
        );

        int filaActual = filaEncabezadoMaquinas + 1;

        foreach (var maquina in reporte.Maquinas)
        {
            worksheet.Cell(filaActual, 1).Value =
                maquina.CodigoMaquina;

            worksheet.Cell(filaActual, 2).Value =
                maquina.NombreMaquina;

            worksheet.Cell(filaActual, 3).Value =
                maquina.HorasProgramadas;

            worksheet.Cell(filaActual, 4).Value =
                maquina.TotalActividades;

            worksheet.Cell(filaActual, 5).Value =
                maquina.TiempoReparacionMinutos;

            worksheet.Cell(filaActual, 6).Value =
                maquina.TiempoParadaMinutos;

            worksheet.Cell(filaActual, 7).Value =
                maquina.DisponibilidadPorcentaje;

            filaActual++;
        }

        // =====================================================
        // FILA TOTAL
        // =====================================================

        int filaTotal = filaActual;

        worksheet.Cell(filaTotal, 1).Value = "TOTAL";

        worksheet.Cell(filaTotal, 3).Value =
            reporte.TotalHorasProgramadas;

        worksheet.Cell(filaTotal, 4).Value =
            reporte.TotalActividades;

        worksheet.Cell(filaTotal, 5).Value =
            reporte.TotalTiempoReparacionMinutos;

        worksheet.Cell(filaTotal, 6).Value =
            reporte.TotalTiempoParadaMinutos;

        worksheet.Cell(filaTotal, 7).Value =
            reporte.DisponibilidadPorcentaje;

        worksheet.Range(filaTotal, 1, filaTotal, 7)
            .Style.Font.Bold = true;

        worksheet.Range(filaTotal, 1, filaTotal, 7)
            .Style.Fill.BackgroundColor = XLColor.LightGray;

        // =====================================================
        // FILA PROMEDIO
        // =====================================================

        int filaPromedio = filaTotal + 1;

        worksheet.Cell(filaPromedio, 1).Value = "PROMEDIO";

        if (reporte.TotalMaquinas > 0)
        {
            worksheet.Cell(filaPromedio, 3).Value =
                reporte.TotalHorasProgramadas / reporte.TotalMaquinas;

            worksheet.Cell(filaPromedio, 4).Value =
                (decimal)reporte.TotalActividades / reporte.TotalMaquinas;

            worksheet.Cell(filaPromedio, 5).Value =
                (decimal)reporte.TotalTiempoReparacionMinutos / reporte.TotalMaquinas;

            worksheet.Cell(filaPromedio, 6).Value =
                (decimal)reporte.TotalTiempoParadaMinutos / reporte.TotalMaquinas;

            worksheet.Cell(filaPromedio, 7).Value =
                reporte.Maquinas.Average(m => m.DisponibilidadPorcentaje);
        }

        worksheet.Range(filaPromedio, 1, filaPromedio, 7)
            .Style.Font.Bold = true;

        // Bordes del resumen operacional

        AplicarEstiloTabla(
            worksheet.Range(
                filaEncabezadoMaquinas,
                1,
                filaPromedio,
                7
            )
        );

        worksheet.Range(
            filaEncabezadoMaquinas + 1,
            3,
            filaPromedio,
            7
        ).Style.NumberFormat.Format = "#,##0.00";

        worksheet.Range(
            filaEncabezadoMaquinas + 1,
            7,
            filaTotal,
            7
        ).Style.NumberFormat.Format = "0.00";

        // =====================================================
        // DETALLE DE MANTENIMIENTOS
        // =====================================================

        int filaTituloDetalle = filaPromedio + 3;
        int filaEncabezadoDetalle = filaTituloDetalle + 1;

        worksheet.Range(
            filaTituloDetalle,
            1,
            filaTituloDetalle,
            11
        ).Merge();

        worksheet.Cell(filaTituloDetalle, 1).Value =
            "DETALLE DE MANTENIMIENTOS";

        AplicarEstiloTitulo(
            worksheet.Range(
                filaTituloDetalle,
                1,
                filaTituloDetalle,
                11
            )
        );

        string[] encabezadosDetalle =
        {
            "Código máquina",
            "Máquina",
            "Fecha",
            "Tipo mantenimiento",
            "Especialidad",
            "Técnico",
            "Descripción",
            "Causa",
            "Tiempo reparación (min)",
            "Tiempo parada (min)",
            "Estado"
        };

        for (int i = 0; i < encabezadosDetalle.Length; i++)
        {
            worksheet.Cell(filaEncabezadoDetalle, i + 1).Value =
                encabezadosDetalle[i];
        }

        AplicarEstiloEncabezado(
            worksheet.Range(
                filaEncabezadoDetalle,
                1,
                filaEncabezadoDetalle,
                11
            )
        );

        int filaDetalle = filaEncabezadoDetalle + 1;

        foreach (var maquina in reporte.Maquinas)
        {
            foreach (var actividad in maquina.Actividades)
            {
                worksheet.Cell(filaDetalle, 1).Value =
                    maquina.CodigoMaquina;

                worksheet.Cell(filaDetalle, 2).Value =
                    maquina.NombreMaquina;

                worksheet.Cell(filaDetalle, 3).Value =
                    actividad.FechaActividad;

                worksheet.Cell(filaDetalle, 4).Value =
                    actividad.TipoMantenimiento;

                worksheet.Cell(filaDetalle, 5).Value =
                    actividad.Especialidad;

                worksheet.Cell(filaDetalle, 6).Value =
                    actividad.Tecnico;

                worksheet.Cell(filaDetalle, 7).Value =
                    actividad.Descripcion;

                worksheet.Cell(filaDetalle, 8).Value =
                    actividad.Causa;

                worksheet.Cell(filaDetalle, 9).Value =
                    actividad.TiempoReparacionMinutos;

                worksheet.Cell(filaDetalle, 10).Value =
                    actividad.TiempoParadaMinutos;

                worksheet.Cell(filaDetalle, 11).Value =
                    actividad.Estado;

                filaDetalle++;
            }
        }

        // Bordes del detalle

        if (filaDetalle > filaEncabezadoDetalle + 1)
        {
            AplicarEstiloTabla(
                worksheet.Range(
                    filaEncabezadoDetalle,
                    1,
                    filaDetalle - 1,
                    11
                )
            );

            worksheet.Range(
                filaEncabezadoDetalle + 1,
                3,
                filaDetalle - 1,
                3
            ).Style.DateFormat.Format = "dd/MM/yyyy";

            worksheet.Range(
                filaEncabezadoDetalle + 1,
                9,
                filaDetalle - 1,
                10
            ).Style.NumberFormat.Format = "#,##0";
        }
        else
        {
            worksheet.Cell(filaDetalle, 1).Value =
                "No hay mantenimientos registrados.";

            worksheet.Range(
                filaDetalle,
                1,
                filaDetalle,
                11
            ).Merge();

            worksheet.Cell(filaDetalle, 1)
                .Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;
        }

        // =====================================================
        // FORMATO GENERAL
        // =====================================================

        worksheet.Columns().AdjustToContents();

        // Evitar que algunas columnas queden demasiado estrechas
        worksheet.Column(1).Width = Math.Max(
            worksheet.Column(1).Width, 16);

        worksheet.Column(2).Width = Math.Max(
            worksheet.Column(2).Width, 22);

        worksheet.Column(7).Width = Math.Max(
            worksheet.Column(7).Width, 35);

        worksheet.Column(8).Width = Math.Max(
            worksheet.Column(8).Width, 30);

        worksheet.Column(11).Width = Math.Max(
            worksheet.Column(11).Width, 16);

        // Ajustar texto en las columnas de descripción y causa
        worksheet.Column(7).Style.Alignment.WrapText = true;
        worksheet.Column(8).Style.Alignment.WrapText = true;

        worksheet.SheetView.FreezeRows(filaEncabezadoMaquinas);

        // Configuración de impresión
        worksheet.PageSetup.PageOrientation =
            XLPageOrientation.Landscape;

        worksheet.PageSetup.FitToPages(1, 0);

        worksheet.PageSetup.Margins.Top = 0.5;
        worksheet.PageSetup.Margins.Bottom = 0.5;
        worksheet.PageSetup.Margins.Left = 0.3;
        worksheet.PageSetup.Margins.Right = 0.3;

        using var memoryStream = new MemoryStream();

        workbook.SaveAs(memoryStream);

        return memoryStream.ToArray();
    }

    // =========================================================
    // MÉTODOS AUXILIARES DE FORMATO
    // =========================================================

    private static void AplicarEstiloTitulo(IXLRange rango)
    {
        rango.Style.Font.Bold = true;
        rango.Style.Font.FontSize = 12;

        rango.Style.Fill.BackgroundColor = XLColor.MediumSeaGreen;

        rango.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        rango.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;
    }

    private static void AplicarEstiloEncabezado(IXLRange rango)
    {
        rango.Style.Font.Bold = true;

        rango.Style.Fill.BackgroundColor = XLColor.LightGray;

        rango.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        rango.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;

        rango.Style.Alignment.WrapText = true;
    }

    private static void AplicarEstiloTabla(IXLRange rango)
    {
        rango.Style.Border.OutsideBorder =
            XLBorderStyleValues.Thin;

        rango.Style.Border.InsideBorder =
            XLBorderStyleValues.Thin;

        rango.Style.Alignment.Vertical =
            XLAlignmentVerticalValues.Center;
    }
}
