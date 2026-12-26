using CantinaOnline.Application.Carrinhos.Commands.AlterarQuantidadeItem;
using CantinaOnline.Application.Carrinhos.Commands.LimparCarrinho;
using CantinaOnline.Application.Carrinhos.Commands.RemoverItem;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Domain.Carrinhos;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class GestaoCarrinhoTests : CarrinhoTestesBase
{
    private AlterarQuantidadeItemHandler HandlerAlterar() =>
        new(CarrinhoRepo.Object, Montador(), UsuarioAtual.Object);

    private RemoverItemHandler HandlerRemover() =>
        new(CarrinhoRepo.Object, Montador(), UsuarioAtual.Object);

    private LimparCarrinhoHandler HandlerLimpar() =>
        new(CarrinhoRepo.Object, UsuarioAtual.Object);

    // ---------- Alterar quantidade ----------

    [Fact]
    public async Task Alterar_Valida_DeveAtualizarESalvar()
    {
        var produto = NovoProduto();
        var item = ColocarNoCarrinho(produto, 1);

        var dto = await HandlerAlterar().Handle(
            new AlterarQuantidadeItemCommand(item.Id, 5), CancellationToken.None);

        dto.Itens.Should().ContainSingle().Which.Quantidade.Should().Be(5);
        CarrinhoRepo.Verify(r => r.SalvarAsync(CarrinhoDoCliente, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Alterar_ItemInexistente_DeveLancarNotFoundSemSalvar()
    {
        var act = () => HandlerAlterar().Handle(
            new AlterarQuantidadeItemCommand(Guid.NewGuid(), 3), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        CarrinhoRepo.Verify(r => r.SalvarAsync(It.IsAny<Carrinho>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Alterar_SemUsuarioLogado_DeveLancarForbidden()
    {
        SemUsuarioLogado();

        var act = () => HandlerAlterar().Handle(
            new AlterarQuantidadeItemCommand(Guid.NewGuid(), 3), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Theory]
    [InlineData(true, 1)]    // item vazio
    [InlineData(false, 0)]   // quantidade zero
    [InlineData(false, 21)]  // quantidade acima do limite
    public void AlterarValidator_DadosInvalidos_DeveSerInvalido(bool itemVazio, int quantidade)
    {
        var resultado = new AlterarQuantidadeItemCommandValidator().Validate(
            new AlterarQuantidadeItemCommand(itemVazio ? Guid.Empty : Guid.NewGuid(), quantidade));

        resultado.IsValid.Should().BeFalse();
    }

    [Fact]
    public void AlterarValidator_DadosValidos_DeveSerValido()
    {
        var resultado = new AlterarQuantidadeItemCommandValidator().Validate(
            new AlterarQuantidadeItemCommand(Guid.NewGuid(), 20));

        resultado.IsValid.Should().BeTrue();
    }

    // ---------- Remover item ----------

    [Fact]
    public async Task Remover_Existente_DeveRemoverSomenteEleESalvar()
    {
        var produto = NovoProduto();
        var granola = produto.AdicionarOpcional("Granola", true, 0);
        var simples = ColocarNoCarrinho(produto, 1);
        var comGranola = ColocarNoCarrinho(produto, 1, granola.Id);

        var dto = await HandlerRemover().Handle(new RemoverItemCommand(simples.Id), CancellationToken.None);

        dto.Itens.Should().ContainSingle().Which.Id.Should().Be(comGranola.Id);
        CarrinhoRepo.Verify(r => r.SalvarAsync(CarrinhoDoCliente, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Remover_Ultimo_DeveDevolverCarrinhoVazio()
    {
        var produto = NovoProduto();
        var item = ColocarNoCarrinho(produto, 2);

        var dto = await HandlerRemover().Handle(new RemoverItemCommand(item.Id), CancellationToken.None);

        dto.Itens.Should().BeEmpty();
        dto.EstabelecimentoId.Should().BeNull();
        dto.Total.Should().Be(0m);
        dto.PodeFinalizar.Should().BeFalse();
    }

    [Fact]
    public async Task Remover_ItemInexistente_DeveLancarNotFoundSemSalvar()
    {
        var act = () => HandlerRemover().Handle(
            new RemoverItemCommand(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        CarrinhoRepo.Verify(r => r.SalvarAsync(It.IsAny<Carrinho>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- Limpar ----------

    [Fact]
    public async Task Limpar_DeveRemoverOCarrinhoDoCliente()
    {
        await HandlerLimpar().Handle(new LimparCarrinhoCommand(), CancellationToken.None);

        CarrinhoRepo.Verify(r => r.RemoverAsync(ClienteId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Limpar_SemUsuarioLogado_DeveLancarForbiddenSemRemover()
    {
        SemUsuarioLogado();

        var act = () => HandlerLimpar().Handle(new LimparCarrinhoCommand(), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        CarrinhoRepo.Verify(r => r.RemoverAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}