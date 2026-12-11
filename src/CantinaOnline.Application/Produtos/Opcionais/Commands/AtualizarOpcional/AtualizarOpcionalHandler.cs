using CantinaOnline.Application.Estabelecimentos;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Produtos.Opcionais.Commands.AtualizarOpcional;

public class AtualizarOpcionalHandler : IRequestHandler<AtualizarOpcionalCommand, OpcionalProdutoDto>
{
    private readonly IProdutoRepository _produtos;
    private readonly IEstabelecimentoRepository _estabelecimentos;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public AtualizarOpcionalHandler(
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

    public async Task<OpcionalProdutoDto> Handle(
        AtualizarOpcionalCommand request, CancellationToken cancellationToken)
    {
        var produto = await _produtos.ObterComOpcionaisAsync(request.ProdutoId, cancellationToken)
            ?? throw new NotFoundException("Produto não encontrado.");

        var estabelecimento = await _estabelecimentos.ObterPorIdAsync(produto.EstabelecimentoId, cancellationToken)
            ?? throw new NotFoundException("Estabelecimento não encontrado.");

        estabelecimento.GarantirDono(_currentUser);

        var opcional = produto.Opcionais.FirstOrDefault(o => o.Id == request.OpcionalId)
            ?? throw new NotFoundException("Opcional não encontrado.");

        if (produto.TemOpcionalComNome(request.Nome, ignorarId: opcional.Id))
            throw new ConflictException($"Já existe um opcional chamado '{request.Nome.Trim()}' neste produto.");

        opcional.Atualizar(request.Nome, request.Gratis, request.Valor);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return opcional.ToDto();
    }
}