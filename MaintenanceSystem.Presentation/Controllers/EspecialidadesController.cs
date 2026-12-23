using MaintenanceSystem.Application.DTOs.Especialidades;
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
[ApiController]
[Route("api/[controller]")]
public class EspecialidadesController : ControllerBase
{
    private readonly IEspecialidadService _especialidadService;

    public EspecialidadesController(IEspecialidadService especialidadService)
    {
        _especialidadService = especialidadService;
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] CrearEspecialidadDto dto,
        CancellationToken cancellationToken)
    {
        var respuesta = await _especialidadService.CrearAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = respuesta.IdEspecialidad },
            respuesta);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodas(
        CancellationToken cancellationToken)
    {
        var respuesta = await _especialidadService.ObtenerTodasAsync(cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId( int id, CancellationToken cancellationToken)
    {
        var respuesta = await _especialidadService.ObtenerPorIdAsync(id, cancellationToken);

        return Ok(respuesta);
    }

    [HttpGet("activas")]
    public async Task<IActionResult> ObtenerActivas( CancellationToken cancellationToken)
    {
        var respuesta = await _especialidadService.ObtenerActivasAsync(cancellationToken);

        return Ok(respuesta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar( int id,[FromBody] ActualizarEspecialidadDto dto, CancellationToken cancellationToken)
    {
        await _especialidadService.ActualizarAsync(id, dto, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/desactivar")]
    public async Task<IActionResult> Desactivar( int id, CancellationToken cancellationToken)
    {
        await _especialidadService.DesactivarAsync(id, cancellationToken);

        return NoContent();
    }
}