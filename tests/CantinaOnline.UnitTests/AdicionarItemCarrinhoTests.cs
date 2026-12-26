using CantinaOnline.Application.Carrinhos.Commands.AdicionarItem;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Domain.Common;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class AdicionarItemCarrinhoTests : CarrinhoTestesBase
{
    private AdicionarItemHandler CriarHandler() =>
        new(ProdutoRepo.Object, CarrinhoRepo.Object, Montador(), UsuarioAtual.Object);

    [Fact]
    public async Task Handle_Valido_DeveSalvarEMontarCarrinhoComTotal()
    {
        var produto = NovoProduto(preco: 22.50m);
        var leite = produto.AdicionarOpcional("Leite condensado", false, 3.50m);

        var dto = await CriarHandler().Handle(
            new AdicionarItemCommand(produto.Id, 2, new[] { leite.Id }), CancellationToken.None);

        dto.EstabelecimentoId.Should().Be(produto.EstabelecimentoId);
        dto.EstabelecimentoNome.Should().Be("Cantina do Zé");

        var item = dto.Itens.Should().ContainSingle().Subject;
        item.Quantidade.Should().Be(2);
        item.PrecoUnitario.Should().Be(22.50m);
        item.Opcionais.Should().ContainSingle().Which.Nome.Should().Be("Leite condensado");
        item.Subtotal.Should().Be(52.00m);   // (22,50 + 3,50) x 2

        dto.Total.Should().Be(52.00m);
        dto.PodeFinalizar.Should().BeTrue();
        CarrinhoRepo.Verify(r => r.SalvarAsync(CarrinhoDoCliente, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_SemUsuarioLogado_DeveLancarForbidden()
    {
        SemUsuarioLogado();

        var act = () => CriarHandler().Handle(
            new AdicionarItemCommand(Guid.NewGuid(), 1, null), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task Handle_ProdutoInexistente_DeveLancarNotFound()
    {
        var act = () => CriarHandler().Handle(
            new AdicionarItemCommand(Guid.NewGuid(), 1, null), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_ProdutoIndisponivel_DeveLancarConflictSemSalvar()
    {
        var produto = NovoProduto(disponivel: false);

        var act = () => CriarHandler().Handle(
            new AdicionarItemCommand(produto.Id, 1, null), CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        CarrinhoRepo.Verify(r => r.SalvarAsync(
            It.IsAny<CantinaOnline.Domain.Carrinhos.Carrinho>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_OpcionalDeOutroProduto_DeveLancarNotFoundSemSalvar()
    {
        var produto = NovoProduto();
        var outro = NovoProduto();
        var opcionalDeOutro = outro.AdicionarOpcional("Granola", true, 0);

        var act = () => CriarHandler().Handle(
            new AdicionarItemCommand(produto.Id, 1, new[] { opcionalDeOutro.Id }), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        CarrinhoDoCliente.Vazio.Should().BeTrue();
        CarrinhoRepo.Verify(r => r.SalvarAsync(
            It.IsAny<CantinaOnline.Domain.Carrinhos.Carrinho>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ProdutoDeOutroEstabelecimento_DeveLancarRegraDeNegocioSemSalvar()
    {
        var primeiro = NovoProduto();
        var segundo = NovoProduto();   // outro estabelecimento
        var handler = CriarHandler();

        await handler.Handle(new AdicionarItemCommand(primeiro.Id, 1, null), CancellationToken.None);

        var act = () => handler.Handle(new AdicionarItemCommand(segundo.Id, 1, null), CancellationToken.None);

        await act.Should().ThrowAsync<RegraDeNegocioException>();
        CarrinhoDoCliente.Itens.Should().ContainSingle();
        CarrinhoRepo.Verify(r => r.SalvarAsync(CarrinhoDoCliente, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_MesmoProdutoDuasVezes_DeveSomarNaMesmaLinha()
    {
        var produto = NovoProduto();
        var handler = CriarHandler();

        await handler.Handle(new AdicionarItemCommand(produto.Id, 1, null), CancellationToken.None);
        var dto = await handler.Handle(
            new AdicionarItemCommand(produto.Id, 2, Array.Empty<Guid>()), CancellationToken.None);

        dto.Itens.Should().ContainSingle().Which.Quantidade.Should().Be(3);
    }

    // ---------- Validator ----------

    [Theory]
    [InlineData(true, 1, 0, false)]    // produto vazio
    [InlineData(false, 0, 0, false)]   // quantidade zero
    [InlineData(false, 21, 0, false)]  // quantidade acima do limite
    [InlineData(false, 1, 21, false)]  // opcionais demais
    [InlineData(false, 1, 1, true)]    // um dos opcionais é Guid vazio
    public void Validator_DadosInvalidos_DeveSerInvalido(
        bool produtoVazio, int quantidade, int qtdOpcionais, bool incluirOpcionalVazio)
    {
        var opcionais = Enumerable.Range(0, qtdOpcionais).Select(_ => Guid.NewGuid()).ToList();
        if (incluirOpcionalVazio)
            opcionais.Add(Guid.Empty);

        var resultado = new AdicionarItemCommandValidator().Validate(
            new AdicionarItemCommand(produtoVazio ? Guid.Empty : Guid.NewGuid(), quantidade, opcionais));

        resultado.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validator_DadosValidos_DeveSerValido()
    {
        var validator = new AdicionarItemCommandValidator();

        validator.Validate(new AdicionarItemCommand(Guid.NewGuid(), 2, null))
            .IsValid.Should().BeTrue();
        validator.Validate(new AdicionarItemCommand(Guid.NewGuid(), 1, new[] { Guid.NewGuid() }))
            .IsValid.Should().BeTrue();
    }
}