using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Application.Produtos.Commands.AlterarDisponibilidade;
using CantinaOnline.Application.Produtos.Commands.AtualizarProduto;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class GestaoProdutoTests
{
    private readonly Mock<IProdutoRepository> _produtos = new();
    private readonly Mock<IEstabelecimentoRepository> _estabelecimentos = new();
    private readonly Mock<ICategoriaRepository> _categorias = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    private AtualizarProdutoHandler HandlerAtualizar() =>
        new(_produtos.Object, _estabelecimentos.Object, _categorias.Object, _uow.Object, _currentUser.Object);

    private AlterarDisponibilidadeHandler HandlerDisponibilidade() =>
        new(_produtos.Object, _estabelecimentos.Object, _uow.Object, _currentUser.Object);

    private Produto Cenario(Guid dono, Guid logado, bool categoriaExiste = true)
    {
        var estabelecimento = new Estabelecimento(
            dono, "Cantina do Zé", "12345678000195", new Endereco("SP", "Franca", -20.53, -47.40));
        var produto = estabelecimento.AdicionarProduto(Guid.NewGuid(), "Açaí 300ml", "Com granola", 15.90m);

        _currentUser.Setup(c => c.Id).Returns((Guid?)logado);
        _produtos.Setup(r => r.ObterPorIdAsync(produto.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(produto);
        _estabelecimentos.Setup(r => r.ObterPorIdAsync(estabelecimento.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(estabelecimento);
        _categorias.Setup(r => r.ExisteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(categoriaExiste);

        return produto;
    }

    // ---------- Atualizar ----------

    [Fact]
    public async Task Atualizar_Dono_DeveAlterarOsCampos()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);
        var novaCategoria = Guid.NewGuid();

        var dto = await HandlerAtualizar().Handle(
            new AtualizarProdutoCommand(produto.Id, novaCategoria, "Açaí 500ml", "Maior", 22.50m),
            CancellationToken.None);

        dto.Nome.Should().Be("Açaí 500ml");
        dto.Preco.Should().Be(22.50m);
        dto.CategoriaId.Should().Be(novaCategoria);
        produto.Nome.Should().Be("Açaí 500ml");
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Atualizar_OutroComerciante_DeveLancarForbiddenSemAlterar()
    {
        var produto = Cenario(dono: Guid.NewGuid(), logado: Guid.NewGuid());

        var act = () => HandlerAtualizar().Handle(
            new AtualizarProdutoCommand(produto.Id, Guid.NewGuid(), "Hackeado", null, 1m),
            CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        produto.Nome.Should().Be("Açaí 300ml");
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Atualizar_ProdutoInexistente_DeveLancarNotFound()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)Guid.NewGuid());
        _produtos.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var act = () => HandlerAtualizar().Handle(
            new AtualizarProdutoCommand(Guid.NewGuid(), Guid.NewGuid(), "Açaí", null, 10m),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Atualizar_CategoriaInexistente_DeveLancarNotFoundSemSalvar()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono, categoriaExiste: false);

        var act = () => HandlerAtualizar().Handle(
            new AtualizarProdutoCommand(produto.Id, Guid.NewGuid(), "Açaí", null, 10m),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("", 10.0)]
    [InlineData("Açaí", 0.0)]
    public void AtualizarValidator_DadosInvalidos_DeveSerInvalido(string nome, double preco)
    {
        var resultado = new AtualizarProdutoCommandValidator().Validate(
            new AtualizarProdutoCommand(Guid.NewGuid(), Guid.NewGuid(), nome, null, (decimal)preco));

        resultado.IsValid.Should().BeFalse();
    }

    // ---------- Disponibilidade ----------

    [Fact]
    public async Task Disponibilidade_Dono_DeveAlterar()
    {
        var dono = Guid.NewGuid();
        var produto = Cenario(dono, dono);

        var dto = await HandlerDisponibilidade().Handle(
            new AlterarDisponibilidadeCommand(produto.Id, false), CancellationToken.None);

        dto.Disponivel.Should().BeFalse();
        produto.Disponivel.Should().BeFalse();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Disponibilidade_OutroComerciante_DeveLancarForbiddenSemAlterar()
    {
        var produto = Cenario(dono: Guid.NewGuid(), logado: Guid.NewGuid());

        var act = () => HandlerDisponibilidade().Handle(
            new AlterarDisponibilidadeCommand(produto.Id, false), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        produto.Disponivel.Should().BeTrue();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Disponibilidade_ProdutoInexistente_DeveLancarNotFound()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)Guid.NewGuid());
        _produtos.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Produto?)null);

        var act = () => HandlerDisponibilidade().Handle(
            new AlterarDisponibilidadeCommand(Guid.NewGuid(), false), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}