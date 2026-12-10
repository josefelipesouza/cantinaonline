using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Estabelecimentos.Queries.ListarMeusEstabelecimentos;

public class ListarMeusEstabelecimentosHandler
    : IRequestHandler<ListarMeusEstabelecimentosQuery, IReadOnlyList<EstabelecimentoDto>>
{
    private readonly IEstabelecimentoRepository _repository;
    private readonly ICurrentUser _currentUser;

    public ListarMeusEstabelecimentosHandler(IEstabelecimentoRepository repository, ICurrentUser currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<EstabelecimentoDto>> Handle(
        ListarMeusEstabelecimentosQuery request, CancellationToken cancellationToken)
    {
        var idAdmin = _currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        var itens = await _repository.ListarPorDonoAsync(idAdmin, cancellationToken);

        return itens.Select(e => e.ToDto()).ToList();
    }
}