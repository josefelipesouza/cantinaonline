using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Carrinhos.Commands.AdicionarItem;

public class AdicionarItemHandler : IRequestHandler<AdicionarItemCommand, CarrinhoDto>
{
    private readonly IProdutoRepository _produtos;
    private readonly ICarrinhoRepository _carrinhos;
    private readonly MontadorDeCarrinho _montador;
    private readonly ICurrentUser _currentUser;

    public AdicionarItemHandler(
        IProdutoRepository produtos,
        ICarrinhoRepository carrinhos,
        MontadorDeCarrinho montador,
        ICurrentUser currentUser)
    {
        _produtos = produtos;
        _carrinhos = carrinhos;
        _montador = montador;
        _currentUser = currentUser;
    }

    public async Task<CarrinhoDto> Handle(AdicionarItemCommand request, CancellationToken cancellationToken)
    {
        var clienteId = _currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        var produto = await _produtos.ObterComOpcionaisAsync(request.ProdutoId, cancellationToken)
            ?? throw new NotFoundException("Produto não encontrado.");

        if (!produto.Disponivel)
            throw new ConflictException("Este produto está indisponível no momento.");

        var opcionaisIds = (request.OpcionaisIds ?? Array.Empty<Guid>()).Distinct().ToList();
        var opcionaisDoProduto = produto.Opcionais.Select(o => o.Id).ToHashSet();

        if (opcionaisIds.Any(id => !opcionaisDoProduto.Contains(id)))
            throw new NotFoundException("Opcional não encontrado neste produto.");

        var carrinho = await _carrinhos.ObterAsync(clienteId, cancellationToken);

        carrinho.AdicionarItem(produto.EstabelecimentoId, produto.Id, opcionaisIds, request.Quantidade);
        await _carrinhos.SalvarAsync(carrinho, cancellationToken);

        return await _montador.MontarAsync(carrinho, cancellationToken);
    }
}