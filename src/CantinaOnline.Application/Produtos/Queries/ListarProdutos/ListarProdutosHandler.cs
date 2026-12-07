using CantinaOnline.Application.Common;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Produtos.Queries.ListarProdutos;

public class ListarProdutosHandler : IRequestHandler<ListarProdutosQuery, PagedResult<ProdutoDto>>
{
    private readonly IEstabelecimentoRepository _estabelecimentos;
    private readonly IProdutoRepository _produtos;

    public ListarProdutosHandler(IEstabelecimentoRepository estabelecimentos, IProdutoRepository produtos)
    {
        _estabelecimentos = estabelecimentos;
        _produtos = produtos;
    }

    public async Task<PagedResult<ProdutoDto>> Handle(
        ListarProdutosQuery request, CancellationToken cancellationToken)
    {
        _ = await _estabelecimentos.ObterPorIdAsync(request.EstabelecimentoId, cancellationToken)
            ?? throw new NotFoundException("Estabelecimento não encontrado.");

        var (itens, total) = await _produtos.ListarPorEstabelecimentoAsync(
            request.EstabelecimentoId, request.CategoriaId,
            request.Pagina, request.TamanhoPagina, cancellationToken);

        return new PagedResult<ProdutoDto>(
            itens.Select(p => p.ToDto()).ToList(),
            request.Pagina,
            request.TamanhoPagina,
            total);
    }
}