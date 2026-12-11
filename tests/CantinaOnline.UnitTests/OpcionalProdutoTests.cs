using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class OpcionalProdutoTests
{
    private static Produto NovoProduto()
    {
        var estabelecimento = new Estabelecimento(
            Guid.NewGuid(), "Cantina do Zé", "12345678000195", new Endereco("SP", "Franca", -20.53, -47.40));

        return estabelecimento.AdicionarProduto(Guid.NewGuid(), "Açaí 500ml", "Com granola", 22.50m);
    }

    [Fact]
    public void AdicionarOpcional_Gratis_DeveVincularAoProduto()
    {
        var produto = NovoProduto();

        var opcional = produto.AdicionarOpcional("  Granola  ", true, 0);

        opcional.Nome.Should().Be("Granola");
        opcional.Gratis.Should().BeTrue();
        opcional.Valor.Should().Be(0);
        opcional.ProdutoId.Should().Be(produto.Id);
        produto.Opcionais.Should().ContainSingle();
    }

    [Fact]
    public void AdicionarOpcional_Pago_DeveGuardarOValor()
    {
        var opcional = NovoProduto().AdicionarOpcional("Leite condensado", false, 3.50m);

        opcional.Gratis.Should().BeFalse();
        opcional.Valor.Should().Be(3.50m);
    }

    [Fact]
    public void AdicionarOpcional_GratisComValor_DeveLancarExcecao()
    {
        var act = () => NovoProduto().AdicionarOpcional("Granola", true, 2m);

        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AdicionarOpcional_PagoSemValorPositivo_DeveLancarExcecao(double valor)
    {
        var act = () => NovoProduto().AdicionarOpcional("Leite condensado", false, (decimal)valor);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AdicionarOpcional_NomeVazio_DeveLancarExcecao()
    {
        var act = () => NovoProduto().AdicionarOpcional("   ", true, 0);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Atualizar_DeveAlterarOsCampos()
    {
        var opcional = NovoProduto().AdicionarOpcional("Granola", true, 0);

        opcional.Atualizar("Granola crocante", false, 2.50m);

        opcional.Nome.Should().Be("Granola crocante");
        opcional.Gratis.Should().BeFalse();
        opcional.Valor.Should().Be(2.50m);
        opcional.AtualizadoEm.Should().NotBeNull();
    }

    [Fact]
    public void TemOpcionalComNome_DeveIgnorarMaiusculasEEspacos()
    {
        var produto = NovoProduto();
        produto.AdicionarOpcional("Granola", true, 0);

        produto.TemOpcionalComNome("  GRANOLA ").Should().BeTrue();
        produto.TemOpcionalComNome("Banana").Should().BeFalse();
    }

    [Fact]
    public void TemOpcionalComNome_IgnorandoOProprioId_DeveRetornarFalse()
    {
        var produto = NovoProduto();
        var opcional = produto.AdicionarOpcional("Granola", true, 0);

        produto.TemOpcionalComNome("Granola", ignorarId: opcional.Id).Should().BeFalse();
    }

    [Fact]
    public void RemoverOpcional_DeveTirarDaLista()
    {
        var produto = NovoProduto();
        var opcional = produto.AdicionarOpcional("Granola", true, 0);

        produto.RemoverOpcional(opcional);

        produto.Opcionais.Should().BeEmpty();
    }
}