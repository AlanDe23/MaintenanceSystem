
using MaintenanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class TecnicoConfiguration : IEntityTypeConfiguration<Tecnico>
{
    public void Configure(EntityTypeBuilder<Tecnico> builder)
    {
        builder.ToTable("Tecnicos");

        builder.HasKey(x => x.IdTecnico);

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Telefono)
            .HasMaxLength(30);

        builder.Property(x => x.Activo)
            .HasDefaultValue(true);

        builder.HasMany(x => x.Actividades)
            .WithOne(x => x.Tecnico)
            .HasForeignKey(x => x.IdTecnico)
            .OnDelete(DeleteBehavior.Restrict);

    }
}
