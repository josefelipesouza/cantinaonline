using CantinaOnline.Application.Auth.Commands.Logout;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class LogoutTests
{
    private static readonly DateTime Agora = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

    private readonly Mock<IRefreshTokenRepository> _repo = new();
    private readonly Mock<IRefreshTokenGenerator> _gen = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private LogoutHandler CriarHandler()
        => new(_repo.Object, _gen.Object, _uow.Object, new RelogioFixo(Agora));

    private RefreshToken Cenario(bool revogado = false)
    {
        var token = new RefreshToken(Guid.NewGuid(), "hash-1", Agora.AddDays(3));
        if (revogado) token.Revogar(Agora.AddMinutes(-5));

        _gen.Setup(g => g.CalcularHash("refresh-1")).Returns("hash-1");
        _repo.Setup(r => r.ObterPorHashAsync("hash-1", It.IsAny<CancellationToken>())).ReturnsAsync(token);

        return token;
    }

    [Fact]
    public async Task Handle_TokenAtivo_DeveRevogarESalvar()
    {
        var token = Cenario();

        await CriarHandler().Handle(new LogoutCommand("refresh-1"), CancellationToken.None);

        token.Revogado.Should().BeTrue();
        token.RevogadoEm.Should().Be(Agora);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TokenInexistente_NaoDeveLancarNemSalvar()
    {
        _gen.Setup(g => g.CalcularHash(It.IsAny<string>())).Returns("hash-x");
        _repo.Setup(r => r.ObterPorHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        var act = () => CriarHandler().Handle(new LogoutCommand("lixo"), CancellationToken.None);

        await act.Should().NotThrowAsync();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TokenJaRevogado_NaoDeveSalvarDeNovo()
    {
        Cenario(revogado: true);

        await CriarHandler().Handle(new LogoutCommand("refresh-1"), CancellationToken.None);

        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}