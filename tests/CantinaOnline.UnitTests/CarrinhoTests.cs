using CantinaOnline.Domain.Carrinhos;
using CantinaOnline.Domain.Common;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class CarrinhoTests
{
    private static readonly Guid Estabelecimento = Guid.NewGuid();
    private static readonly Guid Granola = Guid.NewGuid();
    private static readonly Guid Leite = Guid.NewGuid();

    private static Carrinho NovoCarrinho() => new(Guid.NewGuid());

    // ---------- Adicionar ----------

    [Fact]
    public void AdicionarItem_Primeiro_DeveDefinirEstabelecimentoEItem()
    {
        var carrinho = NovoCarrinho();
        var produto = Guid.NewGuid();

        var item = carrinho.AdicionarItem(Estabelecimento, produto, new[] { Granola }, 2);

        carrinho.EstabelecimentoId.Should().Be(Estabelecimento);
        carrinho.Vazio.Should().BeFalse();
        carrinho.Itens.Should().ContainSingle();
        item.ProdutoId.Should().Be(produto);
        item.Quantidade.Should().Be(2);
        item.OpcionaisIds.Should().Equal(Granola);
    }

    [Fact]
    public void AdicionarItem_MesmoProdutoEMesmosOpcionais_DeveSomarIgnorandoAOrdem()
    {
        var carrinho = NovoCarrinho();
        var produto = Guid.NewGuid();

        carrinho.AdicionarItem(Estabelecimento, produto, new[] { Granola, Leite }, 1);
        var item = carrinho.AdicionarItem(Estabelecimento, produto, new[] { Leite, Granola }, 2);

        carrinho.Itens.Should().ContainSingle();
        item.Quantidade.Should().Be(3);
    }

    [Fact]
    public void AdicionarItem_MesmoProdutoComOpcionaisDiferentes_DeveCriarLinhaSeparada()
    {
        var carrinho = NovoCarrinho();
        var produto = Guid.NewGuid();

        carrinho.AdicionarItem(Estabelecimento, produto, Array.Empty<Guid>(), 1);
        carrinho.AdicionarItem(Estabelecimento, produto, new[] { Granola }, 1);

        carrinho.Itens.Should().HaveCount(2);
    }

    [Fact]
    public void AdicionarItem_OpcionaisRepetidos_DeveIgnorarDuplicatas()
    {
        var item = NovoCarrinho().AdicionarItem(
            Estabelecimento, Guid.NewGuid(), new[] { Granola, Granola }, 1);

        item.OpcionaisIds.Should().Equal(Granola);
    }

    [Fact]
    public void AdicionarItem_OutroEstabelecimento_DeveLancarRegraDeNegocio()
    {
        var carrinho = NovoCarrinho();
        carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 1);

        var act = () => carrinho.AdicionarItem(Guid.NewGuid(), Guid.NewGuid(), Array.Empty<Guid>(), 1);

        act.Should().Throw<RegraDeNegocioException>();
        carrinho.Itens.Should().ContainSingle();
    }

    [Fact]
    public void AdicionarItem_SomaAcimaDoLimite_DeveLancarRegraDeNegocioSemAlterar()
    {
        var carrinho = NovoCarrinho();
        var produto = Guid.NewGuid();
        var item = carrinho.AdicionarItem(Estabelecimento, produto, Array.Empty<Guid>(), 15);

        var act = () => carrinho.AdicionarItem(Estabelecimento, produto, Array.Empty<Guid>(), 6);

        act.Should().Throw<RegraDeNegocioException>();
        item.Quantidade.Should().Be(15);
    }

    [Fact]
    public void AdicionarItem_AcimaDoLimiteDeLinhas_DeveLancarRegraDeNegocio()
    {
        var carrinho = NovoCarrinho();
        for (var i = 0; i < Carrinho.MaxItens; i++)
            carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 1);

        var act = () => carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 1);

        act.Should().Throw<RegraDeNegocioException>();
        carrinho.Itens.Should().HaveCount(Carrinho.MaxItens);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(Carrinho.MaxQuantidadePorItem + 1)]
    public void AdicionarItem_QuantidadeInvalida_DeveLancarArgumentException(int quantidade)
    {
        var act = () => NovoCarrinho().AdicionarItem(
            Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), quantidade);

        act.Should().Throw<ArgumentException>();
    }

    // ---------- Alterar, remover e limpar ----------

    [Fact]
    public void AlterarQuantidade_DeveAtualizarOItem()
    {
        var carrinho = NovoCarrinho();
        var item = carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 1);

        carrinho.AlterarQuantidade(item.Id, 5);

        item.Quantidade.Should().Be(5);
    }

    [Fact]
    public void AlterarQuantidade_ItemInexistente_DeveLancarArgumentException()
    {
        var act = () => NovoCarrinho().AlterarQuantidade(Guid.NewGuid(), 2);

        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(Carrinho.MaxQuantidadePorItem + 1)]
    public void AlterarQuantidade_Invalida_DeveLancarArgumentException(int quantidade)
    {
        var carrinho = NovoCarrinho();
        var item = carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 3);

        var act = () => carrinho.AlterarQuantidade(item.Id, quantidade);

        act.Should().Throw<ArgumentException>();
        item.Quantidade.Should().Be(3);
    }

    [Fact]
    public void RemoverItem_Ultimo_DeveEsvaziarELiberarOEstabelecimento()
    {
        var carrinho = NovoCarrinho();
        var item = carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 1);

        carrinho.RemoverItem(item.Id);

        carrinho.Vazio.Should().BeTrue();
        carrinho.EstabelecimentoId.Should().BeNull();
    }

    [Fact]
    public void RemoverItem_ComOutrosItens_DeveManterOEstabelecimento()
    {
        var carrinho = NovoCarrinho();
        var primeiro = carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 1);
        carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 1);

        carrinho.RemoverItem(primeiro.Id);

        carrinho.Itens.Should().ContainSingle();
        carrinho.EstabelecimentoId.Should().Be(Estabelecimento);
    }

    [Fact]
    public void Limpar_DeveEsvaziarELiberarOEstabelecimento()
    {
        var carrinho = NovoCarrinho();
        carrinho.AdicionarItem(Estabelecimento, Guid.NewGuid(), Array.Empty<Guid>(), 2);

        carrinho.Limpar();

        carrinho.Vazio.Should().BeTrue();
        carrinho.EstabelecimentoId.Should().BeNull();
    }

    [Fact]
    public void ObterItem_Inexistente_DeveRetornarNulo()
        => NovoCarrinho().ObterItem(Guid.NewGuid()).Should().BeNull();

    // ---------- Construção e restauração ----------

    [Fact]
    public void Construtor_ClienteVazio_DeveLancarArgumentException()
    {
        var act = () => new Carrinho(Guid.Empty);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Restaurar_DeveReconstruirComOsMesmosIdsEQuantidades()
    {
        var clienteId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        var item = CarrinhoItem.Restaurar(itemId, Guid.NewGuid(), new[] { Leite, Granola }, 4);

        var carrinho = Carrinho.Restaurar(clienteId, Estabelecimento, new[] { item });

        carrinho.ClienteId.Should().Be(clienteId);
        carrinho.EstabelecimentoId.Should().Be(Estabelecimento);
        carrinho.ObterItem(itemId)!.Quantidade.Should().Be(4);
    }
}