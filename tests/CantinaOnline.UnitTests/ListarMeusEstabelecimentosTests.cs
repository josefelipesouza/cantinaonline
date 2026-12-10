using CantinaOnline.Application.Estabelecimentos.Queries.ListarMeusEstabelecimentos;
using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace CantinaOnline.UnitTests;

public class ListarMeusEstabelecimentosTests
{
    private readonly Mock<IEstabelecimentoRepository> _repo = new();
    private readonly Mock<ICurrentUser> _currentUser = new();

    private ListarMeusEstabelecimentosHandler CriarHandler() => new(_repo.Object, _currentUser.Object);

    [Fact]
    public async Task Handle_DeveListarSomenteOsDoUsuarioLogado()
    {
        var logado = Guid.NewGuid();
        var estabelecimento = new Estabelecimento(
            logado, "Cantina do Zé", "12345678000195", new Endereco("SP", "Franca", -20.53, -47.40));

        _currentUser.Setup(c => c.Id).Returns((Guid?)logado);
        _repo.Setup(r => r.ListarPorDonoAsync(logado, It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Estabelecimento>)new List<Estabelecimento> { estabelecimento });

        var resultado = await CriarHandler().Handle(new ListarMeusEstabelecimentosQuery(), CancellationToken.None);

        resultado.Should().ContainSingle().Which.Id.Should().Be(estabelecimento.Id);
        _repo.Verify(r => r.ListarPorDonoAsync(logado, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_SemUsuarioLogado_DeveLancarForbiddenSemConsultar()
    {
        _currentUser.Setup(c => c.Id).Returns((Guid?)null);

        var act = () => CriarHandler().Handle(new ListarMeusEstabelecimentosQuery(), CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenException>();
        _repo.Verify(r => r.ListarPorDonoAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}