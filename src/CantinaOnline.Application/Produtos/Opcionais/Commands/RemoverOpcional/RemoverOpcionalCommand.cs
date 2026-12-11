using MediatR;

namespace CantinaOnline.Application.Produtos.Opcionais.Commands.RemoverOpcional;

public record RemoverOpcionalCommand(Guid ProdutoId, Guid OpcionalId) : IRequest;