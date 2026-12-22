
using MaintenanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class PlantaConfiguration : IEntityTypeConfiguration<Planta>
{
    public void Configure(EntityTypeBuilder<Planta> builder)
    {
        builder.ToTable("Plantas");

        builder.HasKey(x => x.IdPlanta);

        builder.Property(x => x.Codigo)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(x => x.Codigo)
            .IsUnique();

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Descripcion)
            .HasMaxLength(300);

        builder.Property(x => x.Activa)
            .HasDefaultValue(true);

        builder.HasMany(x => x.Maquinas)
            .WithOne(x => x.Planta)
            .HasForeignKey(x => x.IdPlanta)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
