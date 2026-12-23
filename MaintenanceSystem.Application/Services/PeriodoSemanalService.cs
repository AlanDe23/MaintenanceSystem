using MaintenanceSystem.Application.DTOs.PeriodosSemanales;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;
using Mapster;

namespace MaintenanceSystem.Application.Services;

public class PeriodoSemanalService : IPeriodoSemanalService
{
    private readonly IUnitOfWork _unitOfWork;

    public PeriodoSemanalService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PeriodoSemanalRespuestaDto> CrearAsync(CrearPeriodoSemanalDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.FechaInicio.DayOfWeek != DayOfWeek.Monday)
        {
            throw new ConflictException(
                "La fecha de inicio del período debe ser un lunes.");
        }

        if (await _unitOfWork.Periodos
            .ExistePeriodoAsync(dto.FechaInicio))
        {
            throw new ConflictException(
                "Ya existe un período para esa semana.");
        }

        var periodo = new PeriodoSemanal
        {
            FechaInicio = dto.FechaInicio,
            FechaFin = dto.FechaInicio.AddDays(6),
            Estado = EstadoPeriodo.Abierto
        };

        await _unitOfWork.Periodos.AgregarAsync(
            periodo,
            cancellationToken);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return periodo.Adapt<PeriodoSemanalRespuestaDto>();
    }

    public async Task<PeriodoSemanalRespuestaDto> ObtenerPorIdAsync( int id, CancellationToken cancellationToken = default)
    {
        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync( new object[] { id }, cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");

        return periodo.Adapt<PeriodoSemanalRespuestaDto>();
    }

    public async Task<List<PeriodoSemanalRespuestaDto>> ObtenerTodosAsync( CancellationToken cancellationToken = default)
    {
        var periodos = await _unitOfWork.Periodos.ObtenerTodosAsync(cancellationToken);

        return periodos.Adapt<List<PeriodoSemanalRespuestaDto>>();
    }

    public async Task<List<PeriodoSemanalRespuestaDto>> ObtenerAbiertosAsync(
        CancellationToken cancellationToken = default)
    {
        var periodos = await _unitOfWork.Periodos.ObtenerAbiertosAsync();

        return periodos.Adapt<List<PeriodoSemanalRespuestaDto>>();
    }

    public async Task<List<PeriodoSemanalRespuestaDto>> ObtenerCerradosAsync(
        CancellationToken cancellationToken = default)
    {
        var periodos = await _unitOfWork.Periodos
            .ObtenerCerradosAsync();

        return periodos.Adapt<List<PeriodoSemanalRespuestaDto>>();
    }

    public async Task CerrarAsync( int id,  CancellationToken cancellationToken = default)
    {
        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(
            new object[] { id },
            cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");

        if (periodo.Estado == EstadoPeriodo.Cerrado)
        {
            throw new ConflictException(
                "El período semanal ya está cerrado.");
        }

        periodo.Estado = EstadoPeriodo.Cerrado;

        _unitOfWork.Periodos.Actualizar(periodo);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }
}