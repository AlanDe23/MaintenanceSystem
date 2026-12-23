using MaintenanceSystem.Application.DTOs.TiposMantenimiento;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using Mapster;

namespace MaintenanceSystem.Application.Services;

public class TipoMantenimientoService : ITipoMantenimientoService
{
    private readonly IUnitOfWork _unitOfWork;

    public TipoMantenimientoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TipoMantenimientoRespuestaDto> CrearAsync( CrearTipoMantenimientoDto dto,CancellationToken cancellationToken = default)
    {
        string nombre = dto.Nombre.Trim();

        if (await _unitOfWork.TiposMantenimiento.ExisteNombreAsync(nombre))
          throw new ConflictException("Ya existe un tipo de mantenimiento con ese nombre.");

        var tipo = dto.Adapt<TipoMantenimiento>();

        tipo.Nombre = nombre;
        tipo.Descripcion = dto.Descripcion?.Trim();

        await _unitOfWork.TiposMantenimiento.AgregarAsync(tipo, cancellationToken);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return tipo.Adapt<TipoMantenimientoRespuestaDto>();
    }

    public async Task<TipoMantenimientoRespuestaDto> ObtenerPorIdAsync( int id, CancellationToken cancellationToken = default)
    {
        var tipo = await _unitOfWork.TiposMantenimiento.ObtenerPorIdAsync( new object[] { id },  cancellationToken);

        if (tipo is null)
            throw new NotFoundException("El tipo de mantenimiento no existe.");

        return tipo.Adapt<TipoMantenimientoRespuestaDto>();
    }

    public async Task<List<TipoMantenimientoRespuestaDto>> ObtenerTodosAsync( CancellationToken cancellationToken = default)
    {
        var tipos = await _unitOfWork.TiposMantenimiento.ObtenerTodosAsync(cancellationToken);

        return tipos.Adapt<List<TipoMantenimientoRespuestaDto>>();
    }

    public async Task<List<TipoMantenimientoRespuestaDto>> ObtenerActivosAsync(CancellationToken cancellationToken = default)
    {
        var tipos = await _unitOfWork.TiposMantenimiento.ObtenerActivosAsync();

        return tipos.Adapt<List<TipoMantenimientoRespuestaDto>>();
    }

    public async Task ActualizarAsync(int id, ActualizarTipoMantenimientoDto dto, CancellationToken cancellationToken = default)
    {
        var tipo = await _unitOfWork.TiposMantenimiento.ObtenerPorIdAsync( new object[] { id }, cancellationToken);

        if (tipo is null)  throw new NotFoundException("El tipo de mantenimiento no existe.");

        string nombre = dto.Nombre.Trim();

        if (await _unitOfWork.TiposMantenimiento.ExisteNombreAsync(nombre)
            && !string.Equals(tipo.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
        {
            throw new ConflictException("Ya existe otro tipo de mantenimiento con ese nombre.");
        }

        tipo.Nombre = nombre;
        tipo.Descripcion = dto.Descripcion?.Trim();

        _unitOfWork.TiposMantenimiento.Actualizar(tipo);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }

    public async Task DesactivarAsync( int id, CancellationToken cancellationToken = default)
    {
        var tipo = await _unitOfWork.TiposMantenimiento.ObtenerPorIdAsync( new object[] { id }, cancellationToken);

        if (tipo is null)
            throw new NotFoundException("El tipo de mantenimiento no existe.");

        if (!tipo.Activo)
            throw new ConflictException("El tipo de mantenimiento ya está inactivo.");

        tipo.Activo = false;

        _unitOfWork.TiposMantenimiento.Actualizar(tipo);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}