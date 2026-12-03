using CantinaOnline.Application.Common;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Estabelecimentos.Queries.ListarEstabelecimentos;

public class ListarEstabelecimentosHandler
    : IRequestHandler<ListarEstabelecimentosQuery, PagedResult<EstabelecimentoDto>>
{
    private readonly IEstabelecimentoRepository _repository;

    public ListarEstabelecimentosHandler(IEstabelecimentoRepository repository) => _repository = repository;

    public async Task<PagedResult<EstabelecimentoDto>> Handle(
        ListarEstabelecimentosQuery request, CancellationToken cancellationToken)
    {
        var (itens, total) = await _repository.ListarAsync(
            request.Pagina, request.TamanhoPagina, cancellationToken);

        return new PagedResult<EstabelecimentoDto>(
            itens.Select(e => e.ToDto()).ToList(),
            request.Pagina,
            request.TamanhoPagina,
            total);
    }
}