using MediatR;

namespace CantinaOnline.Application.Produtos.Commands.AdicionarProduto;

public record AdicionarProdutoCommand(
    Guid EstabelecimentoId,
    Guid CategoriaId,
    string Nome,
    string? Descricao,
    decimal Preco) : IRequest<ProdutoDto>;