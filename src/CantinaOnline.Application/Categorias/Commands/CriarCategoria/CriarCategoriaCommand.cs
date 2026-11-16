using MediatR;

namespace CantinaOnline.Application.Categorias.Commands.CriarCategoria;

public record CriarCategoriaCommand(string Nome, string? Descricao) : IRequest<CategoriaDto>;
