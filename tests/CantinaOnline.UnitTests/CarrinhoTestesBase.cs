using CantinaOnline.Application.Carrinhos;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Carrinhos;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using Moq;

namespace CantinaOnline.UnitTests;

public abstract class CarrinhoTestesBase
{
    protected readonly Mock<ICarrinhoRepository> CarrinhoRepo = new();
    protected readonly Mock<IProdutoRepository> ProdutoRepo = new();
    protected readonly Mock<IEstabelecimentoRepository> EstabelecimentoRepo = new();
    protected readonly Mock<ICurrentUser> UsuarioAtual = new();

    protected readonly Guid ClienteId = Guid.NewGuid();
    protected readonly Carrinho CarrinhoDoCliente;

    private readonly List<Produto> _catalogo = new();
    private readonly List<Estabelecimento> _lojas = new();

    protected CarrinhoTestesBase()
    {
        CarrinhoDoCliente = new Carrinho(ClienteId);

        UsuarioAtual.Setup(c => c.Id).Returns((Guid?)ClienteId);

        CarrinhoRepo
            .Setup(r => r.ObterAsync(ClienteId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(CarrinhoDoCliente);

        ProdutoRepo
            .Setup(r => r.ObterComOpcionaisAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => _catalogo.FirstOrDefault(p => p.Id == id));

        ProdutoRepo
            .Setup(r => r.ListarPorIdsComOpcionaisAsync(
                It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<Guid> ids, CancellationToken _) =>
                (IReadOnlyList<Produto>)_catalogo.Where(p => ids.Contains(p.Id)).ToList());

        EstabelecimentoRepo
            .Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => _lojas.FirstOrDefault(e => e.Id == id));
    }

    protected MontadorDeCarrinho Montador() => new(ProdutoRepo.Object, EstabelecimentoRepo.Object);

    /// <summary>Cria um produto em um estabelecimento novo (cada chamada é uma loja diferente).</summary>
    protected Produto NovoProduto(decimal preco = 22.50m, bool disponivel = true)
    {
        var estabelecimento = new Estabelecimento(
            Guid.NewGuid(), "Cantina do Zé", "12345678000195", new Endereco("SP", "Franca", -20.53, -47.40));
        var produto = estabelecimento.AdicionarProduto(Guid.NewGuid(), "Açaí 500ml", "Com granola", preco);

        if (!disponivel)
            produto.DefinirDisponibilidade(false);

        _lojas.Add(estabelecimento);
        _catalogo.Add(produto);

        return produto;
    }

    protected CarrinhoItem ColocarNoCarrinho(Produto produto, int quantidade = 1, params Guid[] opcionaisIds)
        => CarrinhoDoCliente.AdicionarItem(produto.EstabelecimentoId, produto.Id, opcionaisIds, quantidade);

    protected void SemUsuarioLogado() => UsuarioAtual.Setup(c => c.Id).Returns((Guid?)null);

    protected void RemoverDoCatalogo(Produto produto) => _catalogo.Remove(produto);
}