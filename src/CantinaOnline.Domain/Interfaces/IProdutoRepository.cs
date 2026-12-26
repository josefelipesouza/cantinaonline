using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Domain.Interfaces;

public interface IProdutoRepository
{
    Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default);
    Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Produto?> ObterComOpcionaisAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Produto> Itens, int Total)> ListarPorEstabelecimentoAsync(
        Guid estabelecimentoId, Guid? categoriaId, int pagina, int tamanhoPagina,
        CancellationToken cancellationToken = default);

    Task AdicionarOpcionalAsync(OpcionalProduto opcional, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Produto>> ListarPorIdsComOpcionaisAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default);
    
    void RemoverOpcional(OpcionalProduto opcional);
}