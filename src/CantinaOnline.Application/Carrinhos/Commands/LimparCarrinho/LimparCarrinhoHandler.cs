using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Carrinhos.Commands.LimparCarrinho;

public class LimparCarrinhoHandler : IRequestHandler<LimparCarrinhoCommand>
{
    private readonly ICarrinhoRepository _carrinhos;
    private readonly ICurrentUser _currentUser;

    public LimparCarrinhoHandler(ICarrinhoRepository carrinhos, ICurrentUser currentUser)
    {
        _carrinhos = carrinhos;
        _currentUser = currentUser;
    }

    public async Task Handle(LimparCarrinhoCommand request, CancellationToken cancellationToken)
    {
        var clienteId = _currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        await _carrinhos.RemoverAsync(clienteId, cancellationToken);
    }
}