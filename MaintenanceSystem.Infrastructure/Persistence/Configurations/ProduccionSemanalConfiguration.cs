
using MaintenanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MaintenanceSystem.Domain.Enums;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class ProduccionSemanalConfiguration
    : IEntityTypeConfiguration<ProduccionSemanal>
{
    public void Configure(EntityTypeBuilder<ProduccionSemanal> builder)
    {
        builder.ToTable("ProduccionSemanal");

        builder.HasKey(x => x.IdProduccion);

        builder.Property(x => x.HorasProgramadas)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.HasIndex(x => new { x.IdPeriodo, x.IdMaquina })
            .IsUnique();

        builder.HasOne(x => x.Periodo)
            .WithMany(x => x.Producciones)
            .HasForeignKey(x => x.IdPeriodo)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Maquina)
            .WithMany(x => x.Producciones)
            .HasForeignKey(x => x.IdMaquina)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Actividades)
            .WithOne(x => x.Produccion)
            .HasForeignKey(x => x.IdProduccion)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.HistorialHoras)
            .WithOne(x => x.Produccion)
            .HasForeignKey(x => x.IdProduccion)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
