using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Application.Usuarios.Commands.AtualizarMeuEndereco;
using CantinaOnline.Application.Usuarios.Queries.ObterMeuPerfil;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Enums;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class MeuPerfilTests
{
    private readonly Mock<IUsuarioRepository> _usuarios = new();
    private readonly Mock<IUnitOfWork> _uow = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    private ObterMeuPerfilHandler HandlerObter() => new(_usuarios.Object, _currentUser.Object);

    private AtualizarMeuEnderecoHandler HandlerAtualizar() =>
        new(_usuarios.Object, _uow.Object, _currentUser.Object);

    private Usuario UsuarioLogado(Endereco? endereco = null)
    {
        var usuario = new Usuario("Maria", "maria@teste.com", TipoUsuario.Cliente, endereco);

        _currentUser.Setup(c => c.Id).Returns((Guid?)usuario.Id);
        _usuarios.Setup(r => r.ObterPorIdAsync(usuario.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(usuario);

        return usuario;
    }

    private void LogadoSemPerfil()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)Guid.NewGuid());
        _usuarios.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Usuario?)null);
    }

    // ---------- Obter ----------

    [Fact]
    public async Task Obter_SemEndereco_DeveRetornarPerfilComEnderecoNulo()
    {
        var usuario = UsuarioLogado();

        var perfil = await HandlerObter().Handle(new ObterMeuPerfilQuery(), CancellationToken.None);

        perfil.Id.Should().Be(usuario.Id);
        perfil.Email.Should().Be("maria@teste.com");
        perfil.Tipo.Should().Be("Cliente");
        perfil.Endereco.Should().BeNull();
    }

    [Fact]
    public async Task Obter_ComEndereco_DeveRetornarOEndereco()
    {
        UsuarioLogado(new Endereco("MG", "Passos", -20.72, -46.61));

        var perfil = await HandlerObter().Handle(new ObterMeuPerfilQuery(), CancellationToken.None);

        perfil.Endereco.Should().NotBeNull();
        perfil.Endereco!.Cidade.Should().Be("Passos");
        perfil.Endereco.Estado.Should().Be("MG");
    }

    [Fact]
    public async Task Obter_SemUsuarioLogado_DeveLancarForbidden()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)null);

        var act = () => HandlerObter().Handle(new ObterMeuPerfilQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task Obter_SemPerfil_DeveLancarNotFound()
    {
        LogadoSemPerfil();

        var act = () => HandlerObter().Handle(new ObterMeuPerfilQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ---------- Atualizar endereço ----------

    [Fact]
    public async Task Atualizar_Valido_DeveNormalizarEstadoEGravar()
    {
        var usuario = UsuarioLogado();

        var perfil = await HandlerAtualizar().Handle(
            new AtualizarMeuEnderecoCommand("mg", "  Passos ", -20.72, -46.61), CancellationToken.None);

        perfil.Endereco!.Estado.Should().Be("MG");
        perfil.Endereco.Cidade.Should().Be("Passos");
        usuario.Endereco!.Estado.Should().Be("MG");
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Atualizar_SemUsuarioLogado_DeveLancarForbiddenSemSalvar()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)null);

        var act = () => HandlerAtualizar().Handle(
            new AtualizarMeuEnderecoCommand("MG", "Passos", -20.72, -46.61), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Atualizar_SemPerfil_DeveLancarNotFoundSemSalvar()
    {
        LogadoSemPerfil();

        var act = () => HandlerAtualizar().Handle(
            new AtualizarMeuEnderecoCommand("MG", "Passos", -20.72, -46.61), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
        _uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- Validator ----------

    [Theory]
    [InlineData("", "Passos", -20.72, -46.61)]
    [InlineData("MGG", "Passos", -20.72, -46.61)]
    [InlineData("MG", "", -20.72, -46.61)]
    [InlineData("MG", "Passos", 91.0, -46.61)]
    [InlineData("MG", "Passos", -20.72, -181.0)]
    public void Validator_DadosInvalidos_DeveSerInvalido(string estado, string cidade, double lat, double lng)
    {
        var resultado = new AtualizarMeuEnderecoCommandValidator().Validate(
            new AtualizarMeuEnderecoCommand(estado, cidade, lat, lng));

        resultado.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validator_DadosValidos_DeveSerValido()
    {
        var resultado = new AtualizarMeuEnderecoCommandValidator().Validate(
            new AtualizarMeuEnderecoCommand("mg", "Passos", -20.72, -46.61));

        resultado.IsValid.Should().BeTrue();
    }
}