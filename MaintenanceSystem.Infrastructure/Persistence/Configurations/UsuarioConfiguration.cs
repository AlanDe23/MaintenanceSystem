
using MaintenanceSystem.Domain.Entities;
using MaintenanceSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(x => x.IdUsuario);

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.NombreUsuario)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.NombreUsuario)
            .IsUnique();

        builder.Property(x => x.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Activo)
            .HasDefaultValue(true);

        builder.Property(x => x.IntentosFallidos)
            .HasDefaultValue(0);

        builder.Property(x => x.BloqueadoHasta)
            .HasColumnType("datetime2");

        builder.Property(x => x.FechaCreacion)
            .HasColumnType("datetime2");

        builder.Property(x => x.FechaModificacion)
            .HasColumnType("datetime2");

        builder.Property(x => x.Rol)
       .HasConversion<int>()
       .HasDefaultValue(RolUsuario.Administrador)
       .HasSentinel((RolUsuario)0)
       .IsRequired();
    }
}
