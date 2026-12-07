using CantinaOnline.Application.Estabelecimentos;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Produtos.Commands.AdicionarProduto;

public class AdicionarProdutoHandler : IRequestHandler<AdicionarProdutoCommand, ProdutoDto>
{
    private readonly IEstabelecimentoRepository _estabelecimentos;
    private readonly ICategoriaRepository _categorias;
    private readonly IProdutoRepository _produtos;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public AdicionarProdutoHandler(
        IEstabelecimentoRepository estabelecimentos,
        ICategoriaRepository categorias,
        IProdutoRepository produtos,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _estabelecimentos = estabelecimentos;
        _categorias = categorias;
        _produtos = produtos;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ProdutoDto> Handle(AdicionarProdutoCommand request, CancellationToken cancellationToken)
    {
        var estabelecimento = await _estabelecimentos.ObterPorIdAsync(request.EstabelecimentoId, cancellationToken)
            ?? throw new NotFoundException("Estabelecimento não encontrado.");

        estabelecimento.GarantirDono(_currentUser);

        if (!await _categorias.ExisteAsync(request.CategoriaId, cancellationToken))
            throw new NotFoundException("Categoria não encontrada.");

        var produto = estabelecimento.AdicionarProduto(
            request.CategoriaId, request.Nome, request.Descricao ?? string.Empty, request.Preco);

        await _produtos.AdicionarAsync(produto, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return produto.ToDto();
    }
}