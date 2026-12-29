
using MaintenanceSystem.Application.DTOs.ActividadesMantenimiento;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class ActividadesMantenimientoController : ControllerBase
{
    private readonly IActividadMantenimientoService _service;

    public ActividadesMantenimientoController(
        IActividadMantenimientoService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Crear( [FromBody] CrearActividadMantenimientoDto dto, CancellationToken cancellationToken)
    {
        var resultado = await _service.CrearAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = resultado.IdActividad },
            resultado);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId( int id, CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorIdAsync(
            id,
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("produccion/{idProduccion:int}")]
    public async Task<IActionResult> ObtenerPorProduccion(  int idProduccion, CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorProduccionAsync(
            idProduccion,
            cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("periodo/{idPeriodo:int}")]
    public async Task<IActionResult> ObtenerPorPeriodo( int idPeriodo, CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorPeriodoAsync(  idPeriodo, cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("periodo/{idPeriodo:int}/planta/{idPlanta:int}")]
    public async Task<IActionResult> ObtenerPorPeriodoYPlanta(int idPeriodo,  int idPlanta,  CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorPeriodoYPlantaAsync(  idPeriodo, idPlanta, cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("maquina/{idMaquina:int}")]
    public async Task<IActionResult> ObtenerPorMaquina( int idMaquina, CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorMaquinaAsync(idMaquina,  cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("tecnico/{idTecnico:int}")]
    public async Task<IActionResult> ObtenerPorTecnico(  int idTecnico, CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorTecnicoAsync( idTecnico, cancellationToken);

        return Ok(resultado);
    }

    [HttpGet("estado/{estado}")]
    public async Task<IActionResult> ObtenerPorEstado( EstadoActividad estado, CancellationToken cancellationToken)
    {
        var resultado = await _service.ObtenerPorEstadoAsync(  estado,  cancellationToken);

        return Ok(resultado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar( int id, [FromBody] ActualizarActividadMantenimientoDto dto,  CancellationToken cancellationToken)
    {
        var resultado = await _service.ActualizarAsync( id, dto, cancellationToken);

        return Ok(resultado);
    }

    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id,[FromBody] CambiarEstadoActividadDto dto,CancellationToken cancellationToken)
    {
        await _service.CambiarEstadoAsync(
            id,
            dto,
            cancellationToken);

        return NoContent();
    }



    [HttpPatch("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(  int id,  CancellationToken cancellationToken)
    {
        await _service.CancelarAsync(id, cancellationToken);

        return NoContent();
    }

}
