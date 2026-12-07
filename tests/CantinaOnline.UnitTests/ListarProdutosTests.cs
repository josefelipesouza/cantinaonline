using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Produtos.Queries.ListarProdutos;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class ListarProdutosTests
{
    private readonly Mock<IEstabelecimentoRepository> _estabelecimentos = new();
    private readonly Mock<IProdutoRepository> _produtos = new();

    private ListarProdutosHandler CriarHandler() => new(_estabelecimentos.Object, _produtos.Object);

    [Fact]
    public async Task Handle_EstabelecimentoInexistente_DeveLancarNotFound()
    {
        _estabelecimentos
            .Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Estabelecimento?)null);

        var act = () => CriarHandler().Handle(
            new ListarProdutosQuery(Guid.NewGuid(), null, 1, 20), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_Existente_DeveRetornarPaginaComTotalEFiltro()
    {
        var estabelecimento = new Estabelecimento(
            Guid.NewGuid(), "Cantina do Zé", "12345678000195", new Endereco("SP", "Franca", -20.53, -47.40));
        var categoriaId = Guid.NewGuid();
        var produto = estabelecimento.AdicionarProduto(categoriaId, "Açaí 300ml", "Com granola", 15.90m);

        _estabelecimentos
            .Setup(r => r.ObterPorIdAsync(estabelecimento.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(estabelecimento);
        _produtos
            .Setup(r => r.ListarPorEstabelecimentoAsync(
                estabelecimento.Id, categoriaId, 2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<Produto>)new List<Produto> { produto }, 25));

        var resultado = await CriarHandler().Handle(
            new ListarProdutosQuery(estabelecimento.Id, categoriaId, 2, 10), CancellationToken.None);

        resultado.Pagina.Should().Be(2);
        resultado.TamanhoPagina.Should().Be(10);
        resultado.Total.Should().Be(25);
        resultado.Itens.Should().ContainSingle().Which.Nome.Should().Be("Açaí 300ml");
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 51)]
    public void Validator_Invalido_DeveSerInvalido(int pagina, int tamanho)
    {
        var resultado = new ListarProdutosQueryValidator().Validate(
            new ListarProdutosQuery(Guid.NewGuid(), null, pagina, tamanho));

        resultado.IsValid.Should().BeFalse();
    }
}