using CantinaOnline.Domain.Common;

namespace CantinaOnline.Domain.Carrinhos;

public class Carrinho
{
    public const int MaxQuantidadePorItem = 20;
    public const int MaxItens = 30;

    private readonly List<CarrinhoItem> _itens = new();

    public Guid ClienteId { get; }
    public Guid? EstabelecimentoId { get; private set; }
    public IReadOnlyList<CarrinhoItem> Itens => _itens;
    public bool Vazio => _itens.Count == 0;

    public Carrinho(Guid clienteId)
    {
        if (clienteId == Guid.Empty) throw new ArgumentException("Cliente é obrigatório.", nameof(clienteId));

        ClienteId = clienteId;
    }

    /// <summary>Reconstrói um carrinho já salvo (usado pelo repositório).</summary>
    public static Carrinho Restaurar(Guid clienteId, Guid? estabelecimentoId, IEnumerable<CarrinhoItem> itens)
    {
        var carrinho = new Carrinho(clienteId);
        carrinho._itens.AddRange(itens);
        carrinho.EstabelecimentoId = carrinho.Vazio ? null : estabelecimentoId;
        return carrinho;
    }

    public CarrinhoItem AdicionarItem(
        Guid estabelecimentoId, Guid produtoId, IEnumerable<Guid> opcionaisIds, int quantidade)
    {
        ArgumentNullException.ThrowIfNull(opcionaisIds);
        if (estabelecimentoId == Guid.Empty)
            throw new ArgumentException("Estabelecimento é obrigatório.", nameof(estabelecimentoId));

        CarrinhoItem.ValidarQuantidade(quantidade);

        if (!Vazio && EstabelecimentoId != estabelecimentoId)
            throw new RegraDeNegocioException(
                "O carrinho já tem itens de outro estabelecimento. Esvazie o carrinho para começar um novo pedido.");

        var opcionais = opcionaisIds.ToList();

        var existente = _itens.FirstOrDefault(i => i.MesmaConfiguracao(produtoId, opcionais));
        if (existente is not null)
        {
            var novaQuantidade = existente.Quantidade + quantidade;
            if (novaQuantidade > MaxQuantidadePorItem)
                throw new RegraDeNegocioException(
                    $"Cada item pode ter no máximo {MaxQuantidadePorItem} unidades no carrinho.");

            existente.DefinirQuantidade(novaQuantidade);
            return existente;
        }

        if (_itens.Count >= MaxItens)
            throw new RegraDeNegocioException($"O carrinho pode ter no máximo {MaxItens} itens diferentes.");

        var item = CarrinhoItem.Criar(produtoId, opcionais, quantidade);
        _itens.Add(item);
        EstabelecimentoId = estabelecimentoId;

        return item;
    }

    public CarrinhoItem? ObterItem(Guid itemId) => _itens.FirstOrDefault(i => i.Id == itemId);

    public void AlterarQuantidade(Guid itemId, int quantidade)
    {
        var item = ObterItem(itemId)
            ?? throw new ArgumentException("Item não encontrado no carrinho.", nameof(itemId));

        item.DefinirQuantidade(quantidade);
    }

    public void RemoverItem(Guid itemId)
    {
        var item = ObterItem(itemId)
            ?? throw new ArgumentException("Item não encontrado no carrinho.", nameof(itemId));

        _itens.Remove(item);

        if (Vazio)
            EstabelecimentoId = null;
    }

    public void Limpar()
    {
        _itens.Clear();
        EstabelecimentoId = null;
    }
}