
using MaintenanceSystem.Application.DTOs.ProduccionesSemanales;
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MaintenanceSystem.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class ProduccionesSemanalesController : ControllerBase
{
    private readonly IProduccionSemanalService _service;

    public ProduccionesSemanalesController( IProduccionSemanalService service)
    {
        _service = service;
    }

    [HttpPost("generar")]
    public async Task<IActionResult> Generar([FromBody] GenerarProduccionSemanalDto dto, CancellationToken cancellationToken)
    {
        var resultado = await _service.GenerarAsync(dto, cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId( int id, CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorIdAsync(id, cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("periodo/{idPeriodo:int}")]
    public async Task<IActionResult> ObtenerPorPeriodo( int idPeriodo,CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorPeriodoAsync(
            idPeriodo,
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("periodo/{idPeriodo:int}/planta/{idPlanta:int}")]
    public async Task<IActionResult> ObtenerPorPeriodoYPlanta(int idPeriodo,  int idPlanta,  CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorPeriodoYPlantaAsync(
            idPeriodo,
            idPlanta,
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("maquina/{idMaquina:int}")]
    public async Task<IActionResult> ObtenerPorMaquina( int idMaquina,  CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorMaquinaAsync(
            idMaquina,
            cancellationToken);

        return Ok(resultado);
    }

    [HttpPatch("{id:int}/horas-programadas")]
    public async Task<IActionResult> ActualizarHorasProgramadas( int id,[FromBody] ActualizarHorasProgramadasDto dto, CancellationToken cancellationToken)
    {
        var idUsuarioClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(idUsuarioClaim, out int idUsuario))
            return Unauthorized();

        await _service.ActualizarHorasProgramadasAsync(
            id,
            dto,
            idUsuario,
            cancellationToken);

        return NoContent();
    }
}

