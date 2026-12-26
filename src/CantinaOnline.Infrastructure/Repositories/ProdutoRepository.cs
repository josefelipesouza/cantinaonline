using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CantinaOnline.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _db;

    public ProdutoRepository(AppDbContext db) => _db = db;

    public async Task AdicionarAsync(Produto produto, CancellationToken cancellationToken = default)
        => await _db.Produtos.AddAsync(produto, cancellationToken);

    public Task<Produto?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Produtos.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<(IReadOnlyList<Produto> Itens, int Total)> ListarPorEstabelecimentoAsync(
        Guid estabelecimentoId, Guid? categoriaId, int pagina, int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        var consulta = _db.Produtos
            .AsNoTracking()
            .Where(p => p.EstabelecimentoId == estabelecimentoId);

        if (categoriaId.HasValue)
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);

        var total = await consulta.CountAsync(cancellationToken);

        var itens = await consulta
            .OrderBy(p => p.Nome)
            .ThenBy(p => p.Id)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);

        return (itens, total);
    }

    public Task<Produto?> ObterComOpcionaisAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Produtos
            .Include(p => p.Opcionais)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task AdicionarOpcionalAsync(OpcionalProduto opcional, CancellationToken cancellationToken = default)
        => await _db.OpcionaisProduto.AddAsync(opcional, cancellationToken);

    public async Task<IReadOnlyList<Produto>> ListarPorIdsComOpcionaisAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken = default)
        => await _db.Produtos
            .AsNoTracking()
            .Include(p => p.Opcionais)
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(cancellationToken);    

    public void RemoverOpcional(OpcionalProduto opcional)
        => _db.OpcionaisProduto.Remove(opcional);
}