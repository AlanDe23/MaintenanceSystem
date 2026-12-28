
using MaintenanceSystem.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Presentation.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        int statusCode = exception switch
        {
            ValidationException => StatusCodes.Status400BadRequest,

            AuthenticationException => StatusCodes.Status401Unauthorized,

            NotFoundException => StatusCodes.Status404NotFound,

            ConflictException => StatusCodes.Status409Conflict,

            _ => StatusCodes.Status500InternalServerError
        };

        switch (statusCode)
        {
            case StatusCodes.Status500InternalServerError:
                _logger.LogError(
                    exception,
                    "Error inesperado en el servidor. Ruta: {Ruta}",
                    httpContext.Request.Path);
                break;

            case StatusCodes.Status401Unauthorized:
                _logger.LogWarning(
                    "Intento de acceso no autorizado. Ruta: {Ruta}",
                    httpContext.Request.Path);
                break;

            case StatusCodes.Status400BadRequest:
            case StatusCodes.Status404NotFound:
            case StatusCodes.Status409Conflict:
                _logger.LogInformation(
                    "Solicitud rechazada. Código: {StatusCode}. Ruta: {Ruta}. Motivo: {Mensaje}",
                    statusCode,
                    httpContext.Request.Path,
                    exception.Message);
                break;
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode switch
            {
                400 => "Error de validación",
                401 => "No autorizado",
                404 => "Recurso no encontrado",
                409 => "Conflicto",
                _ => "Error interno del servidor"
            },
            Detail = statusCode == 500
                ? "Ocurrió un error inesperado. Intente nuevamente."
                : exception.Message,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}
