using CantinaOnline.Application.Estabelecimentos.Queries.ListarEstabelecimentos;
using CantinaOnline.Application.Estabelecimentos.Queries.ObterEstabelecimento;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class EstabelecimentoQueriesTests
{
    private readonly Mock<IEstabelecimentoRepository> _repo = new();

    private static Estabelecimento NovoEstabelecimento() =>
        new(Guid.NewGuid(), "Cantina do Zé", "12345678000195",
            new Endereco("SP", "Franca", -20.53, -47.40));

    [Fact]
    public async Task Obter_Inexistente_DeveLancarNotFound()
    {
        _repo.Setup(r => r.ObterPorIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Estabelecimento?)null);

        var act = () => new ObterEstabelecimentoHandler(_repo.Object)
            .Handle(new ObterEstabelecimentoQuery(Guid.NewGuid()), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Obter_Existente_DeveRetornarDto()
    {
        var estabelecimento = NovoEstabelecimento();
        _repo.Setup(r => r.ObterPorIdAsync(estabelecimento.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(estabelecimento);

        var dto = await new ObterEstabelecimentoHandler(_repo.Object)
            .Handle(new ObterEstabelecimentoQuery(estabelecimento.Id), CancellationToken.None);

        dto.Id.Should().Be(estabelecimento.Id);
        dto.Cidade.Should().Be("Franca");
    }

    [Fact]
    public async Task Listar_DeveRetornarPaginaComTotal()
    {
        var estabelecimento = NovoEstabelecimento();
        _repo.Setup(r => r.ListarAsync(2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(((IReadOnlyList<Estabelecimento>)new List<Estabelecimento> { estabelecimento }, 25));

        var resultado = await new ListarEstabelecimentosHandler(_repo.Object)
            .Handle(new ListarEstabelecimentosQuery(2, 10), CancellationToken.None);

        resultado.Pagina.Should().Be(2);
        resultado.TamanhoPagina.Should().Be(10);
        resultado.Total.Should().Be(25);
        resultado.Itens.Should().ContainSingle();
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 51)]
    public void ListarValidator_Invalido_DeveSerInvalido(int pagina, int tamanho)
    {
        var resultado = new ListarEstabelecimentosQueryValidator()
            .Validate(new ListarEstabelecimentosQuery(pagina, tamanho));

        resultado.IsValid.Should().BeFalse();
    }
}