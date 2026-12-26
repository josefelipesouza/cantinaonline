using MediatR;

namespace CantinaOnline.Application.Carrinhos.Queries.ObterCarrinho;

public record ObterCarrinhoQuery : IRequest<CarrinhoDto>;