
using MaintenanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class EspecialidadConfiguration
    : IEntityTypeConfiguration<Especialidad>
{
    public void Configure(EntityTypeBuilder<Especialidad> builder)
    {
        builder.ToTable("Especialidades");

        builder.HasKey(x => x.IdEspecialidad);

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.Nombre)
            .IsUnique();

        builder.Property(x => x.Activa)
            .HasDefaultValue(true);

        builder.HasMany(x => x.Actividades)
            .WithOne(x => x.Especialidad)
            .HasForeignKey(x => x.IdEspecialidad)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
