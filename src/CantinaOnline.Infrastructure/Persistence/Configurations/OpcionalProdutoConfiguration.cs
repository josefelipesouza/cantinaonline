using CantinaOnline.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CantinaOnline.Infrastructure.Persistence.Configurations;

public class OpcionalProdutoConfiguration : IEntityTypeConfiguration<OpcionalProduto>
{
    public void Configure(EntityTypeBuilder<OpcionalProduto> builder)
    {
        builder.ToTable("OpcionaisProduto");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();

        builder.Property(o => o.Nome).IsRequired().HasMaxLength(100);
        builder.Property(o => o.Valor).HasPrecision(10, 2);

        builder.HasIndex(o => new { o.ProdutoId, o.Nome }).IsUnique();
    }
}