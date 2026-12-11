using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Application.Produtos.Opcionais.Commands.AdicionarOpcional;
using CantinaOnline.Application.Produtos.Opcionais.Commands.AtualizarOpcional;
using CantinaOnline.Application.Produtos.Opcionais.Commands.RemoverOpcional;
using CantinaOnline.Application.Produtos.Opcionais.Queries.ListarOpcionais;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class GestaoOpcionaisTests
{
    private readonly Mock<IProdutoRepository> _produtos = new();
    private readonly Mock<IEstabelecimentoRepository> _estabelecimentos = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    private AdicionarOpcionalHandler HandlerAdicionar() =>
        new(_produtos.Object, _estabelecimentos.Object, _uow.Object, _currentUser.Object);

    private AtualizarOpcionalHandler HandlerAtualizar() =>
        new(_produtos.Object, _estabelecimentos.Object, _uow.Object, _currentUser.Object);

    private RemoverOpcionalHandler HandlerRemover() =>
        new(_produtos.Object, _estabelecimentos.Object, _uow.Object, _currentUser.Object);

    private ListarOpcionaisHandler HandlerListar() => new(_produtos.Object);

    // Produto com dois opcionais: "Granola" (grátis) e "Leite condensado" (pago)
    private Produto Cenario(Guid dono, Guid logado)
    {
        var estabelecimento = new Estabelecimento(
            dono, "Cantina do Zé", "12345678000195", new Endereco("SP", "Franca", -20.53, -47.40));
        var produto = estabelecimento.AdicionarProduto(Guid.NewGuid(), "Açaí 500ml", "Com granola", 22.50m);
        produto.AdicionarOpcional("Granola", true, 0);
        produto.AdicionarOpcional("Leite condensado", false, 3.50m);

        _currentUser.Setup(c => c.Id).Returns((Guid?)logado);
        _produtos.Setup(r => r.ObterComOpcionaisAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _estabelecimentos.Setup(r => r.ObterPorIdAsync(estabelecimento.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(estabelecimento);

        return produto;
    }

    private void ProdutoInexistente()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)Guid.NewGuid());
        _produtos.Setup(r => r.ObterComOpcionaisAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);
    }

    private static Guid IdDe(Produto produto, string nome) =>
        produto.Opcionais.First(o => o.Nome == nome).Id;

    // ---------- Adicionar ----------

    [Fact]
    public async Task Adicionar_Dono_DeveAdicionarESalvar()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);

        var dto = await HandlerAdicionar().Handle(
            new AdicionarOpcionalCommand(produto.Id, "Banana", true, 0), CancellationToken.None);

        dto.Nome.Should().Be("Banana");
        dto.ProdutoId.Should().Be(produto.Id);
        _produtos.Verify(p => p.AdicionarOpcionalAsync(
            It.Is<OpcionalProduto>(o => o.Nome == "Banana"), It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Adicionar_OutroComerciante_DeveLancarForbiddenSemSalvar()
    {
        var produto = Cenario(dono: Guid.NewGuid(), logado: Guid.NewGuid());

        var act = () => HandlerAdicionar().Handle(
            new AdicionarOpcionalCommand(produto.Id, "Banana", true, 0), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        _produtos.Verify(p => p.AdicionarOpcionalAsync(
            It.IsAny<OpcionalProduto>(), It.IsAny<CancellationToken>()), Times.Never);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Adicionar_NomeDuplicado_DeveLancarConflictSemSalvar()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);

        var act = () => HandlerAdicionar().Handle(
            new AdicionarOpcionalCommand(produto.Id, "  granola ", true, 0), CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Adicionar_ProdutoInexistente_DeveLancarNotFound()
    {
        ProdutoInexistente();

        var act = () => HandlerAdicionar().Handle(
            new AdicionarOpcionalCommand(Guid.NewGuid(), "Banana", true, 0), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ---------- Atualizar ----------

    [Fact]
    public async Task Atualizar_Dono_DeveAlterarOsCampos()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);
        var id = IdDe(produto, "Leite condensado");

        var dto = await HandlerAtualizar().Handle(
            new AtualizarOpcionalCommand(produto.Id, id, "Leite condensado extra", false, 4m),
            CancellationToken.None);

        dto.Nome.Should().Be("Leite condensado extra");
        dto.Valor.Should().Be(4m);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Atualizar_MantendoOMesmoNome_NaoDeveDarConflito()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);
        var id = IdDe(produto, "Granola");

        var dto = await HandlerAtualizar().Handle(
            new AtualizarOpcionalCommand(produto.Id, id, "Granola", false, 1.50m),
            CancellationToken.None);

        dto.Valor.Should().Be(1.50m);
    }

    [Fact]
    public async Task Atualizar_OutroComerciante_DeveLancarForbiddenSemAlterar()
    {
        var produto = Cenario(dono: Guid.NewGuid(), logado: Guid.NewGuid());
        var id = IdDe(produto, "Leite condensado");

        var act = () => HandlerAtualizar().Handle(
            new AtualizarOpcionalCommand(produto.Id, id, "Hackeado", false, 0.01m),
            CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        produto.Opcionais.First(o => o.Id == id).Nome.Should().Be("Leite condensado");
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Atualizar_OpcionalInexistente_DeveLancarNotFound()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);

        var act = () => HandlerAtualizar().Handle(
            new AtualizarOpcionalCommand(produto.Id, Guid.NewGuid(), "Banana", true, 0),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Atualizar_NomeDeOutroOpcional_DeveLancarConflict()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);
        var id = IdDe(produto, "Granola");

        var act = () => HandlerAtualizar().Handle(
            new AtualizarOpcionalCommand(produto.Id, id, "Leite condensado", false, 3m),
            CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- Remover ----------

    [Fact]
    public async Task Remover_Dono_DeveRemoverESalvar()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);
        var id = IdDe(produto, "Granola");

        await HandlerRemover().Handle(new RemoverOpcionalCommand(produto.Id, id), CancellationToken.None);

        produto.Opcionais.Should().NotContain(o => o.Id == id);
        _produtos.Verify(p => p.RemoverOpcional(
            It.Is<OpcionalProduto>(o => o.Id == id)), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Remover_OutroComerciante_DeveLancarForbiddenSemRemover()
    {
        var produto = Cenario(dono: Guid.NewGuid(), logado: Guid.NewGuid());
        var id = IdDe(produto, "Granola");

        var act = () => HandlerRemover().Handle(
            new RemoverOpcionalCommand(produto.Id, id), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        produto.Opcionais.Should().HaveCount(2);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Remover_OpcionalInexistente_DeveLancarNotFound()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);

        var act = () => HandlerRemover().Handle(
            new RemoverOpcionalCommand(produto.Id, Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ---------- Listar ----------

    [Fact]
    public async Task Listar_DeveRetornarOrdenadoPorNome()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);

        var itens = await HandlerListar().Handle(
            new ListarOpcionaisQuery(produto.Id), CancellationToken.None);

        itens.Select(i => i.Nome).Should().Equal("Granola", "Leite condensado");
    }

    [Fact]
    public async Task Listar_ProdutoInexistente_DeveLancarNotFound()
    {
        ProdutoInexistente();

        var act = () => HandlerListar().Handle(
            new ListarOpcionaisQuery(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ---------- Validators ----------

    [Theory]
    [InlineData("", false, 5.0)]
    [InlineData("Granola", true, 2.0)]
    [InlineData("Granola", false, 0.0)]
    [InlineData("Granola", false, -1.0)]
    public void AdicionarValidator_DadosInvalidos_DeveSerInvalido(string nome, bool gratis, double valor)
    {
        var resultado = new AdicionarOpcionalCommandValidator().Validate(
            new AdicionarOpcionalCommand(Guid.NewGuid(), nome, gratis, (decimal)valor));

        resultado.IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("Granola", true, 0.0)]
    [InlineData("Leite condensado", false, 3.5)]
    public void AdicionarValidator_DadosValidos_DeveSerValido(string nome, bool gratis, double valor)
    {
        var resultado = new AdicionarOpcionalCommandValidator().Validate(
            new AdicionarOpcionalCommand(Guid.NewGuid(), nome, gratis, (decimal)valor));

        resultado.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", true, 0.0)]
    [InlineData("Granola", true, 2.0)]
    public void AtualizarValidator_DadosInvalidos_DeveSerInvalido(string nome, bool gratis, double valor)
    {
        var resultado = new AtualizarOpcionalCommandValidator().Validate(
            new AtualizarOpcionalCommand(Guid.NewGuid(), Guid.NewGuid(), nome, gratis, (decimal)valor));

        resultado.IsValid.Should().BeFalse();
    }
}