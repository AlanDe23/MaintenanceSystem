using MaintenanceSystem.Application.DTOs.TiposMantenimiento;
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
[ApiController]
[Route("api/[controller]")]
public class TiposMantenimientoController : ControllerBase
{
    private readonly ITipoMantenimientoService _tipoMantenimientoService;

    public TiposMantenimientoController( ITipoMantenimientoService tipoMantenimientoService)
    {
        _tipoMantenimientoService = tipoMantenimientoService;
    }

    [HttpPost]
    public async Task<IActionResult> Crear( [FromBody] CrearTipoMantenimientoDto dto,CancellationToken cancellationToken)
    {
        var respuesta = await _tipoMantenimientoService.CrearAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = respuesta.IdTipoMantenimiento },
            respuesta);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos( CancellationToken cancellationToken)
    {
        var respuesta = await _tipoMantenimientoService.ObtenerTodosAsync(cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId( int id, CancellationToken cancellationToken)
    {
        var respuesta = await _tipoMantenimientoService.ObtenerPorIdAsync(id, cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("activos")]
    public async Task<IActionResult> ObtenerActivos(CancellationToken cancellationToken)
    {
        var respuesta = await _tipoMantenimientoService.ObtenerActivosAsync(cancellationToken);

        return Ok(respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarTipoMantenimientoDto dto, CancellationToken cancellationToken)
    {
        await _tipoMantenimientoService.ActualizarAsync(id, dto, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/desactivar")]
    public async Task<IActionResult> Desactivar( int id, CancellationToken cancellationToken)
    {
        await _tipoMantenimientoService.DesactivarAsync(id, cancellationToken);

        return NoContent();
    }
}