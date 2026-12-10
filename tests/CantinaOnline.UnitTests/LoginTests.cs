using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Auth.Commands.Login;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class LoginTests
{
    private static readonly DateTime Agora = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

    private readonly Mock<IIdentityService> _identity = new();
    private readonly Mock<IJwtTokenGenerator> _jwt = new();
    private readonly Mock<IRefreshTokenGenerator> _refreshGen = new();
    private readonly Mock<IRefreshTokenRepository> _refreshRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private LoginHandler CriarHandler()
    {
        var emissor = new EmissorDeSessao(
            _jwt.Object, _refreshGen.Object, _refreshRepo.Object, new RelogioFixo(Agora));

        return new LoginHandler(_identity.Object, emissor, _uow.Object);
    }

    [Fact]
    public async Task Handle_CredenciaisValidas_DeveRetornarSessaoEGravarRefreshToken()
    {
        var usuario = new UsuarioAutenticado(Guid.NewGuid(), "ze@teste.com", new[] { Papeis.Cliente });

        _identity
            .Setup(i => i.ValidarCredenciaisAsync("ze@teste.com", "Senha1234", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        _jwt.Setup(j => j.Gerar(usuario)).Returns(new TokenDto("token-falso", Agora.AddMinutes(15)));
        _refreshGen.Setup(g => g.Gerar(Agora))
            .Returns(new RefreshTokenGerado("refresh-claro", "hash-1", Agora.AddDays(7)));

        var resultado = await CriarHandler()
            .Handle(new LoginCommand("Ze@Teste.com", "Senha1234"), CancellationToken.None);

        resultado.AccessToken.Should().Be("token-falso");
        resultado.RefreshToken.Should().Be("refresh-claro");
        resultado.RefreshExpiraEm.Should().Be(Agora.AddDays(7));
        _refreshRepo.Verify(r => r.AdicionarAsync(
            It.Is<RefreshToken>(t => t.UsuarioId == usuario.Id && t.TokenHash == "hash-1"),
            It.IsAny<CancellationToken>()), Times.Once);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CredenciaisInvalidas_DeveLancarExcecaoSemGerarTokenNemSalvar()
    {
        _identity
            .Setup(i => i.ValidarCredenciaisAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UsuarioAutenticado?)null);

        var act = () => CriarHandler()
            .Handle(new LoginCommand("ze@teste.com", "errada"), CancellationToken.None);

        await act.Should().ThrowAsync<CredenciaisInvalidasException>();
        _jwt.Verify(j => j.Gerar(It.IsAny<UsuarioAutenticado>()), Times.Never);
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}