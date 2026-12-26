using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Carrinhos.Commands.AlterarQuantidadeItem;

public class AlterarQuantidadeItemHandler : IRequestHandler<AlterarQuantidadeItemCommand, CarrinhoDto>
{
    private readonly ICarrinhoRepository _carrinhos;
    private readonly MontadorDeCarrinho _montador;
    private readonly ICurrentUser _currentUser;

    public AlterarQuantidadeItemHandler(
        ICarrinhoRepository carrinhos, MontadorDeCarrinho montador, ICurrentUser currentUser)
    {
        _carrinhos = carrinhos;
        _montador = montador;
        _currentUser = currentUser;
    }

    public async Task<CarrinhoDto> Handle(AlterarQuantidadeItemCommand request, CancellationToken cancellationToken)
    {
        var clienteId = _currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        var carrinho = await _carrinhos.ObterAsync(clienteId, cancellationToken);

        var item = carrinho.ObterItem(request.ItemId)
            ?? throw new NotFoundException("Item não encontrado no carrinho.");

        carrinho.AlterarQuantidade(item.Id, request.Quantidade);
        await _carrinhos.SalvarAsync(carrinho, cancellationToken);

        return await _montador.MontarAsync(carrinho, cancellationToken);
    }
}