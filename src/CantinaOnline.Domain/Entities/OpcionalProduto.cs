using CantinaOnline.Domain.Common;

namespace CantinaOnline.Domain.Entities;

public class OpcionalProduto : Entity
{
    public Guid ProdutoId { get; private set; }
    public string Nome { get; private set; } = null!;
    public bool Gratis { get; private set; }
    public decimal Valor { get; private set; }

    private OpcionalProduto() { } // EF Core

    internal OpcionalProduto(Guid produtoId, string nome, bool gratis, decimal valor)
    {
        Validar(nome, gratis, valor);

        ProdutoId = produtoId;
        Nome = nome.Trim();
        Gratis = gratis;
        Valor = valor;
    }

    public void Atualizar(string nome, bool gratis, decimal valor)
    {
        Validar(nome, gratis, valor);

        Nome = nome.Trim();
        Gratis = gratis;
        Valor = valor;
        MarcarAtualizado();
    }

    private static void Validar(string nome, bool gratis, decimal valor)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));

        if (gratis && valor != 0)
            throw new ArgumentException("Opcional grátis não pode ter valor.", nameof(valor));

        if (!gratis && valor <= 0)
            throw new ArgumentException("Opcional pago deve ter valor maior que zero.", nameof(valor));
    }
}