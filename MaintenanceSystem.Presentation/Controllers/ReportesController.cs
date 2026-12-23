
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class ReportesController : ControllerBase
{
    private readonly IReporteMantenimientoService _reporteService;
    private readonly IReporteExcelService _reporteExcelService;

    public ReportesController(IReporteMantenimientoService reporteService  , IReporteExcelService reporteExcelService)
    {
        _reporteService = reporteService;
        _reporteExcelService = reporteExcelService;
    }

    [HttpGet("semanal/planta/{idPlanta:int}/periodo/{idPeriodo:int}")]
    public async Task<IActionResult> ObtenerReporteSemanal( int idPlanta, int idPeriodo, CancellationToken cancellationToken)
    {
        var resultado = await _reporteService .ObtenerReporteSemanalPorPlantaAsync( idPeriodo, idPlanta, cancellationToken);

        return Ok(resultado);
    }



    [HttpGet("semanal/planta/{idPlanta:int}/periodo/{idPeriodo:int}/excel")]
    public async Task<IActionResult> DescargarReporteExcel( int idPlanta, int idPeriodo,CancellationToken cancellationToken)
    {
        var archivo = await _reporteExcelService .ExportarReporteSemanalPorPlantaAsync( idPeriodo,idPlanta, cancellationToken);

        var nombreArchivo = $"Reporte_Mantenimiento_Planta_{idPlanta}_{idPeriodo}.xlsx";

        return File(archivo,"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", nombreArchivo);
    }



}
