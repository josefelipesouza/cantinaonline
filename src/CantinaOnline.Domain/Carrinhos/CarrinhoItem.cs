namespace CantinaOnline.Domain.Carrinhos;

public class CarrinhoItem
{
    public Guid Id { get; }
    public Guid ProdutoId { get; }

    /// <summary>Ids dos opcionais escolhidos, sem repetição e em ordem fixa.</summary>
    public IReadOnlyList<Guid> OpcionaisIds { get; }

    public int Quantidade { get; private set; }

    private CarrinhoItem(Guid id, Guid produtoId, IReadOnlyList<Guid> opcionaisIds, int quantidade)
    {
        Id = id;
        ProdutoId = produtoId;
        OpcionaisIds = opcionaisIds;
        Quantidade = quantidade;
    }

    internal static CarrinhoItem Criar(Guid produtoId, IEnumerable<Guid> opcionaisIds, int quantidade)
    {
        if (produtoId == Guid.Empty) throw new ArgumentException("Produto é obrigatório.", nameof(produtoId));
        ValidarQuantidade(quantidade);

        return new CarrinhoItem(Guid.NewGuid(), produtoId, Normalizar(opcionaisIds), quantidade);
    }

    /// <summary>Reconstrói um item já salvo (usado pelo repositório). Mantém o Id original.</summary>
    public static CarrinhoItem Restaurar(Guid id, Guid produtoId, IEnumerable<Guid> opcionaisIds, int quantidade)
        => new(id, produtoId, Normalizar(opcionaisIds), quantidade);

    public bool MesmaConfiguracao(Guid produtoId, IEnumerable<Guid> opcionaisIds)
        => ProdutoId == produtoId && OpcionaisIds.SequenceEqual(Normalizar(opcionaisIds));

    internal void DefinirQuantidade(int quantidade)
    {
        ValidarQuantidade(quantidade);
        Quantidade = quantidade;
    }

    internal static void ValidarQuantidade(int quantidade)
    {
        if (quantidade < 1 || quantidade > Carrinho.MaxQuantidadePorItem)
            throw new ArgumentException(
                $"A quantidade deve estar entre 1 e {Carrinho.MaxQuantidadePorItem}.", nameof(quantidade));
    }

    private static IReadOnlyList<Guid> Normalizar(IEnumerable<Guid> ids)
        => ids.Distinct().OrderBy(x => x).ToList();
}