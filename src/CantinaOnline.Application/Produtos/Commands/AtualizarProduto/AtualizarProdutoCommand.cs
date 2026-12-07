using MediatR;

namespace CantinaOnline.Application.Produtos.Commands.AtualizarProduto;

public record AtualizarProdutoCommand(
    Guid ProdutoId,
    Guid CategoriaId,
    string Nome,
    string? Descricao,
    decimal Preco) : IRequest<ProdutoDto>;