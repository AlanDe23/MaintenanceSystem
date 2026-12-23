using MaintenanceSystem.Application.DTOs.Tecnicos;
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
[ApiController]
[Route("api/[controller]")]
public class TecnicosController : ControllerBase
{
    private readonly ITecnicoService _tecnicoService;

    public TecnicosController(ITecnicoService tecnicoService)
    {
        _tecnicoService = tecnicoService;
    }

    [HttpPost]
    public async Task<IActionResult> Crear( [FromBody] CrearTecnicoDto dto, CancellationToken cancellationToken)
    {
        var respuesta = await _tecnicoService.CrearAsync(dto, cancellationToken);

        return CreatedAtAction( nameof(ObtenerPorId), new { id = respuesta.IdTecnico }, respuesta);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos(
        CancellationToken cancellationToken)
    {
        var respuesta = await _tecnicoService.ObtenerTodosAsync(cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId( int id,  CancellationToken cancellationToken)
    {
        var respuesta = await _tecnicoService.ObtenerPorIdAsync(id, cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("activos")]
    public async Task<IActionResult> ObtenerActivos( CancellationToken cancellationToken)
    {
        var respuesta = await _tecnicoService.ObtenerActivosAsync(cancellationToken);

        return Ok(respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar( int id, [FromBody] ActualizarTecnicoDto dto, CancellationToken cancellationToken)
    {
        await _tecnicoService.ActualizarAsync(id, dto, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/desactivar")]
    public async Task<IActionResult> Desactivar( int id, CancellationToken cancellationToken)
    {
        await _tecnicoService.DesactivarAsync(id, cancellationToken);

        return NoContent();
    }
}