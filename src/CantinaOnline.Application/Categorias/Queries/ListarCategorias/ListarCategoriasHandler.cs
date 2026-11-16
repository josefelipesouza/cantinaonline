using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Categorias.Queries.ListarCategorias;

public class ListarCategoriasHandler : IRequestHandler<ListarCategoriasQuery, IReadOnlyList<CategoriaDto>>
{
    private readonly ICategoriaRepository _repository;

    public ListarCategoriasHandler(ICategoriaRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<CategoriaDto>> Handle(
        ListarCategoriasQuery request, CancellationToken cancellationToken)
    {
        var categorias = await _repository.ListarAsync(cancellationToken);
        return categorias.Select(c => new CategoriaDto(c.Id, c.Nome, c.Descricao)).ToList();
    }
}
