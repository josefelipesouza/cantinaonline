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
    private readonly List<OpcionalProduto> _opcionais = new();
    public IReadOnlyCollection<OpcionalProduto> Opcionais => _opcionais;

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

    public OpcionalProduto AdicionarOpcional(string nome, bool gratis, decimal valor)
    {
        var opcional = new OpcionalProduto(Id, nome, gratis, valor);
        _opcionais.Add(opcional);
        return opcional;
    }

    public bool TemOpcionalComNome(string nome, Guid? ignorarId = null)
    {
        var normalizado = nome.Trim();

        return _opcionais.Any(o =>
            o.Id != ignorarId &&
            string.Equals(o.Nome, normalizado, StringComparison.OrdinalIgnoreCase));
    }

    public void RemoverOpcional(OpcionalProduto opcional) => _opcionais.Remove(opcional);
}