
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Application.Interfaces.Services;
using MaintenanceSystem.Application.Services;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using MaintenanceSystem.Infrastructure.Repositories;
using MaintenanceSystem.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection; 

namespace MaintenanceSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configuración de la base de datos
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection1"),
                sqlOptions => sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null));
        });

        // Repositorio genérico
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Repositorios especializados
        services.AddScoped<IPlantaRepository, PlantaRepository>();
        services.AddScoped<IMaquinaRepository, MaquinaRepository>();
        services.AddScoped<ITecnicoRepository, TecnicoRepository>();
        services.AddScoped<IPeriodoSemanalRepository, PeriodoSemanalRepository>();
        services.AddScoped<IProduccionSemanalRepository, ProduccionSemanalRepository>();
        services.AddScoped<IActividadMantenimientoRepository, ActividadMantenimientoRepository>();
        services.AddScoped<IHistorialHorasProgramadasRepository, HistorialHorasProgramadasRepository>();
        services.AddScoped<ITipoMantenimientoRepository, TipoMantenimientoRepository>();
        services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();

        // servicios 
        services.AddScoped<IPlantaService, PlantaService>();
        services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<AdminInicializador>();
        services.AddScoped<IMaquinaService, MaquinaService>();
        services.AddScoped<ITecnicoService, TecnicoService>();
        services.AddScoped<ITipoMantenimientoService, TipoMantenimientoService>();
        services.AddScoped<IEspecialidadService, EspecialidadService>();
        services.AddScoped<IPeriodoSemanalService, PeriodoSemanalService>();
        services.AddScoped<IProduccionSemanalService, ProduccionSemanalService>();
        services.AddScoped<IActividadMantenimientoService, ActividadMantenimientoService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReporteMantenimientoService, ReporteMantenimientoService>();
        services.AddScoped<IReporteExcelService, ReporteExcelService>();

        // Unidad de trabajo
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
