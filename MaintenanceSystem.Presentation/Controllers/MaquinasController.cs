using MaintenanceSystem.Application.DTOs.Maquinas;
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[Authorize(Roles = "Administrador")]
[ApiController]
[Route("api/[controller]")]
public class MaquinasController : ControllerBase
{
    private readonly IMaquinaService _maquinaService;

    public MaquinasController(IMaquinaService maquinaService)
    {
        _maquinaService = maquinaService;
    }

    [HttpPost]
    public async Task<IActionResult> Crear( [FromBody] CrearMaquinaDto dto, CancellationToken cancellationToken)
    {
        var resultado = await _maquinaService.CrearAsync(dto, cancellationToken);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.IdMaquina }, resultado);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodas( CancellationToken cancellationToken)
    {
        var resultado = await _maquinaService.ObtenerTodasAsync( cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(  int id, CancellationToken cancellationToken)
    {
        var resultado = await _maquinaService.ObtenerPorIdAsync( id, cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("planta/{idPlanta:int}")]
    public async Task<IActionResult> ObtenerPorPlanta( int idPlanta, CancellationToken cancellationToken)
    {
        var resultado = await _maquinaService.ObtenerPorPlantaAsync(  idPlanta, cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("planta/{idPlanta:int}/activas")]
    public async Task<IActionResult> ObtenerActivasPorPlanta(  int idPlanta,CancellationToken cancellationToken)
    {
        var resultado = await _maquinaService.ObtenerActivasPorPlantaAsync( idPlanta, cancellationToken);

        return Ok(resultado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar( int id, [FromBody] ActualizarMaquinaDto dto,  CancellationToken cancellationToken)
    {
        await _maquinaService.ActualizarAsync( id, dto, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/desactivar")]
    public async Task<IActionResult> Desactivar( int id, CancellationToken cancellationToken)
    {
        await _maquinaService.DesactivarAsync( id, cancellationToken);

        return NoContent();
    }
}