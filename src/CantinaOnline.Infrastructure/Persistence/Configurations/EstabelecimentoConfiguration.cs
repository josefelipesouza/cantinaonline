using CantinaOnline.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CantinaOnline.Infrastructure.Persistence.Configurations;

public class EstabelecimentoConfiguration : IEntityTypeConfiguration<Estabelecimento>
{
    public void Configure(EntityTypeBuilder<Estabelecimento> builder)
    {
        builder.ToTable("Estabelecimentos");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.RazaoSocial).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Cnpj).IsRequired().HasMaxLength(14);
        builder.HasIndex(e => e.Cnpj).IsUnique();

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(e => e.IdAdmin)
            .OnDelete(DeleteBehavior.Restrict);

        builder.OwnsOne(e => e.Endereco, a =>
        {
            a.Property(x => x.Estado).HasColumnName("Estado").HasMaxLength(2).IsRequired();
            a.Property(x => x.Cidade).HasColumnName("Cidade").HasMaxLength(100).IsRequired();
            a.Property(x => x.Latitude).HasColumnName("Latitude");
            a.Property(x => x.Longitude).HasColumnName("Longitude");
        });
        builder.Navigation(e => e.Endereco).IsRequired();

        builder.HasMany(e => e.Produtos)
            .WithOne()
            .HasForeignKey(p => p.EstabelecimentoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(e => e.Produtos).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
