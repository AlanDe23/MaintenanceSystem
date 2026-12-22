using MaintenanceSystem.Application.Interfaces;
using MaintenanceSystem.Application.Interfaces.Repositories;
using MaintenanceSystem.Infrastructure.Persistence.Context;
using MaintenanceSystem.Infrastructure.Repositories;
using MaintenanceSystem.Infrastructure.UnitOfWork;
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
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null));
        });

       
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));


        services.AddScoped<IUnitOfWork,  MaintenanceSystem.Infrastructure.UnitOfWork.UnitOfWork>();

        return services;
    }
}