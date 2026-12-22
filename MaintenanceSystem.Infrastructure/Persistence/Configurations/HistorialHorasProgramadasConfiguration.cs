
using MaintenanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class HistorialHorasProgramadasConfiguration
    : IEntityTypeConfiguration<HistorialHorasProgramadas>
{
    public void Configure(
        EntityTypeBuilder<HistorialHorasProgramadas> builder)
    {
        builder.ToTable("HistorialHorasProgramadas");

        builder.HasKey(x => x.IdHistorial);

        builder.Property(x => x.HorasAnteriores)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(x => x.HorasNuevas)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(x => x.Motivo)
            .HasMaxLength(300);

        builder.Property(x => x.FechaCreacion)
            .HasColumnName("FechaCambio")
            .HasColumnType("datetime2");

        builder.Ignore(x => x.FechaModificacion);

        builder.HasOne(x => x.Produccion)
            .WithMany(x => x.HistorialHoras)
            .HasForeignKey(x => x.IdProduccion)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Usuario)
            .WithMany(x => x.HistorialHoras)
            .HasForeignKey(x => x.IdUsuario)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
