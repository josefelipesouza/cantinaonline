using MediatR;

namespace CantinaOnline.Application.Produtos.Opcionais.Queries.ListarOpcionais;

public record ListarOpcionaisQuery(Guid ProdutoId) : IRequest<IReadOnlyList<OpcionalProdutoDto>>;