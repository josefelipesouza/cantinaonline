using CantinaOnline.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CantinaOnline.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();

        builder.Property(u => u.Nome).IsRequired().HasMaxLength(150);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(200);
        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.Tipo).HasConversion<string>().HasMaxLength(20);

        builder.OwnsOne(u => u.Endereco, e =>
        {
            e.Property(x => x.Estado).HasColumnName("Estado").HasMaxLength(2);
            e.Property(x => x.Cidade).HasColumnName("Cidade").HasMaxLength(100);
            e.Property(x => x.Latitude).HasColumnName("Latitude");
            e.Property(x => x.Longitude).HasColumnName("Longitude");
        });
    }
}
