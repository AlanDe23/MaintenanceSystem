using MaintenanceSystem.Application.DTOs.PeriodosSemanales;
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
[ApiController]
[Route("api/[controller]")]
public class PeriodosSemanalesController : ControllerBase
{
    private readonly IPeriodoSemanalService _periodoSemanalService;

    public PeriodosSemanalesController(IPeriodoSemanalService periodoSemanalService)
    {
        _periodoSemanalService = periodoSemanalService;
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearPeriodoSemanalDto dto, CancellationToken cancellationToken)
    {
        var respuesta = await _periodoSemanalService.CrearAsync( dto,cancellationToken);

        return CreatedAtAction( nameof(ObtenerPorId),  new { id = respuesta.IdPeriodo },
            respuesta);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos( CancellationToken cancellationToken)
    {
        var respuesta = await _periodoSemanalService.ObtenerTodosAsync( cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        var respuesta = await _periodoSemanalService.ObtenerPorIdAsync( id, cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("abiertos")]
    public async Task<IActionResult> ObtenerAbiertos(
        CancellationToken cancellationToken)
    {
        var respuesta = await _periodoSemanalService.ObtenerAbiertosAsync( cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("cerrados")]
    public async Task<IActionResult> ObtenerCerrados( CancellationToken cancellationToken)
    {
        var respuesta = await _periodoSemanalService.ObtenerCerradosAsync(  cancellationToken);

        return Ok(respuesta);
    }

    [HttpPatch("{id:int}/cerrar")]
    public async Task<IActionResult> Cerrar( int id, CancellationToken cancellationToken)
    {
        await _periodoSemanalService.CerrarAsync(  id,  cancellationToken);

        return NoContent();
    }
}