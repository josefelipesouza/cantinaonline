using MediatR;

namespace CantinaOnline.Application.Produtos.Opcionais.Commands.AtualizarOpcional;

public record AtualizarOpcionalCommand(Guid ProdutoId, Guid OpcionalId, string Nome, bool Gratis, decimal Valor)
    : IRequest<OpcionalProdutoDto>;