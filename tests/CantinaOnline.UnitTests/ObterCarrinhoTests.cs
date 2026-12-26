using CantinaOnline.Application.Carrinhos.Queries.ObterCarrinho;
using CantinaOnline.Application.Exceptions;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class ObterCarrinhoTests : CarrinhoTestesBase
{
    private ObterCarrinhoHandler CriarHandler() =>
        new(CarrinhoRepo.Object, Montador(), UsuarioAtual.Object);

    [Fact]
    public async Task Obter_CarrinhoVazio_DeveRetornarVazioQueNaoPodeFinalizar()
    {
        var dto = await CriarHandler().Handle(new ObterCarrinhoQuery(), CancellationToken.None);

        dto.EstabelecimentoId.Should().BeNull();
        dto.Itens.Should().BeEmpty();
        dto.Total.Should().Be(0m);
        dto.PodeFinalizar.Should().BeFalse();
    }

    [Fact]
    public async Task Obter_PrecoDoProdutoMudou_DeveUsarOPrecoAtual()
    {
        var produto = NovoProduto(preco: 20m);
        ColocarNoCarrinho(produto, 2);

        produto.AlterarPreco(25m);

        var dto = await CriarHandler().Handle(new ObterCarrinhoQuery(), CancellationToken.None);

        dto.Itens.Single().PrecoUnitario.Should().Be(25m);
        dto.Total.Should().Be(50m);
    }

    [Fact]
    public async Task Obter_ProdutoFicouIndisponivel_DeveMarcarItemETirarDoTotal()
    {
        var produto = NovoProduto();
        ColocarNoCarrinho(produto, 1);

        produto.DefinirDisponibilidade(false);

        var dto = await CriarHandler().Handle(new ObterCarrinhoQuery(), CancellationToken.None);

        dto.Itens.Single().Disponivel.Should().BeFalse();
        dto.Total.Should().Be(0m);
        dto.PodeFinalizar.Should().BeFalse();
    }

    [Fact]
    public async Task Obter_OpcionalFoiRemovido_DeveMarcarItemIndisponivel()
    {
        var produto = NovoProduto();
        var granola = produto.AdicionarOpcional("Granola", true, 0);
        ColocarNoCarrinho(produto, 1, granola.Id);

        produto.RemoverOpcional(granola);

        var dto = await CriarHandler().Handle(new ObterCarrinhoQuery(), CancellationToken.None);

        var item = dto.Itens.Single();
        item.Disponivel.Should().BeFalse();
        item.Opcionais.Should().BeEmpty();
        dto.PodeFinalizar.Should().BeFalse();
    }

    [Fact]
    public async Task Obter_ProdutoNaoExisteMais_DeveMostrarComoRemovido()
    {
        var produto = NovoProduto();
        ColocarNoCarrinho(produto, 1);

        RemoverDoCatalogo(produto);

        var dto = await CriarHandler().Handle(new ObterCarrinhoQuery(), CancellationToken.None);

        var item = dto.Itens.Single();
        item.Nome.Should().Be("Produto removido");
        item.Disponivel.Should().BeFalse();
        dto.Total.Should().Be(0m);
        dto.PodeFinalizar.Should().BeFalse();
    }

    [Fact]
    public async Task Obter_SemUsuarioLogado_DeveLancarForbidden()
    {
        SemUsuarioLogado();

        var act = () => CriarHandler().Handle(new ObterCarrinhoQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
    }
}