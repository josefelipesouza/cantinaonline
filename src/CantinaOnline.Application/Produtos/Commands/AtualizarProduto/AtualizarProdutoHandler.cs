using CantinaOnline.Application.Estabelecimentos;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Produtos.Commands.AtualizarProduto;

public class AtualizarProdutoHandler : IRequestHandler<AtualizarProdutoCommand, ProdutoDto>
{
    private readonly IProdutoRepository _produtos;
    private readonly IEstabelecimentoRepository _estabelecimentos;
    private readonly ICategoriaRepository _categorias;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public AtualizarProdutoHandler(
        IProdutoRepository produtos,
        IEstabelecimentoRepository estabelecimentos,
        ICategoriaRepository categorias,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser)
    {
        _produtos = produtos;
        _estabelecimentos = estabelecimentos;
        _categorias = categorias;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ProdutoDto> Handle(AtualizarProdutoCommand request, CancellationToken cancellationToken)
    {
        var produto = await _produtos.ObterPorIdAsync(request.ProdutoId, cancellationToken)
            ?? throw new NotFoundException("Produto não encontrado.");

        var estabelecimento = await _estabelecimentos.ObterPorIdAsync(produto.EstabelecimentoId, cancellationToken)
            ?? throw new NotFoundException("Estabelecimento não encontrado.");

        estabelecimento.GarantirDono(_currentUser);

        if (!await _categorias.ExisteAsync(request.CategoriaId, cancellationToken))
            throw new NotFoundException("Categoria não encontrada.");

        produto.Atualizar(request.CategoriaId, request.Nome, request.Descricao, request.Preco);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return produto.ToDto();
    }
}