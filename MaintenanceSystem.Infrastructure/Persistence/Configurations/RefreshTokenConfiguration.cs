
using MaintenanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MaintenanceSystem.Infrastructure.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(x => x.IdRefreshToken);

        builder.Property(x => x.IdRefreshToken)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.IdUsuario)
            .IsRequired();

        builder.Property(x => x.TokenHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(x => x.TokenHash)
            .IsUnique()
            .HasDatabaseName("UQ_RefreshTokens_TokenHash");

        builder.Property(x => x.FechaExpiracion)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.FechaCreacion)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("SYSDATETIME()");

        builder.Property(x => x.Revocado)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne(x => x.Usuario)
            .WithMany(x => x.RefreshTokens)
            .HasForeignKey(x => x.IdUsuario)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("FK_RefreshTokens_Usuarios");
    }
}
