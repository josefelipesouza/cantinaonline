using CantinaOnline.Application.Estabelecimentos;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Produtos.Commands.AlterarDisponibilidade;

public class AlterarDisponibilidadeHandler : IRequestHandler<AlterarDisponibilidadeCommand, ProdutoDto>
{
    private readonly IProdutoRepository _produtos;
    private readonly IEstabelecimentoRepository _estabelecimentos;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public AlterarDisponibilidadeHandler(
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

    public async Task<ProdutoDto> Handle(AlterarDisponibilidadeCommand request, CancellationToken cancellationToken)
    {
        var produto = await _produtos.ObterPorIdAsync(request.ProdutoId, cancellationToken)
            ?? throw new NotFoundException("Produto não encontrado.");

        var estabelecimento = await _estabelecimentos.ObterPorIdAsync(produto.EstabelecimentoId, cancellationToken)
            ?? throw new NotFoundException("Estabelecimento não encontrado.");

        estabelecimento.GarantirDono(_currentUser);

        produto.DefinirDisponibilidade(request.Disponivel);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return produto.ToDto();
    }
}