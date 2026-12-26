using MediatR;

namespace CantinaOnline.Application.Carrinhos.Commands.AlterarQuantidadeItem;

public record AlterarQuantidadeItemCommand(Guid ItemId, int Quantidade) : IRequest<CarrinhoDto>;