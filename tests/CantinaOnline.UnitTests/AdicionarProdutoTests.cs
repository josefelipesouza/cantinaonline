using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Application.Produtos.Commands.AdicionarProduto;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class AdicionarProdutoTests
{
    private readonly Mock<IEstabelecimentoRepository> _estabelecimentos = new();
    private readonly Mock<ICategoriaRepository> _categorias = new();
    private readonly Mock<IProdutoRepository> _produtos = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    private AdicionarProdutoHandler CriarHandler() =>
        new(_estabelecimentos.Object, _categorias.Object, _produtos.Object, _uow.Object, _currentUser.Object);

    private static Estabelecimento NovoEstabelecimento(Guid dono) =>
        new(dono, "Cantina do Zé", "12345678000195", new Endereco("SP", "Franca", -20.53, -47.40));

    private void Cenario(Estabelecimento estabelecimento, Guid logado, bool categoriaExiste = true)
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)logado);
        _estabelecimentos
            .Setup(r => r.ObterPorIdAsync(estabelecimento.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(estabelecimento);
        _categorias
            .Setup(r => r.ExisteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(categoriaExiste);
    }

    [Fact]
    public async Task Handle_Dono_DeveAdicionarProduto()
    {
        var dono = Guid.NewGuid();
        var estabelecimento = NovoEstabelecimento(dono);
        Cenario(estabelecimento, dono);

        var comando = new AdicionarProdutoCommand(
            estabelecimento.Id, Guid.NewGuid(), "Açaí 300ml", "Com granola", 15.90m);

        var dto = await CriarHandler().Handle(comando, CancellationToken.None);

        dto.Nome.Should().Be("Açaí 300ml");
        dto.EstabelecimentoId.Should().Be(estabelecimento.Id);
        dto.Disponivel.Should().BeTrue();
        _produtos.Verify(p => p.AdicionarAsync(
            It.Is<Produto>(x => x.EstabelecimentoId == estabelecimento.Id),
            It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_OutroComerciante_DeveLancarForbiddenSemSalvar()
    {
        var estabelecimento = NovoEstabelecimento(Guid.NewGuid());
        Cenario(estabelecimento, logado: Guid.NewGuid());

        var comando = new AdicionarProdutoCommand(
            estabelecimento.Id, Guid.NewGuid(), "Açaí 300ml", null, 15.90m);

        var act = () => CriarHandler().Handle(comando, CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        _produtos.Verify(p => p.AdicionarAsync(
            It.IsAny<Produto>(), It.IsAny<CancellationToken>()), Times.Never);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_EstabelecimentoInexistente_DeveLancarNotFound()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)Guid.NewGuid());
        _estabelecimentos
            .Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Estabelecimento?)null);

        var comando = new AdicionarProdutoCommand(
            Guid.NewGuid(), Guid.NewGuid(), "Açaí 300ml", null, 15.90m);

        var act = () => CriarHandler().Handle(comando, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_CategoriaInexistente_DeveLancarNotFoundSemSalvar()
    {
        var dono = Guid.NewGuid();
        var estabelecimento = NovoEstabelecimento(dono);
        Cenario(estabelecimento, dono, categoriaExiste: false);

        var comando = new AdicionarProdutoCommand(
            estabelecimento.Id, Guid.NewGuid(), "Açaí 300ml", null, 15.90m);

        var act = () => CriarHandler().Handle(comando, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(false, "", 10.0)]
    [InlineData(false, "Açaí", 0.0)]
    [InlineData(false, "Açaí", -5.0)]
    [InlineData(true, "Açaí", 10.0)]
    public void Validator_DadosInvalidos_DeveSerInvalido(bool categoriaVazia, string nome, double preco)
    {
        var categoriaId = categoriaVazia ? Guid.Empty : Guid.NewGuid();

        var resultado = new AdicionarProdutoCommandValidator().Validate(
            new AdicionarProdutoCommand(Guid.NewGuid(), categoriaId, nome, null, (decimal)preco));

        resultado.IsValid.Should().BeFalse();
    }
}