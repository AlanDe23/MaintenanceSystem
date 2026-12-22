
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class PeriodoSemanalConfiguration
    : IEntityTypeConfiguration<PeriodoSemanal>
{
    public void Configure(EntityTypeBuilder<PeriodoSemanal> builder)
    {
        builder.ToTable("PeriodosSemanales");

        builder.HasKey(x => x.IdPeriodo);

        builder.Property(x => x.FechaInicio)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.FechaFin)
            .HasColumnType("date")
            .IsRequired();

        builder.HasIndex(x => x.FechaInicio)
            .IsUnique();

        builder.Property(x => x.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(EstadoPeriodo.Abierto)
            .HasSentinel(EstadoPeriodo.Abierto);

        builder.HasMany(x => x.Producciones)
            .WithOne(x => x.Periodo)
            .HasForeignKey(x => x.IdPeriodo)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
