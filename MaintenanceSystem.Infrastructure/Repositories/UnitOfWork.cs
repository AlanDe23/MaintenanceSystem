using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Infrastructure.Persistence.Context;

namespace MaintenanceSystem.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IPlantaRepository Plantas { get; }

    public IMaquinaRepository Maquinas { get; }

    public ITecnicoRepository Tecnicos { get; }

    public IPeriodoSemanalRepository Periodos { get; }

    public IProduccionSemanalRepository Producciones { get; }

    public IActividadMantenimientoRepository Actividades { get; }

    public IHistorialHorasProgramadasRepository HistorialHoras { get; }

    public ITipoMantenimientoRepository TiposMantenimiento { get; }

    public IEspecialidadRepository Especialidades { get; }

    public UnitOfWork(
        ApplicationDbContext context,
        IPlantaRepository plantas,
        IMaquinaRepository maquinas,
        ITecnicoRepository tecnicos,
        IPeriodoSemanalRepository periodos,
        IProduccionSemanalRepository producciones,
        IActividadMantenimientoRepository actividades,
        IHistorialHorasProgramadasRepository historialHoras,
        ITipoMantenimientoRepository tiposMantenimiento,
        IEspecialidadRepository especialidades)
    {
        _context = context;

        Plantas = plantas;
        Maquinas = maquinas;
        Tecnicos = tecnicos;
        Periodos = periodos;
        Producciones = producciones;
        Actividades = actividades;
        HistorialHoras = historialHoras;
        TiposMantenimiento = tiposMantenimiento;
        Especialidades = especialidades;
    }

    public async Task<int> GuardarCambiosAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}