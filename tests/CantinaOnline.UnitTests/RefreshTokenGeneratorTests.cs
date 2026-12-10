using CantinaOnline.Infrastructure.Identity;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class RefreshTokenGeneratorTests
{
    private static readonly DateTime Agora = new(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);

    private static RefreshTokenGenerator CriarGerador()
        => new(new JwtOptions("CantinaOnline", "CantinaOnline.Clientes", new string('k', 64), 15, 7));

    [Fact]
    public void Gerar_DeveCriarTokenComHashCoerenteEValidade()
    {
        var gerado = CriarGerador().Gerar(Agora);

        gerado.Token.Should().NotBeNullOrWhiteSpace();
        gerado.Hash.Should().HaveLength(64);
        gerado.Hash.Should().Be(CriarGerador().CalcularHash(gerado.Token));
        gerado.Hash.Should().NotBe(gerado.Token);
        gerado.ExpiraEm.Should().Be(Agora.AddDays(7));
    }

    [Fact]
    public void Gerar_DuasChamadas_DevemProduzirTokensDiferentes()
    {
        var gerador = CriarGerador();

        gerador.Gerar(Agora).Token.Should().NotBe(gerador.Gerar(Agora).Token);
    }

    [Fact]
    public void CalcularHash_MesmaEntrada_DeveProduzirMesmoHash()
    {
        var gerador = CriarGerador();

        gerador.CalcularHash("abc").Should().Be(gerador.CalcularHash("abc"));
        gerador.CalcularHash("abc").Should().NotBe(gerador.CalcularHash("abd"));
    }
}