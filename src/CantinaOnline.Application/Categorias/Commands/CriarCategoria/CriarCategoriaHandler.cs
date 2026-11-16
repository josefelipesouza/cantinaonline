using CantinaOnline.Application.Exceptions;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Categorias.Commands.CriarCategoria;

public class CriarCategoriaHandler : IRequestHandler<CriarCategoriaCommand, CategoriaDto>
{
    private readonly ICategoriaRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CriarCategoriaHandler(ICategoriaRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoriaDto> Handle(CriarCategoriaCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.NomeExisteAsync(request.Nome, cancellationToken))
            throw new ConflictException($"Já existe uma categoria chamada '{request.Nome.Trim()}'.");

        var categoria = new Categoria(request.Nome, request.Descricao);

        await _repository.AdicionarAsync(categoria, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CategoriaDto(categoria.Id, categoria.Nome, categoria.Descricao);
    }
}
