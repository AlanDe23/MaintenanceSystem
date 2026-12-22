
using MaintenanceSystem.Application.DTOs.Autenticacion;
using MaintenanceSystem.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MaintenanceSystem.Presentation.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginRespuestaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto,
        CancellationToken cancellationToken)
    {
        var respuesta = await _authService.LoginAsync( dto, cancellationToken);

        return Ok(respuesta);
    }


    [HttpPost("refresh")]
    [ProducesResponseType(typeof(RefreshTokenRespuestaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh( [FromBody] RefreshTokenDto dto,CancellationToken cancellationToken)
    {
        var respuesta = await _authService.RenovarTokenAsync( dto,cancellationToken);

        return Ok(respuesta);
    }


    [HttpPost("logout")]
    public async Task<IActionResult> CerrarSesion([FromBody] RefreshTokenDto dto,
    CancellationToken cancellationToken)
    {
        await _authService.CerrarSesionAsync( dto, cancellationToken);

        return NoContent();
    }


}
