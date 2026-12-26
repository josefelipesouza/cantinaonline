using MediatR;

namespace CantinaOnline.Application.Carrinhos.Commands.AdicionarItem;

public record AdicionarItemCommand(Guid ProdutoId, int Quantidade, IReadOnlyList<Guid>? OpcionaisIds)
    : IRequest<CarrinhoDto>;