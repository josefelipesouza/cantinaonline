using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CantinaOnline.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _db;

    public RefreshTokenRepository(AppDbContext db) => _db = db;

    public async Task AdicionarAsync(RefreshToken token, CancellationToken cancellationToken = default)
        => await _db.RefreshTokens.AddAsync(token, cancellationToken);

    public Task<RefreshToken?> ObterPorHashAsync(string hash, CancellationToken cancellationToken = default)
        => _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

    public Task<int> RevogarTodosDoUsuarioAsync(
        Guid usuarioId, DateTime agora, CancellationToken cancellationToken = default)
        => _db.RefreshTokens
            .Where(t => t.UsuarioId == usuarioId && t.RevogadoEm == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.RevogadoEm, (DateTime?)agora)
                .SetProperty(t => t.AtualizadoEm, (DateTime?)agora), cancellationToken);
}