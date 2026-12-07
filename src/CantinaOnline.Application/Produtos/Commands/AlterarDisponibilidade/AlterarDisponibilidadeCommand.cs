using MediatR;

namespace CantinaOnline.Application.Produtos.Commands.AlterarDisponibilidade;

public record AlterarDisponibilidadeCommand(Guid ProdutoId, bool Disponivel) : IRequest<ProdutoDto>;