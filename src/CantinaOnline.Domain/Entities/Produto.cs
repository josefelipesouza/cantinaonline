using CantinaOnline.Domain.Common;

namespace CantinaOnline.Domain.Entities;

public class Produto : Entity
{
    public Guid EstabelecimentoId { get; private set; }
    public Guid CategoriaId { get; private set; }
    public string Nome { get; private set; } = null!;
    public string Descricao { get; private set; } = null!;
    public decimal Preco { get; private set; }
    public bool Disponivel { get; private set; } = true;

    private Produto() { }

    internal Produto(Guid estabelecimentoId, Guid categoriaId, string nome, string descricao, decimal preco)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        if (preco <= 0) throw new ArgumentException("Preço deve ser maior que zero.", nameof(preco));

        EstabelecimentoId = estabelecimentoId;
        CategoriaId = categoriaId;
        Nome = nome.Trim();
        Descricao = descricao?.Trim() ?? string.Empty;
        Preco = preco;
    }

    public void AlterarPreco(decimal novoPreco)
    {
        if (novoPreco <= 0) throw new ArgumentException("Preço deve ser maior que zero.", nameof(novoPreco));
        Preco = novoPreco;
        MarcarAtualizado();
    }

    public void DefinirDisponibilidade(bool disponivel)
    {
        Disponivel = disponivel;
        MarcarAtualizado();
    }

    public void Atualizar(Guid categoriaId, string nome, string? descricao, decimal preco)
    {
        if (categoriaId == Guid.Empty) throw new ArgumentException("Categoria é obrigatória.", nameof(categoriaId));
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        if (preco <= 0) throw new ArgumentException("Preço deve ser maior que zero.", nameof(preco));

        CategoriaId = categoriaId;
        Nome = nome.Trim();
        Descricao = descricao?.Trim() ?? string.Empty;
        Preco = preco;
        MarcarAtualizado();
    }
}