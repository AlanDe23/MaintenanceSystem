
using MaintenanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class MaquinaConfiguration : IEntityTypeConfiguration<Maquina>
{
    public void Configure(EntityTypeBuilder<Maquina> builder)
    {
        builder.ToTable("Maquinas");

        builder.HasKey(x => x.IdMaquina);

        builder.Property(x => x.Codigo)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Descripcion)
            .HasMaxLength(300);

        builder.Property(x => x.Activa)
            .HasDefaultValue(true);

        builder.HasIndex(x => new { x.IdPlanta, x.Codigo })
            .IsUnique();

        builder.HasOne(x => x.Planta)
            .WithMany(x => x.Maquinas)
            .HasForeignKey(x => x.IdPlanta)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Producciones)
            .WithOne(x => x.Maquina)
            .HasForeignKey(x => x.IdMaquina)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
