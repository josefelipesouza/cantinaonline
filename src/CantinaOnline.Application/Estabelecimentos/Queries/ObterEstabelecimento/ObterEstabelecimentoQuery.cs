using MediatR;

namespace CantinaOnline.Application.Estabelecimentos.Queries.ObterEstabelecimento;

public record ObterEstabelecimentoQuery(Guid Id) : IRequest<EstabelecimentoDto>;