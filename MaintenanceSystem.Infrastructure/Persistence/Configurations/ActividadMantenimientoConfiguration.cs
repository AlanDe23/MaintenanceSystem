
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class ActividadMantenimientoConfiguration
    : IEntityTypeConfiguration<ActividadMantenimiento>
{
    public void Configure(
        EntityTypeBuilder<ActividadMantenimiento> builder)
    {
        builder.ToTable("ActividadesMantenimiento");

        builder.HasKey(x => x.IdActividad);

        builder.Property(x => x.FechaActividad)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.Descripcion)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.Causa)
            .HasMaxLength(1000);

        builder.Property(x => x.TiempoReparacionMinutos)
            .HasPrecision(10, 2)
            .HasDefaultValue(0);

        builder.Property(x => x.TiempoParadaMinutos)
            .HasPrecision(10, 2)
            .HasDefaultValue(0);

        builder.Property(x => x.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(EstadoActividad.Pendiente)
            .HasSentinel(EstadoActividad.Pendiente);

        builder.HasOne(x => x.Produccion)
            .WithMany(x => x.Actividades)
            .HasForeignKey(x => x.IdProduccion)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TipoMantenimiento)
            .WithMany(x => x.Actividades)
            .HasForeignKey(x => x.IdTipoMantenimiento)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Especialidad)
            .WithMany(x => x.Actividades)
            .HasForeignKey(x => x.IdEspecialidad)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Tecnico)
            .WithMany(x => x.Actividades)
            .HasForeignKey(x => x.IdTecnico)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.FechaActividad);

        builder.HasIndex(x => x.Estado);
    }
}
