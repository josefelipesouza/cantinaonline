using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Auth.Commands.Login;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class LoginTests
{
    private readonly Mock<IIdentityService> _identity = new();
    private readonly Mock<IJwtTokenGenerator> _jwt = new();

    private LoginHandler CriarHandler() => new(_identity.Object, _jwt.Object);

    [Fact]
    public async Task Handle_CredenciaisValidas_DeveRetornarToken()
    {
        var usuario = new UsuarioAutenticado(Guid.NewGuid(), "ze@teste.com", new[] { Papeis.Cliente });
        var token = new TokenDto("token-falso", DateTime.UtcNow.AddHours(1));

        _identity
            .Setup(i => i.ValidarCredenciaisAsync("ze@teste.com", "Senha1234", It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);
        _jwt.Setup(j => j.Gerar(usuario)).Returns(token);

        var resultado = await CriarHandler()
            .Handle(new LoginCommand("Ze@Teste.com", "Senha1234"), CancellationToken.None);

        resultado.Should().Be(token);
    }

    [Fact]
    public async Task Handle_CredenciaisInvalidas_DeveLancarExcecaoSemGerarToken()
    {
        _identity
            .Setup(i => i.ValidarCredenciaisAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((UsuarioAutenticado?)null);

        var act = () => CriarHandler()
            .Handle(new LoginCommand("ze@teste.com", "errada"), CancellationToken.None);

        await act.Should().ThrowAsync<CredenciaisInvalidasException>();
        _jwt.Verify(j => j.Gerar(It.IsAny<UsuarioAutenticado>()), Times.Never);
    }
}