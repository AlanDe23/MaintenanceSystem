using MaintenanceSystem.Application.DTOs.Especialidades;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using Mapster;

namespace MaintenanceSystem.Application.Services;

public class EspecialidadService : IEspecialidadService
{
    private readonly IUnitOfWork _unitOfWork;

    public EspecialidadService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<EspecialidadRespuestaDto> CrearAsync( CrearEspecialidadDto dto, CancellationToken cancellationToken = default)
    {
        string nombre = dto.Nombre.Trim();

        if (await _unitOfWork.Especialidades.ExisteNombreAsync(nombre))
            throw new ConflictException("Ya existe una especialidad con ese nombre.");

        var especialidad = dto.Adapt<Especialidad>();

        especialidad.Nombre = nombre;

        await _unitOfWork.Especialidades.AgregarAsync( especialidad,cancellationToken);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return especialidad.Adapt<EspecialidadRespuestaDto>();
    }

    public async Task<EspecialidadRespuestaDto> ObtenerPorIdAsync( int id, CancellationToken cancellationToken = default)
    {
        var especialidad = await _unitOfWork.Especialidades.ObtenerPorIdAsync(
            new object[] { id },
            cancellationToken);

        if (especialidad is null)
            throw new NotFoundException("La especialidad no existe.");

        return especialidad.Adapt<EspecialidadRespuestaDto>();
    }

    public async Task<List<EspecialidadRespuestaDto>> ObtenerTodasAsync( CancellationToken cancellationToken = default)
    {
        var especialidades = await _unitOfWork.Especialidades.ObtenerTodosAsync(cancellationToken);

        return especialidades.Adapt<List<EspecialidadRespuestaDto>>();
    }

    public async Task<List<EspecialidadRespuestaDto>> ObtenerActivasAsync( CancellationToken cancellationToken = default)
    {
        var especialidades = await _unitOfWork.Especialidades.ObtenerActivasAsync();

        return especialidades.Adapt<List<EspecialidadRespuestaDto>>();
    }

    public async Task ActualizarAsync( int id, ActualizarEspecialidadDto dto,  CancellationToken cancellationToken = default)
    {
        var especialidad = await _unitOfWork.Especialidades.ObtenerPorIdAsync( new object[] { id },cancellationToken);

        if (especialidad is null)
            throw new NotFoundException("La especialidad no existe.");

        string nombre = dto.Nombre.Trim();

        if (await _unitOfWork.Especialidades.ExisteNombreAsync(nombre)
            && !string.Equals(
                especialidad.Nombre,
                nombre,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ConflictException("Ya existe otra especialidad con ese nombre.");
        }

        especialidad.Nombre = nombre;

        _unitOfWork.Especialidades.Actualizar(especialidad);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }

    public async Task DesactivarAsync( int id, CancellationToken cancellationToken = default)
    {
        var especialidad = await _unitOfWork.Especialidades.ObtenerPorIdAsync(new object[] { id }, cancellationToken);

        if (especialidad is null) throw new NotFoundException("La especialidad no existe.");

        if (!especialidad.Activa) throw new ConflictException("La especialidad ya está inactiva.");

        especialidad.Activa = false;

        _unitOfWork.Especialidades.Actualizar(especialidad);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}