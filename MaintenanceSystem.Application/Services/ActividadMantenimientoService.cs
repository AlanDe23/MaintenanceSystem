
using MaintenanceSystem.Application.DTOs.ActividadesMantenimiento;
using MaintenanceSystem.Application.Exceptions;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;
using Mapster;

namespace MaintenanceSystem.Application.Services;

public class ActividadMantenimientoService : IActividadMantenimientoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ActividadMantenimientoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ActividadMantenimientoRespuestaDto> CrearAsync( CrearActividadMantenimientoDto dto, CancellationToken cancellationToken = default)
    {
        
        var produccion = await _unitOfWork.Producciones.ObtenerPorIdAsync(
            new object[] { dto.IdProduccion },
            cancellationToken);

        if (produccion is null)
            throw new NotFoundException("La producción semanal no existe.");
         
       
        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(new object[] { produccion.IdPeriodo }, cancellationToken); 

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");


        if (DateOnly.FromDateTime(dto.FechaActividad) < periodo.FechaInicio ||
          DateOnly.FromDateTime(dto.FechaActividad) > periodo.FechaFin)
        {
            throw new ConflictException(
                $"La fecha de la actividad debe estar dentro del período semanal: " +
                $"{periodo.FechaInicio:dd/MM/yyyy} al {periodo.FechaFin:dd/MM/yyyy}.");
        }


        if (periodo.Estado != EstadoPeriodo.Abierto)
            throw new ConflictException(
                "No se pueden registrar actividades en un período cerrado.");

      
        var tipo = await _unitOfWork.TiposMantenimiento.ObtenerPorIdAsync(
            new object[] { dto.IdTipoMantenimiento },
            cancellationToken);

        if (tipo is null || !tipo.Activo)
            throw new ConflictException(
                "El tipo de mantenimiento no existe o está inactivo.");

     
        var especialidad = await _unitOfWork.Especialidades.ObtenerPorIdAsync(
            new object[] { dto.IdEspecialidad },
            cancellationToken);

        if (especialidad is null || !especialidad.Activa)
            throw new ConflictException(
                "La especialidad no existe o está inactiva.");

    
        var tecnico = await _unitOfWork.Tecnicos.ObtenerPorIdAsync(
            new object[] { dto.IdTecnico },
            cancellationToken);

        if (tecnico is null || !tecnico.Activo)
            throw new ConflictException(
                "El técnico no existe o está inactivo.");

     
        var actividad = dto.Adapt<ActividadMantenimiento>();

        await _unitOfWork.Actividades.AgregarAsync(
            actividad,
            cancellationToken);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return await ObtenerPorIdAsync(
            actividad.IdActividad,
            cancellationToken);
    }

    public async Task<ActividadMantenimientoRespuestaDto> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var actividad = await _unitOfWork.Actividades.ObtenerPorIdAsync(
            new object[] { id },
            cancellationToken);

        if (actividad is null)
            throw new NotFoundException("La actividad de mantenimiento no existe.");

        return await MapearPorIdAsync(actividad, cancellationToken);
    }

    public async Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorProduccionAsync(int idProduccion, CancellationToken cancellationToken = default)
    {
        var produccion = await _unitOfWork.Producciones.ObtenerPorIdAsync(new object[] { idProduccion }, cancellationToken);

        if (produccion is null) throw new NotFoundException("La producción semanal no existe.");

        var actividades = await _unitOfWork.Actividades .ObtenerPorProduccionAsync(idProduccion);

        return actividades.Select(MapearRespuesta).ToList();
    }

    public async Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorPeriodoAsync( int idPeriodo, CancellationToken cancellationToken = default)
    {
        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(new object[] { idPeriodo }, cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");

        var actividades = await _unitOfWork.Actividades
            .ObtenerPorPeriodoAsync(idPeriodo);

        return actividades.Select(MapearRespuesta).ToList();
    }

    public async Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorPeriodoYPlantaAsync( int idPeriodo,int idPlanta, CancellationToken cancellationToken = default)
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

        var actividades = await _unitOfWork.Actividades
            .ObtenerPorPeriodoYPlantaAsync(idPeriodo, idPlanta);

        return actividades.Select(MapearRespuesta).ToList();
    }

    public async Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorMaquinaAsync( int idMaquina, CancellationToken cancellationToken = default)
    {
        var maquina = await _unitOfWork.Maquinas.ObtenerPorIdAsync(new object[] { idMaquina },  cancellationToken);

        if (maquina is null)
            throw new NotFoundException("La máquina no existe.");

        var actividades = await _unitOfWork.Actividades
            .ObtenerPorMaquinaAsync(idMaquina);

        return actividades.Select(MapearRespuesta).ToList();
    }

    public async Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorTecnicoAsync( int idTecnico,  CancellationToken cancellationToken = default)
    {
        var tecnico = await _unitOfWork.Tecnicos.ObtenerPorIdAsync(
            new object[] { idTecnico },
            cancellationToken);

        if (tecnico is null)
            throw new NotFoundException("El técnico no existe.");

        var actividades = await _unitOfWork.Actividades
            .ObtenerPorTecnicoAsync(idTecnico);

        return actividades.Select(MapearRespuesta).ToList();
    }

    public async Task<List<ActividadMantenimientoRespuestaDto>> ObtenerPorEstadoAsync(EstadoActividad estado,  CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(estado))
            throw new ConflictException("El estado de actividad no es válido.");

        var actividades = await _unitOfWork.Actividades
            .ObtenerPorEstadoAsync(estado);

        return actividades.Select(MapearRespuesta).ToList();
    }

    public async Task<ActividadMantenimientoRespuestaDto> ActualizarAsync( int id,ActualizarActividadMantenimientoDto dto,CancellationToken cancellationToken = default)
    {
       
        var actividad = await _unitOfWork.Actividades.ObtenerPorIdAsync(
            new object[] { id },
            cancellationToken);

        if (actividad is null)
            throw new NotFoundException("La actividad de mantenimiento no existe.");

      
        var produccion = await _unitOfWork.Producciones.ObtenerPorIdAsync(
            new object[] { actividad.IdProduccion },
            cancellationToken);

        if (produccion is null)
            throw new NotFoundException("La producción semanal no existe.");

        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(
            new object[] { produccion.IdPeriodo },
            cancellationToken);

        if (periodo is null)
            throw new NotFoundException("El período semanal no existe.");


        if (DateOnly.FromDateTime(actividad.FechaActividad) < periodo.FechaInicio ||
             DateOnly.FromDateTime(actividad.FechaActividad) > periodo.FechaFin)
        {
            throw new ConflictException(
                $"La fecha de la actividad debe estar dentro del período semanal: " +
                $"{periodo.FechaInicio:dd/MM/yyyy} al {periodo.FechaFin:dd/MM/yyyy}.");
        } 

        if (periodo.Estado != EstadoPeriodo.Abierto)
            throw new ConflictException(
                "No se pueden modificar actividades de un período cerrado.");

       
        var tipo = await _unitOfWork.TiposMantenimiento.ObtenerPorIdAsync(
            new object[] { dto.IdTipoMantenimiento },
            cancellationToken);

        if (tipo is null || !tipo.Activo)
            throw new ConflictException(
                "El tipo de mantenimiento no existe o está inactivo.");

        var especialidad = await _unitOfWork.Especialidades.ObtenerPorIdAsync(
            new object[] { dto.IdEspecialidad },
            cancellationToken);

        if (especialidad is null || !especialidad.Activa)
            throw new ConflictException(
                "La especialidad no existe o está inactiva.");

        var tecnico = await _unitOfWork.Tecnicos.ObtenerPorIdAsync(
            new object[] { dto.IdTecnico },
            cancellationToken);

        if (tecnico is null || !tecnico.Activo)
            throw new ConflictException(
                "El técnico no existe o está inactivo.");


        dto.Adapt(actividad);

        _unitOfWork.Actividades.Actualizar(actividad);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return await ObtenerPorIdAsync(id, cancellationToken);
    }

    private static ActividadMantenimientoRespuestaDto MapearRespuesta(  ActividadMantenimiento actividad)
    {
        var dto = actividad.Adapt<ActividadMantenimientoRespuestaDto>();

        dto.IdPeriodo = actividad.Produccion.IdPeriodo;
        dto.IdMaquina = actividad.Produccion.IdMaquina;
        dto.CodigoMaquina = actividad.Produccion.Maquina.Codigo ?? string.Empty;
        dto.NombreMaquina = actividad.Produccion.Maquina.Nombre ?? string.Empty;

        dto.NombreTipoMantenimiento = actividad.TipoMantenimiento.Nombre;
        dto.NombreEspecialidad = actividad.Especialidad.Nombre;
        dto.NombreTecnico = actividad.Tecnico.Nombre;

        return dto;
    }

    private async Task<ActividadMantenimientoRespuestaDto> MapearPorIdAsync( ActividadMantenimiento actividad, CancellationToken cancellationToken)
    {
        var produccion = await _unitOfWork.Producciones.ObtenerPorIdAsync(
            new object[] { actividad.IdProduccion },
            cancellationToken);

        if (produccion is null)
            throw new NotFoundException("La producción semanal no existe.");

        var maquina = await _unitOfWork.Maquinas.ObtenerPorIdAsync(
            new object[] { produccion.IdMaquina },
            cancellationToken);

        var tipo = await _unitOfWork.TiposMantenimiento.ObtenerPorIdAsync(
            new object[] { actividad.IdTipoMantenimiento },
            cancellationToken);

        var especialidad = await _unitOfWork.Especialidades.ObtenerPorIdAsync(
            new object[] { actividad.IdEspecialidad },
            cancellationToken);

        var tecnico = await _unitOfWork.Tecnicos.ObtenerPorIdAsync(
            new object[] { actividad.IdTecnico },
            cancellationToken);

        if (maquina is null || tipo is null ||
            especialidad is null || tecnico is null)
            throw new NotFoundException(
                "No se pudieron recuperar todos los datos relacionados con la actividad.");

        var dto = actividad.Adapt<ActividadMantenimientoRespuestaDto>();

        dto.IdPeriodo = produccion.IdPeriodo;
        dto.IdMaquina = produccion.IdMaquina;
        dto.CodigoMaquina = maquina.Codigo ?? string.Empty;
        dto.NombreMaquina = maquina.Nombre ?? string.Empty;
        dto.NombreTipoMantenimiento = tipo.Nombre;
        dto.NombreEspecialidad = especialidad.Nombre;
        dto.NombreTecnico = tecnico.Nombre;

        return dto;
    }



    public async Task CancelarAsync( int id, CancellationToken cancellationToken = default)
    {
       
        var actividad = await _unitOfWork.Actividades .ObtenerPorIdAsync(new object[] { id }, cancellationToken);

        if (actividad is null)
            throw new NotFoundException("La actividad de mantenimiento no existe.");

      
        if (actividad.Estado == EstadoActividad.Completada)
            throw new ConflictException(
                "No se puede cancelar una actividad que ya está completada.");

        if (actividad.Estado == EstadoActividad.Cancelada)
            throw new ConflictException(
                "La actividad ya se encuentra cancelada.");

        
        var produccion = await _unitOfWork.Producciones
            .ObtenerPorIdAsync(
                new object[] { actividad.IdProduccion },
                cancellationToken);

        if (produccion is null)
            throw new NotFoundException(
                "No se encontró la producción relacionada con la actividad.");

   
        var periodo = await _unitOfWork.Periodos .ObtenerPorIdAsync(new object[] { produccion.IdPeriodo },cancellationToken);

        if (periodo is null)
            throw new NotFoundException(
                "No se encontró el período semanal relacionado.");

        if (periodo.Estado == EstadoPeriodo.Cerrado)
            throw new ConflictException( "No se puede cancelar una actividad de un período cerrado.");

 
        actividad.Estado = EstadoActividad.Cancelada;
        actividad.ActualizarFechaModificacion();

        _unitOfWork.Actividades.Actualizar(actividad);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);
    }


    public async Task<bool> CambiarEstadoAsync( int id, CambiarEstadoActividadDto dto,CancellationToken cancellationToken = default)
    {
        var actividad = await _unitOfWork.Actividades.ObtenerPorIdAsync(
            new object[] { id },
            cancellationToken);

        if (actividad is null)
            throw new NotFoundException(
                "La actividad de mantenimiento no existe.");

        if (!Enum.IsDefined(dto.Estado) ||
            dto.Estado == EstadoActividad.Cancelada)
        {
            throw new ConflictException(
                "El estado seleccionado no es válido. Utiliza Pendiente, EnProceso o Completada.");
        }

        if (actividad.Estado == EstadoActividad.Cancelada)
            throw new ConflictException(
                "No se puede cambiar el estado de una actividad cancelada.");

        if (actividad.Estado == EstadoActividad.Completada)
            throw new ConflictException(
                "No se puede modificar el estado de una actividad completada.");

        var produccion = await _unitOfWork.Producciones.ObtenerPorIdAsync(
            new object[] { actividad.IdProduccion },
            cancellationToken);

        if (produccion is null)
            throw new NotFoundException(
                "No se encontró la producción relacionada con la actividad.");

        var periodo = await _unitOfWork.Periodos.ObtenerPorIdAsync(
            new object[] { produccion.IdPeriodo },
            cancellationToken);

        if (periodo is null)
            throw new NotFoundException(
                "No se encontró el período semanal relacionado.");

        if (periodo.Estado == EstadoPeriodo.Cerrado)
            throw new ConflictException(
                "No se puede cambiar el estado de una actividad de un período cerrado.");

        actividad.Estado = dto.Estado;
        actividad.ActualizarFechaModificacion();

        _unitOfWork.Actividades.Actualizar(actividad);

        await _unitOfWork.GuardarCambiosAsync(cancellationToken);

        return true;
    }


}
