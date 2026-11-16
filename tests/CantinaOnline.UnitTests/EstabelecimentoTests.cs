using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class EstabelecimentoTests
{
    private static Estabelecimento Criar() =>
        new(Guid.NewGuid(), "Cantina do Zé LTDA", "12.345.678/0001-90",
            new Endereco("MG", "Santa Rita do Sapucaí", -22.25, -45.70));

    [Fact]
    public void Criar_ComCnpjValido_DeveNormalizarApenasDigitos()
    {
        var e = Criar();
        e.Cnpj.Should().Be("12345678000190");
    }

    [Fact]
    public void Criar_ComCnpjInvalido_DeveLancarExcecao()
    {
        var act = () => new Estabelecimento(Guid.NewGuid(), "X", "123",
            new Endereco("MG", "Cidade", 0, 0));
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AdicionarProduto_ComPrecoZero_DeveLancarExcecao()
    {
        var e = Criar();
        var act = () => e.AdicionarProduto(Guid.NewGuid(), "Açaí", "500ml", 0m);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AdicionarProduto_Valido_DeveVincularAoEstabelecimento()
    {
        var e = Criar();
        var p = e.AdicionarProduto(Guid.NewGuid(), "Açaí", "500ml", 18.5m);

        p.EstabelecimentoId.Should().Be(e.Id);
        p.Disponivel.Should().BeTrue();
        e.Produtos.Should().ContainSingle();
    }
}