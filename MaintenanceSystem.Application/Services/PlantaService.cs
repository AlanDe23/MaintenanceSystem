
using MaintenanceSystem.Application.DTOs.Plantas;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using Mapster;
using System.ComponentModel.DataAnnotations;

namespace MaintenanceSystem.Application.Services;

public class PlantaService : IPlantaService
{
    private readonly IUnitOfWork _unitOfWork;

    public PlantaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PlantaRespuestaDto> CrearAsync( CrearPlantaDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Codigo))
            throw new ValidationException("El código de la planta es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ValidationException("El nombre de la planta es obligatorio.");

        string codigo = dto.Codigo.Trim().ToUpperInvariant();

        if (await _unitOfWork.Plantas.ExisteCodigoAsync(codigo))
            throw new ConflictException("Ya existe una planta con ese código.");

        var planta = dto.Adapt<Planta>();

        planta.Codigo = codigo;
        planta.Nombre = dto.Nombre.Trim();
        planta.Descripcion = dto.Descripcion?.Trim();
        planta.Activa = true;

        await _unitOfWork.Plantas.AgregarAsync(
            planta, cancellationToken);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return planta.Adapt<PlantaRespuestaDto>();
    }

    public async Task<PlantaRespuestaDto?> ObtenerPorIdAsync(int idPlanta, CancellationToken cancellationToken = default)
    {
        var planta = await _unitOfWork.Plantas.ObtenerPorIdAsync([idPlanta], cancellationToken);

        return planta?.Adapt<PlantaRespuestaDto>();
    }

    public async Task<List<PlantaRespuestaDto>> ObtenerTodasAsync( CancellationToken cancellationToken = default)
    {
        var plantas = await _unitOfWork.Plantas.ObtenerTodosAsync( cancellationToken);

        return plantas.Adapt<List<PlantaRespuestaDto>>();
    }

    public async Task<List<PlantaRespuestaDto>> ObtenerActivasAsync( CancellationToken cancellationToken = default)
    {
        var plantas = await _unitOfWork.Plantas.ObtenerActivasAsync();

        return plantas.Adapt<List<PlantaRespuestaDto>>();
    }

    public async Task ActualizarAsync( int idPlanta, ActualizarPlantaDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Codigo))
            throw new ValidationException("El código de la planta es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ValidationException("El nombre de la planta es obligatorio.");

        var planta = await _unitOfWork.Plantas.ObtenerPorIdAsync(
            [idPlanta], cancellationToken);

        if (planta is null)
            throw new NotFoundException("La planta no existe.");

        string codigo = dto.Codigo.Trim().ToUpperInvariant();

        var plantaConCodigo =
            await _unitOfWork.Plantas.ObtenerPorCodigoAsync(codigo);

        if (plantaConCodigo is not null &&
            plantaConCodigo.IdPlanta != idPlanta)
        {
            throw new ConflictException(
                "El código ya está registrado en otra planta.");
        }

        dto.Adapt(planta);

        planta.Codigo = codigo;
        planta.Nombre = dto.Nombre.Trim();
        planta.Descripcion = dto.Descripcion?.Trim();

        planta.ActualizarFechaModificacion();

        _unitOfWork.Plantas.Actualizar(planta);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }

    public async Task DesactivarAsync( int idPlanta,CancellationToken cancellationToken = default)
    {
        var planta = await _unitOfWork.Plantas.ObtenerPorIdAsync(
            [idPlanta], cancellationToken);

        if (planta is null)
            throw new NotFoundException("La planta no existe.");

        if (!planta.Activa)
            throw new ConflictException(
                "La planta ya está desactivada.");

        planta.Activa = false;

        planta.ActualizarFechaModificacion();

        _unitOfWork.Plantas.Actualizar(planta);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}
