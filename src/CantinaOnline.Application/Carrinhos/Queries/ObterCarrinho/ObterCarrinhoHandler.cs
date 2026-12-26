using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Carrinhos.Queries.ObterCarrinho;

public class ObterCarrinhoHandler : IRequestHandler<ObterCarrinhoQuery, CarrinhoDto>
{
    private readonly ICarrinhoRepository _carrinhos;
    private readonly MontadorDeCarrinho _montador;
    private readonly ICurrentUser _currentUser;

    public ObterCarrinhoHandler(ICarrinhoRepository carrinhos, MontadorDeCarrinho montador, ICurrentUser currentUser)
    {
        _carrinhos = carrinhos;
        _montador = montador;
        _currentUser = currentUser;
    }

    public async Task<CarrinhoDto> Handle(ObterCarrinhoQuery request, CancellationToken cancellationToken)
    {
        var clienteId = _currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        var carrinho = await _carrinhos.ObterAsync(clienteId, cancellationToken);

        return await _montador.MontarAsync(carrinho, cancellationToken);
    }
}