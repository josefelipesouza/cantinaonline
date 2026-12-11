using CantinaOnline.Application.Estabelecimentos;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Produtos.Opcionais.Commands.RemoverOpcional;

public class RemoverOpcionalHandler : IRequestHandler<RemoverOpcionalCommand>
{
    private readonly IProdutoRepository _produtos;
    private readonly IEstabelecimentoRepository _estabelecimentos;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public RemoverOpcionalHandler(
        IProdutoRepository produtos,
        IEstabelecimentoRepository estabelecimentos,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _produtos = produtos;
        _estabelecimentos = estabelecimentos;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task Handle(RemoverOpcionalCommand request, CancellationToken cancellationToken)
    {
        var produto = await _produtos.ObterComOpcionaisAsync(request.ProdutoId, cancellationToken)
            ?? throw new NotFoundException("Produto não encontrado.");

        var estabelecimento = await _estabelecimentos.ObterPorIdAsync(produto.EstabelecimentoId, cancellationToken)
            ?? throw new NotFoundException("Estabelecimento não encontrado.");

        estabelecimento.GarantirDono(_currentUser);

        var opcional = produto.Opcionais.FirstOrDefault(o => o.Id == request.OpcionalId)
            ?? throw new NotFoundException("Opcional não encontrado.");

        produto.RemoverOpcional(opcional);
        _produtos.RemoverOpcional(opcional);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}