using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Auth.Commands.RenovarSessao;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class RenovarSessaoTests
{
    private static readonly DateTime Agora = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

    private readonly Mock<IRefreshTokenRepository> _repo = new();
    private readonly Mock<IRefreshTokenGenerator> _gen = new();
    private readonly Mock<IIdentityService> _identity = new();
    private readonly Mock<IJwtTokenGenerator> _jwt = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private RenovarSessaoHandler CriarHandler()
    {
        var relogio = new RelogioFixo(Agora);
        var emissor = new EmissorDeSessao(_jwt.Object, _gen.Object, _repo.Object, relogio);

        return new RenovarSessaoHandler(_repo.Object, _gen.Object, _identity.Object, emissor, _uow.Object, relogio);
    }

    private (RefreshToken Token, UsuarioAutenticado Usuario) Cenario(DateTime expiraEm, bool revogado = false)
    {
        var usuario = new UsuarioAutenticado(Guid.NewGuid(), "ze@teste.com", new[] { Papeis.Comerciante });
        var token = new RefreshToken(usuario.Id, "hash-antigo", expiraEm);
        if (revogado) token.Revogar(Agora.AddMinutes(-5));

        _gen.Setup(g => g.CalcularHash("refresh-antigo")).Returns("hash-antigo");
        _repo.Setup(r => r.ObterPorHashAsync("hash-antigo", It.IsAny<CancellationToken>())).ReturnsAsync(token);
        _identity.Setup(i => i.ObterAutenticadoAsync(usuario.Id, It.IsAny<CancellationToken>())).ReturnsAsync(usuario);
        _jwt.Setup(j => j.Gerar(usuario)).Returns(new TokenDto("access-novo", Agora.AddMinutes(15)));
        _gen.Setup(g => g.Gerar(Agora))
            .Returns(new RefreshTokenGerado("refresh-novo", "hash-novo", Agora.AddDays(7)));

        return (token, usuario);
    }

    [Fact]
    public async Task Handle_TokenValido_DeveRotacionarRevogandoOAntigo()
    {
        var (token, usuario) = Cenario(Agora.AddDays(3));

        var resultado = await CriarHandler()
            .Handle(new RenovarSessaoCommand("refresh-antigo"), CancellationToken.None);

        resultado.AccessToken.Should().Be("access-novo");
        resultado.RefreshToken.Should().Be("refresh-novo");
        token.Revogado.Should().BeTrue();
        token.SubstituidoPorHash.Should().Be("hash-novo");
        _repo.Verify(r => r.AdicionarAsync(
            It.Is<RefreshToken>(t => t.TokenHash == "hash-novo" && t.UsuarioId == usuario.Id),
            It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TokenInexistente_DeveLancarExcecaoSemSalvar()
    {
        _gen.Setup(g => g.CalcularHash(It.IsAny<string>())).Returns("hash-qualquer");
        _repo.Setup(r => r.ObterPorHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        var act = () => CriarHandler()
            .Handle(new RenovarSessaoCommand("lixo"), CancellationToken.None);

        await act.Should().ThrowAsync<RefreshTokenInvalidoException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TokenJaRevogado_DeveRevogarTodasAsSessoesELancarExcecao()
    {
        var (_, usuario) = Cenario(Agora.AddDays(3), revogado: true);

        var act = () => CriarHandler()
            .Handle(new RenovarSessaoCommand("refresh-antigo"), CancellationToken.None);

        await act.Should().ThrowAsync<RefreshTokenInvalidoException>();
        _repo.Verify(r => r.RevogarTodosDoUsuarioAsync(
            usuario.Id, Agora, It.IsAny<CancellationToken>()), Times.Once);
        _repo.Verify(r => r.AdicionarAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Never);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_TokenExpirado_DeveLancarExcecaoSemRevogarAsDemais()
    {
        Cenario(Agora.AddMinutes(-1));

        var act = () => CriarHandler()
            .Handle(new RenovarSessaoCommand("refresh-antigo"), CancellationToken.None);

        await act.Should().ThrowAsync<RefreshTokenInvalidoException>();
        _repo.Verify(r => r.RevogarTodosDoUsuarioAsync(
            It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Never);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_UsuarioNaoExisteMais_DeveLancarExcecao()
    {
        var (_, usuario) = Cenario(Agora.AddDays(3));
        _identity.Setup(i => i.ObterAutenticadoAsync(usuario.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UsuarioAutenticado?)null);

        var act = () => CriarHandler()
            .Handle(new RenovarSessaoCommand("refresh-antigo"), CancellationToken.None);

        await act.Should().ThrowAsync<RefreshTokenInvalidoException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validator_TokenVazio_DeveSerInvalido(string token)
    {
        var resultado = new RenovarSessaoCommandValidator().Validate(new RenovarSessaoCommand(token));

        resultado.IsValid.Should().BeFalse();
    }
}