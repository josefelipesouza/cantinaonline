using CantinaOnline.Application.Categorias.Commands.CriarCategoria;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class CriarCategoriaTests
{
    private readonly Mock<ICategoriaRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    private CriarCategoriaHandler CriarHandler() => new(_repository.Object, _unitOfWork.Object);

    [Fact]
    public async Task Handle_NomeNovo_DeveAdicionarESalvar()
    {
        _repository
            .Setup(r => r.NomeExisteAsync("Açaí", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var resultado = await CriarHandler()
            .Handle(new CriarCategoriaCommand("Açaí", "Cremes e açaís"), CancellationToken.None);

        resultado.Nome.Should().Be("Açaí");
        resultado.Id.Should().NotBeEmpty();
        _repository.Verify(r => r.AdicionarAsync(It.IsAny<Categoria>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NomeJaExiste_DeveLancarConflictException()
    {
        _repository
            .Setup(r => r.NomeExisteAsync("Açaí", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => CriarHandler()
            .Handle(new CriarCategoriaCommand("Açaí", null), CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validator_NomeVazio_DeveSerInvalido(string nome)
    {
        var validator = new CriarCategoriaCommandValidator();

        var resultado = validator.Validate(new CriarCategoriaCommand(nome, null));

        resultado.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validator_NomeMuitoLongo_DeveSerInvalido()
    {
        var validator = new CriarCategoriaCommandValidator();

        var resultado = validator.Validate(new CriarCategoriaCommand(new string('a', 101), null));

        resultado.IsValid.Should().BeFalse();
    }
}
