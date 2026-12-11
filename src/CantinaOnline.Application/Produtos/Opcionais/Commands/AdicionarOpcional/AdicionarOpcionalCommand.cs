using MediatR;

namespace CantinaOnline.Application.Produtos.Opcionais.Commands.AdicionarOpcional;

public record AdicionarOpcionalCommand(Guid ProdutoId, string Nome, bool Gratis, decimal Valor)
    : IRequest<OpcionalProdutoDto>;