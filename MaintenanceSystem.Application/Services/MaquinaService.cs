using MaintenanceSystem.Application.DTOs.Maquinas;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using Mapster;

namespace MaintenanceSystem.Application.Services;

public class MaquinaService : IMaquinaService
{
    private readonly IUnitOfWork _unitOfWork;

    public MaquinaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MaquinaRespuestaDto> CrearAsync( CrearMaquinaDto dto, CancellationToken cancellationToken = default)
    {


        var planta = await _unitOfWork.Plantas
            .ObtenerPorIdAsync(new object[] { dto.IdPlanta }, cancellationToken);

        if (planta is null || !planta.Activa)
            throw new NotFoundException("La planta no existe o está inactiva.");

        string codigo = dto.Codigo.Trim();

        if (await _unitOfWork.Maquinas.ExisteCodigoAsync(dto.IdPlanta, codigo))
            throw new ConflictException("Ya existe una máquina con ese código en la planta.");

        var maquina = dto.Adapt<Maquina>();

        maquina.Codigo = codigo;
        maquina.Nombre = dto.Nombre.Trim();
        maquina.Descripcion = dto.Descripcion?.Trim();

        await _unitOfWork.Maquinas.AgregarAsync(maquina, cancellationToken);
        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return maquina.Adapt<MaquinaRespuestaDto>();
    }

    public async Task<MaquinaRespuestaDto> ObtenerPorIdAsync(  int id, CancellationToken cancellationToken = default)
    {
        var maquina = await _unitOfWork.Maquinas .ObtenerPorIdAsync(new object[] { id }, cancellationToken);

        if (maquina is null)
            throw new NotFoundException("La máquina no existe.");

        return maquina.Adapt<MaquinaRespuestaDto>();
    }

    public async Task<List<MaquinaRespuestaDto>> ObtenerTodasAsync( CancellationToken cancellationToken = default)
    {
        var maquinas = await _unitOfWork.Maquinas.ObtenerTodosAsync(cancellationToken);

        return maquinas.Adapt<List<MaquinaRespuestaDto>>();
    }

    public async Task<List<MaquinaRespuestaDto>> ObtenerPorPlantaAsync(int idPlanta, CancellationToken cancellationToken = default)
    {
        var maquinas = await _unitOfWork.Maquinas.ObtenerPorPlantaAsync(idPlanta);

        return maquinas.Adapt<List<MaquinaRespuestaDto>>();
    }

    public async Task<List<MaquinaRespuestaDto>> ObtenerActivasPorPlantaAsync( int idPlanta,CancellationToken cancellationToken = default)
    {
        var maquinas = await _unitOfWork.Maquinas .ObtenerActivasPorPlantaAsync(idPlanta);

        return maquinas.Adapt<List<MaquinaRespuestaDto>>();
    }

    public async Task ActualizarAsync( int id,ActualizarMaquinaDto dto,CancellationToken cancellationToken = default)
    {
        var maquina = await _unitOfWork.Maquinas  .ObtenerPorIdAsync(new object[] { id }, cancellationToken);

        if (maquina is null)
            throw new NotFoundException("La máquina no existe.");

        string codigo = dto.Codigo.Trim();

        if (await _unitOfWork.Maquinas.ExisteCodigoAsync(
            maquina.IdPlanta, codigo) && maquina.Codigo != codigo)
        {
            throw new ConflictException( "Ya existe otra máquina con ese código en la planta.");
        }

        maquina.Codigo = codigo;
        maquina.Nombre = dto.Nombre.Trim();
        maquina.Descripcion = dto.Descripcion?.Trim();

        _unitOfWork.Maquinas.Actualizar(maquina);

        await _unitOfWork.GuardarCambiosAsync();
    }

    public async Task DesactivarAsync( int id, CancellationToken cancellationToken = default)
    {
        var maquina = await _unitOfWork.Maquinas .ObtenerPorIdAsync(new object[] { id }, cancellationToken);

        if (maquina is null)
            throw new NotFoundException("La máquina no existe.");

        if (!maquina.Activa)
            throw new ConflictException("La máquina ya está inactiva.");

        maquina.Activa = false;

        _unitOfWork.Maquinas.Actualizar(maquina);

        await _unitOfWork.GuardarCambiosAsync();
    }
}