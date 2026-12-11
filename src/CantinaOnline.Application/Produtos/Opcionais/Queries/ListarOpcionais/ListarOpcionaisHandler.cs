using CantinaOnline.Application.Exceptions;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Produtos.Opcionais.Queries.ListarOpcionais;

public class ListarOpcionaisHandler : IRequestHandler<ListarOpcionaisQuery, IReadOnlyList<OpcionalProdutoDto>>
{
    private readonly IProdutoRepository _produtos;

    public ListarOpcionaisHandler(IProdutoRepository produtos) => _produtos = produtos;

    public async Task<IReadOnlyList<OpcionalProdutoDto>> Handle(
        ListarOpcionaisQuery request, CancellationToken cancellationToken)
    {
        var produto = await _produtos.ObterComOpcionaisAsync(request.ProdutoId, cancellationToken)
            ?? throw new NotFoundException("Produto não encontrado.");

        return produto.Opcionais
            .OrderBy(o => o.Nome)
            .Select(o => o.ToDto())
            .ToList();
    }
}