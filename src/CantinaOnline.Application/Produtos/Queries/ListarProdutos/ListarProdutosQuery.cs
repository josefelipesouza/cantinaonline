using CantinaOnline.Application.Common;
using MediatR;

namespace CantinaOnline.Application.Produtos.Queries.ListarProdutos;

public record ListarProdutosQuery(Guid EstabelecimentoId, Guid? CategoriaId, int Pagina, int TamanhoPagina)
    : IRequest<PagedResult<ProdutoDto>>;