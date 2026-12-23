using MaintenanceSystem.Application.DTOs.Tecnicos;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using Mapster;

namespace MaintenanceSystem.Application.Services;

public class TecnicoService : ITecnicoService
{
    private readonly IUnitOfWork _unitOfWork;

    public TecnicoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TecnicoRespuestaDto> CrearAsync( CrearTecnicoDto dto, CancellationToken cancellationToken = default)
    {
        string nombre = dto.Nombre.Trim();

        if (await _unitOfWork.Tecnicos.ExisteNombreAsync(nombre))
            throw new ConflictException("Ya existe un técnico con ese nombre."); 



        var tecnico = dto.Adapt<Tecnico>();

        tecnico.Nombre = nombre;
        tecnico.Telefono = dto.Telefono?.Trim(); 

        if (!await _unitOfWork.Especialidades.ExisteAsync(dto.IdEspecialidad))
            throw new NotFoundException("La especialidad no existe.");

        tecnico.IdEspecialidad = dto.IdEspecialidad;

        await _unitOfWork.Tecnicos.AgregarAsync(tecnico, cancellationToken);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return tecnico.Adapt<TecnicoRespuestaDto>();
    }

    public async Task<TecnicoRespuestaDto> ObtenerPorIdAsync(int id,CancellationToken cancellationToken = default)
    {
        var tecnico = await _unitOfWork.Tecnicos.ObtenerPorIdAsync(
            new object[] { id },
            cancellationToken);

        if (tecnico is null)throw new NotFoundException("El técnico no existe.");

        return tecnico.Adapt<TecnicoRespuestaDto>();
    }

    public async Task<List<TecnicoRespuestaDto>> ObtenerTodosAsync(  CancellationToken cancellationToken = default)
    {
        var tecnicos = await _unitOfWork.Tecnicos.ObtenerTodosAsync(cancellationToken);

        return tecnicos.Adapt<List<TecnicoRespuestaDto>>();
    }

    public async Task<List<TecnicoRespuestaDto>> ObtenerActivosAsync( CancellationToken cancellationToken = default)
    {
        var tecnicos = await _unitOfWork.Tecnicos.ObtenerActivosAsync();

        return tecnicos.Adapt<List<TecnicoRespuestaDto>>();
    }

    public async Task ActualizarAsync( int id,ActualizarTecnicoDto dto, CancellationToken cancellationToken = default)
    {
        var tecnico = await _unitOfWork.Tecnicos.ObtenerPorIdAsync(new object[] { id }, cancellationToken);

        if (tecnico is null)
            throw new NotFoundException("El técnico no existe.");

        string nombre = dto.Nombre.Trim();

        if (await _unitOfWork.Tecnicos.ExisteNombreAsync(nombre)
            && !string.Equals(tecnico.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
        {
            throw new ConflictException("Ya existe otro técnico con ese nombre.");
        }

        tecnico.Nombre = nombre;
        tecnico.Telefono = dto.Telefono?.Trim();

        tecnico.IdEspecialidad = dto.IdEspecialidad;

        if (!await _unitOfWork.Especialidades.ExisteAsync(dto.IdEspecialidad))
            throw new NotFoundException("La especialidad no existe.");


        _unitOfWork.Tecnicos.Actualizar(tecnico);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }

    public async Task DesactivarAsync(int id, CancellationToken cancellationToken = default)
    {
        var tecnico = await _unitOfWork.Tecnicos.ObtenerPorIdAsync(  new object[] { id }, cancellationToken);

        if (tecnico is null)
            throw new NotFoundException("El técnico no existe.");

        if (!tecnico.Activo)
            throw new ConflictException("El técnico ya está inactivo.");

        tecnico.Activo = false;

        _unitOfWork.Tecnicos.Actualizar(tecnico);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}