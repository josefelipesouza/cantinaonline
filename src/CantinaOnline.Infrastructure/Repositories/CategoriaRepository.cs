using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CantinaOnline.Infrastructure.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _db;

    public CategoriaRepository(AppDbContext db) => _db = db;

    public Task<bool> NomeExisteAsync(string nome, CancellationToken cancellationToken = default)
    {
        var normalizado = nome.Trim().ToLower();
        return _db.Categorias.AnyAsync(c => c.Nome.ToLower() == normalizado, cancellationToken);
    }

    public async Task AdicionarAsync(Categoria categoria, CancellationToken cancellationToken = default)
        => await _db.Categorias.AddAsync(categoria, cancellationToken);

    public async Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken cancellationToken = default)
        => await _db.Categorias.AsNoTracking().OrderBy(c => c.Nome).ToListAsync(cancellationToken);

    public Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default)
        => _db.Categorias.AnyAsync(c => c.Id == id, cancellationToken);    
}
