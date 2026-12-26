using CantinaOnline.Domain.Carrinhos;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;

namespace CantinaOnline.Application.Carrinhos;

public class MontadorDeCarrinho
{
    private readonly IProdutoRepository _produtos;
    private readonly IEstabelecimentoRepository _estabelecimentos;

    public MontadorDeCarrinho(IProdutoRepository produtos, IEstabelecimentoRepository estabelecimentos)
    {
        _produtos = produtos;
        _estabelecimentos = estabelecimentos;
    }

    public async Task<CarrinhoDto> MontarAsync(Carrinho carrinho, CancellationToken cancellationToken)
    {
        if (carrinho.Vazio)
            return new CarrinhoDto(null, null, Array.Empty<CarrinhoItemDto>(), 0m, false);

        var idsDosProdutos = carrinho.Itens.Select(i => i.ProdutoId).Distinct().ToList();

        var produtos = (await _produtos.ListarPorIdsComOpcionaisAsync(idsDosProdutos, cancellationToken))
            .ToDictionary(p => p.Id);

        var estabelecimento = await _estabelecimentos.ObterPorIdAsync(
            carrinho.EstabelecimentoId!.Value, cancellationToken);

        var itens = carrinho.Itens.Select(item => MontarItem(item, produtos)).ToList();

        return new CarrinhoDto(
            carrinho.EstabelecimentoId,
            estabelecimento?.RazaoSocial,
            itens,
            itens.Where(i => i.Disponivel).Sum(i => i.Subtotal),
            itens.All(i => i.Disponivel));
    }

    private static CarrinhoItemDto MontarItem(CarrinhoItem item, IReadOnlyDictionary<Guid, Produto> produtos)
    {
        if (!produtos.TryGetValue(item.ProdutoId, out var produto))
        {
            return new CarrinhoItemDto(
                item.Id, item.ProdutoId, "Produto removido", 0m, item.Quantidade,
                Array.Empty<CarrinhoOpcionalDto>(), 0m, false);
        }

        var escolhidos = produto.Opcionais
            .Where(o => item.OpcionaisIds.Contains(o.Id))
            .OrderBy(o => o.Nome)
            .ToList();

        // Se algum opcional escolhido deixou de existir, o item não pode ser comprado como está
        var disponivel = produto.Disponivel && escolhidos.Count == item.OpcionaisIds.Count;

        var precoPorUnidade = produto.Preco + escolhidos.Sum(o => o.Valor);

        return new CarrinhoItemDto(
            item.Id,
            produto.Id,
            produto.Nome,
            produto.Preco,
            item.Quantidade,
            escolhidos.Select(o => new CarrinhoOpcionalDto(o.Id, o.Nome, o.Valor)).ToList(),
            precoPorUnidade * item.Quantidade,
            disponivel);
    }
}