using MaintenanceSystem.Application.Interfaces.Repositories;

namespace MaintenanceSystem.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    IPlantaRepository Plantas { get; }

    IMaquinaRepository Maquinas { get; }

    ITecnicoRepository Tecnicos { get; }

    IPeriodoSemanalRepository Periodos { get; }

    IProduccionSemanalRepository Producciones { get; }

    IActividadMantenimientoRepository Actividades { get; }

    IHistorialHorasProgramadasRepository HistorialHoras { get; }

    ITipoMantenimientoRepository TiposMantenimiento { get; }

    IEspecialidadRepository Especialidades { get; }

    Task<int> GuardarCambiosAsync( CancellationToken cancellationToken = default);
}