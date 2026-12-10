using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CantinaOnline.Infrastructure.Repositories;

public class EstabelecimentoRepository : IEstabelecimentoRepository
{
    private readonly AppDbContext _db;

    public EstabelecimentoRepository(AppDbContext db) => _db = db;

    public Task<bool> CnpjExisteAsync(string cnpj, CancellationToken cancellationToken = default)
        => _db.Estabelecimentos.AnyAsync(e => e.Cnpj == cnpj, cancellationToken);

    public async Task AdicionarAsync(Estabelecimento estabelecimento, CancellationToken cancellationToken = default)
        => await _db.Estabelecimentos.AddAsync(estabelecimento, cancellationToken);

    public Task<Estabelecimento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Estabelecimentos.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<(IReadOnlyList<Estabelecimento> Itens, int Total)> ListarAsync(
        int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var consulta = _db.Estabelecimentos.AsNoTracking();

        var total = await consulta.CountAsync(cancellationToken);

        var itens = await consulta
            .OrderBy(e => e.RazaoSocial)
            .ThenBy(e => e.Id)                       // desempate: paginação estável
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);

        return (itens, total);
    }

    public async Task<IReadOnlyList<Estabelecimento>> ListarPorDonoAsync(
        Guid idAdmin, CancellationToken cancellationToken = default)
        => await _db.Estabelecimentos
            .AsNoTracking()
            .Where(e => e.IdAdmin == idAdmin)
            .OrderBy(e => e.RazaoSocial)
            .ThenBy(e => e.Id)
            .ToListAsync(cancellationToken);
}