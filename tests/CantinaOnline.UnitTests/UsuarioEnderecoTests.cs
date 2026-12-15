using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Enums;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class UsuarioEnderecoTests
{
    [Fact]
    public void DefinirEndereco_DeveGuardarEMarcarAtualizado()
    {
        var usuario = new Usuario("Maria", "maria@teste.com", TipoUsuario.Cliente);
        usuario.Endereco.Should().BeNull();

        usuario.DefinirEndereco(new Endereco("MG", "Passos", -20.72, -46.61));

        usuario.Endereco.Should().NotBeNull();
        usuario.Endereco!.Cidade.Should().Be("Passos");
        usuario.AtualizadoEm.Should().NotBeNull();
    }

    [Fact]
    public void DefinirEndereco_Nulo_DeveLancarExcecao()
    {
        var usuario = new Usuario("Maria", "maria@teste.com", TipoUsuario.Cliente);

        var act = () => usuario.DefinirEndereco(null!);

        act.Should().Throw<ArgumentNullException>();
    }
}