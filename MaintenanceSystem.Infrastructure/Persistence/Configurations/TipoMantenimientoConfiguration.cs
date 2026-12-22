
using MaintenanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class TipoMantenimientoConfiguration
    : IEntityTypeConfiguration<TipoMantenimiento>
{
    public void Configure(EntityTypeBuilder<TipoMantenimiento> builder)
    {
        builder.ToTable("TiposMantenimiento");

        builder.HasKey(x => x.IdTipoMantenimiento);

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.Nombre)
            .IsUnique();

        builder.Property(x => x.Descripcion)
            .HasMaxLength(250);

        builder.Property(x => x.Activo)
            .HasDefaultValue(true);

        builder.HasMany(x => x.Actividades)
            .WithOne(x => x.TipoMantenimiento)
            .HasForeignKey(x => x.IdTipoMantenimiento)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
