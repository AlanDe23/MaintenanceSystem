
using MaintenanceSystem.Application.DTOs.ProduccionesSemanales;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;
using Mapster;

namespace MaintenanceSystem.Application.Services;

public class ProduccionSemanalService : IProduccionSemanalService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProduccionSemanalService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ProduccionSemanalRespuestaDto>> GenerarAsync(  GenerarProduccionSemanalDto dto,  CancellationToken cancellationToken = default)
    {
     
        var planta = await _unitOfWork.Plantas.ObtenerPorIdAsync(new object[] { dto.IdPlanta }, cancellationToken);

        if (planta is null || !planta.Activa)
            throw new NotFoundException("La planta no existe o está inactiva.");

   
        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(
            new object[] { dto.IdPeriodo },
            cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");

        if (periodo.Estado != EstadoPeriodo.Abierto)
            throw new ConflictException(
                "No se pueden generar producciones para un período cerrado.");

    
        var maquinas = await _unitOfWork.Maquinas
            .ObtenerActivasPorPlantaAsync(dto.IdPlanta);

        if (maquinas.Count == 0)
            throw new ConflictException(
                "La planta no tiene máquinas activas.");

    
        var produccionesExistentes = await _unitOfWork.Producciones
            .ObtenerPorPeriodoYPlantaAsync(dto.IdPeriodo, dto.IdPlanta);

        var maquinasRegistradas = produccionesExistentes
            .Select(p => p.IdMaquina)
            .ToHashSet();


        var periodoAnterior = await _unitOfWork.Periodos
            .ObtenerPorFechaInicioAsync(periodo.FechaInicio.AddDays(-7));

        var horasAnteriores = new Dictionary<int, decimal>();

        if (periodoAnterior is not null)
        {
            var produccionesAnteriores = await _unitOfWork.Producciones
                .ObtenerPorPeriodoYPlantaAsync(
                    periodoAnterior.IdPeriodo,
                    dto.IdPlanta);

            horasAnteriores = produccionesAnteriores.ToDictionary(
                p => p.IdMaquina,
                p => p.HorasProgramadas);
        }

        foreach (var maquina in maquinas)
        {
            if (maquinasRegistradas.Contains(maquina.IdMaquina))
                continue;

            horasAnteriores.TryGetValue(
                maquina.IdMaquina,
                out decimal horasProgramadas);

            var produccion = new ProduccionSemanal
            {
                IdPeriodo = dto.IdPeriodo,
                IdMaquina = maquina.IdMaquina,
                HorasProgramadas = horasProgramadas
            };

            await _unitOfWork.Producciones
                .AgregarAsync(produccion, cancellationToken);
        }

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

       
        var resultado = await _unitOfWork.Producciones
            .ObtenerPorPeriodoYPlantaAsync(dto.IdPeriodo, dto.IdPlanta);

        return resultado
            .Select(MapearRespuesta)
            .ToList();
    }

    public async Task<ProduccionSemanalRespuestaDto> ObtenerPorIdAsync( int id, CancellationToken cancellationToken = default)
    {
        var produccion = await _unitOfWork.Producciones
            .ObtenerPorIdAsync(new object[] { id }, cancellationToken);

        if (produccion is null)
            throw new NotFoundException("La producción semanal no existe.");

        var maquina = await _unitOfWork.Maquinas.ObtenerPorIdAsync(
            new object[] { produccion.IdMaquina },
            cancellationToken);

        if (maquina is null)
            throw new NotFoundException("La máquina asociada no existe.");

        var respuesta = produccion.Adapt<ProduccionSemanalRespuestaDto>();
        respuesta.CodigoMaquina = maquina.Codigo ?? string.Empty;
        respuesta.NombreMaquina = maquina.Nombre;

        return respuesta;
    }

    public async Task<List<ProduccionSemanalRespuestaDto>> ObtenerPorPeriodoAsync(
        int idPeriodo,
        CancellationToken cancellationToken = default)
    {
        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(
            new object[] { idPeriodo },
            cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");

        var producciones = await _unitOfWork.Producciones
            .ObtenerPorPeriodoAsync(idPeriodo);

        return producciones
            .Select(MapearRespuesta)
            .ToList();
    }

    public async Task<List<ProduccionSemanalRespuestaDto>> ObtenerPorPeriodoYPlantaAsync(
        int idPeriodo,
        int idPlanta,
        CancellationToken cancellationToken = default)
    {
        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(
            new object[] { idPeriodo },
            cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");

        var planta = await _unitOfWork.Plantas.ObtenerPorIdAsync(
            new object[] { idPlanta },
            cancellationToken);

        if (planta is null)
            throw new NotFoundException("La planta no existe.");

        var producciones = await _unitOfWork.Producciones
            .ObtenerPorPeriodoYPlantaAsync(idPeriodo, idPlanta);

        return producciones
            .Select(MapearRespuesta)
            .ToList();
    }

    public async Task<List<ProduccionSemanalRespuestaDto>> ObtenerPorMaquinaAsync(
        int idMaquina,
        CancellationToken cancellationToken = default)
    {
        var maquina = await _unitOfWork.Maquinas.ObtenerPorIdAsync(
            new object[] { idMaquina },
            cancellationToken);

        if (maquina is null)
            throw new NotFoundException("La máquina no existe.");

        var producciones = await _unitOfWork.Producciones
            .ObtenerPorMaquinaAsync(idMaquina);

        return producciones.Select(p =>
        {
            var respuesta = p.Adapt<ProduccionSemanalRespuestaDto>();
            respuesta.CodigoMaquina = maquina.Codigo ?? string.Empty;
            respuesta.NombreMaquina = maquina.Nombre;
            return respuesta;
        }).ToList();
    }

    public async Task ActualizarHorasProgramadasAsync(
        int id,
        ActualizarHorasProgramadasDto dto,
        int idUsuario,
        CancellationToken cancellationToken = default)
    {
        if (idUsuario <= 0)
            throw new ConflictException("El usuario que realiza el cambio no es válido.");

    
        var produccion = await _unitOfWork.Producciones
            .ObtenerPorIdAsync(new object[] { id }, cancellationToken);

        if (produccion is null)
            throw new NotFoundException("La producción semanal no existe.");


        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(
            new object[] { produccion.IdPeriodo },
            cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");

        if (periodo.Estado != EstadoPeriodo.Abierto)
            throw new ConflictException(
                "No se pueden modificar las horas de un período cerrado.");


        if (produccion.HorasProgramadas == dto.HorasProgramadas)
            return;

     
        var historial = new HistorialHorasProgramadas
        {
            IdProduccion = produccion.IdProduccion,
            HorasAnteriores = produccion.HorasProgramadas,
            HorasNuevas = dto.HorasProgramadas,
            IdUsuario = idUsuario,
            Motivo = dto.Motivo
        };

        await _unitOfWork.HistorialHoras
            .AgregarAsync(historial, cancellationToken);

        produccion.HorasProgramadas = dto.HorasProgramadas;

        _unitOfWork.Producciones.Actualizar(produccion);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }

    private static ProduccionSemanalRespuestaDto MapearRespuesta( ProduccionSemanal produccion)
    {
        var respuesta = produccion.Adapt<ProduccionSemanalRespuestaDto>();

        respuesta.CodigoMaquina = produccion.Maquina.Codigo ?? string.Empty;
        respuesta.NombreMaquina = produccion.Maquina.Nombre;

        return respuesta;
    }
}
