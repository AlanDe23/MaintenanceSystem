
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("periodo/{idPeriodo:int}/planta/{idPlanta:int}")]
    public async Task<IActionResult> ObtenerPorPeriodoYPlanta(int idPeriodo,  int idPlanta,CancellationToken cancellationToken)
    {
        var resultado = await _dashboardService.ObtenerPorPeriodoYPlantaAsync( idPeriodo, idPlanta, cancellationToken);

        return Ok(resultado);
    }
}
