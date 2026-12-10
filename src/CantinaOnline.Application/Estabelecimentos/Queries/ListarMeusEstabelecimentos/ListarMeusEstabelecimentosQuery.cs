using MediatR;

namespace CantinaOnline.Application.Estabelecimentos.Queries.ListarMeusEstabelecimentos;

public record ListarMeusEstabelecimentosQuery : IRequest<IReadOnlyList<EstabelecimentoDto>>;