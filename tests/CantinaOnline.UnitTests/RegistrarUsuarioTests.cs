using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Auth.Commands.RegistrarUsuario;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Enums;
using CantinaOnline.Domain.Interfaces;
using FluentAssertions;
using FluentValidation;
using Moq;

namespace CantinaOnline.UnitTests;

public class RegistrarUsuarioTests
{
    private readonly Mock<IUsuarioRepository> _usuarios = new();
    private readonly Mock<IIdentityService> _identity = new();

    private RegistrarUsuarioHandler CriarHandler() => new(_usuarios.Object, _identity.Object);

    private void IdentityRetorna(ResultadoRegistro resultado) =>
        _identity
            .Setup(i => i.RegistrarAsync(
                It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(resultado);

    [Fact]
    public async Task Handle_Comerciante_DeveRegistrarComPapelEEmailNormalizado()
    {
        _usuarios
            .Setup(u => u.EmailExisteAsync("ze@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        IdentityRetorna(ResultadoRegistro.Ok());

        var comando = new RegistrarUsuarioCommand("Zé", "Ze@Teste.com", "Senha1234", TipoUsuario.Comerciante);

        var resultado = await CriarHandler().Handle(comando, CancellationToken.None);

        resultado.Email.Should().Be("ze@teste.com");
        resultado.Tipo.Should().Be("Comerciante");
        _usuarios.Verify(u => u.AdicionarAsync(It.IsAny<Usuario>(), It.IsAny<CancellationToken>()), Times.Once);
        _identity.Verify(i => i.RegistrarAsync(
            resultado.Id, "ze@teste.com", "Senha1234", Papeis.Comerciante,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EmailJaExiste_DeveLancarConflictExceptionSemChamarIdentity()
    {
        _usuarios
            .Setup(u => u.EmailExisteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var comando = new RegistrarUsuarioCommand("Zé", "ze@teste.com", "Senha1234", TipoUsuario.Cliente);

        var act = () => CriarHandler().Handle(comando, CancellationToken.None);

        await act.Should().ThrowAsync<ConflictException>();
        _identity.Verify(i => i.RegistrarAsync(
            It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_IdentityFalha_DeveLancarValidationException()
    {
        _usuarios
            .Setup(u => u.EmailExisteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        IdentityRetorna(ResultadoRegistro.Falha(new[] { "A senha precisa de um dígito." }));

        var comando = new RegistrarUsuarioCommand("Zé", "ze@teste.com", "senhasenha", TipoUsuario.Cliente);

        var act = () => CriarHandler().Handle(comando, CancellationToken.None);

        await act.Should().ThrowAsync<ValidationException>();
    }

    [Theory]
    [InlineData("", "ze@teste.com", "Senha1234")]
    [InlineData("Zé", "email-invalido", "Senha1234")]
    [InlineData("Zé", "ze@teste.com", "curta")]
    public void Validator_DadosInvalidos_DeveSerInvalido(string nome, string email, string senha)
    {
        var validator = new RegistrarUsuarioCommandValidator();

        var resultado = validator.Validate(
            new RegistrarUsuarioCommand(nome, email, senha, TipoUsuario.Cliente));

        resultado.IsValid.Should().BeFalse();
    }
}