using MediatR;

namespace CantinaOnline.Application.Carrinhos.Commands.RemoverItem;

public record RemoverItemCommand(Guid ItemId) : IRequest<CarrinhoDto>;