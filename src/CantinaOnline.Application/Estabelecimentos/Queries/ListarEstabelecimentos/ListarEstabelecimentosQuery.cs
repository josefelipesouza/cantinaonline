using CantinaOnline.Application.Common;
using MediatR;

namespace CantinaOnline.Application.Estabelecimentos.Queries.ListarEstabelecimentos;

public record ListarEstabelecimentosQuery(int Pagina, int TamanhoPagina)
    : IRequest<PagedResult<EstabelecimentoDto>>;