using MediatR;

namespace CantinaOnline.Application.Categorias.Queries.ListarCategorias;

public record ListarCategoriasQuery : IRequest<IReadOnlyList<CategoriaDto>>;
