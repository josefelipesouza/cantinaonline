using CantinaOnline.Domain.Entities;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class RefreshTokenEntidadeTests
{
    private static readonly DateTime Agora = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

    private static RefreshToken Novo() => new(Guid.NewGuid(), "hash", Agora.AddDays(7));

    [Fact]
    public void EstaAtivo_RecemCriado_DeveSerTrue()
        => Novo().EstaAtivo(Agora).Should().BeTrue();

    [Fact]
    public void Expirado_NoInstanteDeExpiracao_DeveSerTrue()
    {
        var token = Novo();

        token.Expirado(Agora.AddDays(7)).Should().BeTrue();
        token.EstaAtivo(Agora.AddDays(7)).Should().BeFalse();
    }

    [Fact]
    public void Revogar_DeveMarcarRevogadoEGuardarSubstituto()
    {
        var token = Novo();

        token.Revogar(Agora, "hash-novo");

        token.Revogado.Should().BeTrue();
        token.RevogadoEm.Should().Be(Agora);
        token.SubstituidoPorHash.Should().Be("hash-novo");
        token.EstaAtivo(Agora).Should().BeFalse();
    }

    [Fact]
    public void Revogar_JaRevogado_NaoDeveSobrescrever()
    {
        var token = Novo();
        token.Revogar(Agora, "primeiro");

        token.Revogar(Agora.AddHours(1), "segundo");

        token.RevogadoEm.Should().Be(Agora);
        token.SubstituidoPorHash.Should().Be("primeiro");
    }

    [Fact]
    public void Construtor_UsuarioVazio_DeveLancarExcecao()
    {
        var act = () => new RefreshToken(Guid.Empty, "hash", Agora.AddDays(7));

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Construtor_HashVazio_DeveLancarExcecao()
    {
        var act = () => new RefreshToken(Guid.NewGuid(), "", Agora.AddDays(7));

        act.Should().Throw<ArgumentException>();
    }
}