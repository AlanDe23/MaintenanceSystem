
using Microsoft.EntityFrameworkCore;
using MaintenanceSystem.Domain.Entities;

namespace MaintenanceSystem.Infrastructure.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Planta> Plantas => Set<Planta>();

    public DbSet<Maquina> Maquinas => Set<Maquina>();

    public DbSet<Tecnico> Tecnicos => Set<Tecnico>();

    public DbSet<PeriodoSemanal> PeriodosSemanales  => Set<PeriodoSemanal>();

    public DbSet<ProduccionSemanal> ProduccionesSemanales => Set<ProduccionSemanal>();

    public DbSet<HistorialHorasProgramadas> HistorialHorasProgramadas => Set<HistorialHorasProgramadas>();

    public DbSet<TipoMantenimiento> TiposMantenimiento => Set<TipoMantenimiento>();

    public DbSet<Especialidad> Especialidades => Set<Especialidad>();

    public DbSet<ActividadMantenimiento> ActividadesMantenimiento => Set<ActividadMantenimiento>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);
    }
}
