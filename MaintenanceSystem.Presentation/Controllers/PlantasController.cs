
using MaintenanceSystem.Application.DTOs.Plantas;
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
[ApiController]
[Route("api/[controller]")]
public class PlantasController : ControllerBase
{
    private readonly IPlantaService _plantaService;

    public PlantasController(IPlantaService plantaService)
    {
        _plantaService = plantaService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PlantaRespuestaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PlantaRespuestaDto>> Crear( [FromBody] CrearPlantaDto dto, CancellationToken cancellationToken)
    {
        var planta = await _plantaService.CrearAsync(  dto, cancellationToken);

        return CreatedAtAction(nameof(ObtenerPorId),
            new { id = planta.IdPlanta },
            planta);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<PlantaRespuestaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PlantaRespuestaDto>>> ObtenerTodas(
        CancellationToken cancellationToken)
    {
        var plantas = await _plantaService.ObtenerTodasAsync( cancellationToken);

        return Ok(plantas);
    }

    [HttpGet("activas")]
    [ProducesResponseType(typeof(List<PlantaRespuestaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PlantaRespuestaDto>>> ObtenerActivas(
        CancellationToken cancellationToken)
    {
        var plantas = await _plantaService.ObtenerActivasAsync( cancellationToken);

        return Ok(plantas);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PlantaRespuestaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlantaRespuestaDto>> ObtenerPorId( int id, CancellationToken cancellationToken)
    {
        var planta = await _plantaService.ObtenerPorIdAsync(  id, cancellationToken);

        if (planta is null)  return NotFound();

        return Ok(planta);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar( int id, [FromBody] ActualizarPlantaDto dto,CancellationToken cancellationToken)
    {
        await _plantaService.ActualizarAsync(
            id, dto, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/desactivar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Desactivar(int id, CancellationToken cancellationToken)
    {
        await _plantaService.DesactivarAsync(
            id, cancellationToken);

        return NoContent();
    }
}
