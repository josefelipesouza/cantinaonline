using CantinaOnline.Application.Estabelecimentos;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Produtos.Opcionais.Commands.AdicionarOpcional;

public class AdicionarOpcionalHandler : IRequestHandler<AdicionarOpcionalCommand, OpcionalProdutoDto>
{
    private readonly IProdutoRepository _produtos;
    private readonly IEstabelecimentoRepository _estabelecimentos;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public AdicionarOpcionalHandler(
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
        AdicionarOpcionalCommand request, CancellationToken cancellationToken)
    {
        var produto = await _produtos.ObterComOpcionaisAsync(request.ProdutoId, cancellationToken)
            ?? throw new NotFoundException("Produto não encontrado.");

        var estabelecimento = await _estabelecimentos.ObterPorIdAsync(produto.EstabelecimentoId, cancellationToken)
            ?? throw new NotFoundException("Estabelecimento não encontrado.");

        estabelecimento.GarantirDono(_currentUser);

        if (produto.TemOpcionalComNome(request.Nome))
            throw new ConflictException($"Já existe um opcional chamado '{request.Nome.Trim()}' neste produto.");

        var opcional = produto.AdicionarOpcional(request.Nome, request.Gratis, request.Valor);

        await _produtos.AdicionarOpcionalAsync(opcional, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return opcional.ToDto();
    }
}