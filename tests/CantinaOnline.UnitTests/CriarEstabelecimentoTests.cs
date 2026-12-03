using CantinaOnline.Application.Estabelecimentos.Commands.CriarEstabelecimento;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class CriarEstabelecimentoTests
{
    private readonly Mock<IEstabelecimentoRepository> _repo = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    private CriarEstabelecimentoHandler CriarHandler() =>
        new(_repo.Object, _uow.Object, _currentUser.Object);

    private static CriarEstabelecimentoCommand ComandoValido() =>
        new("Cantina do Zé", "12.345.678/0001-95", "sp", "Franca", -20.53, -47.40);

    [Fact]
    public async Task Handle_Valido_DeveCriarComDonoNormalizandoCnpjEEstado()
    {
        var idLogado = Guid.NewGuid();
        _currentUser.Setup(c => c.Id).Returns((Guid?)idLogado);
        _repo.Setup(r => r.CnpjExisteAsync("12345678000195", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var resultado = await CriarHandler().Handle(ComandoValido(), CancellationToken.None);

        resultado.Cnpj.Should().Be("12345678000195");
        resultado.Estado.Should().Be("SP");
        _repo.Verify(r => r.AdicionarAsync(
            It.Is<Estabelecimento>(e => e.IdAdmin == idLogado && e.Cnpj == "12345678000195"),
            It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_SemUsuarioLogado_DeveLancarForbiddenSemSalvar()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)null);

        var act = () => CriarHandler().Handle(ComandoValido(), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        _repo.Verify(r => r.AdicionarAsync(
            It.IsAny<Estabelecimento>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_CnpjJaExiste_DeveLancarConflictSemSalvar()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)Guid.NewGuid());
        _repo.Setup(r => r.CnpjExisteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var act = () => CriarHandler().Handle(ComandoValido(), CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("", "12345678000195", "SP", "Franca", -20.5, -47.4)]
    [InlineData("Cantina", "123", "SP", "Franca", -20.5, -47.4)]
    [InlineData("Cantina", "12345678000195", "SPP", "Franca", -20.5, -47.4)]
    [InlineData("Cantina", "12345678000195", "SP", "Franca", 91.0, -47.4)]
    public void Validator_DadosInvalidos_DeveSerInvalido(
        string razao, string cnpj, string estado, string cidade, double lat, double lng)
    {
        var resultado = new CriarEstabelecimentoCommandValidator()
            .Validate(new CriarEstabelecimentoCommand(razao, cnpj, estado, cidade, lat, lng));

        resultado.IsValid.Should().BeFalse();
    }
}