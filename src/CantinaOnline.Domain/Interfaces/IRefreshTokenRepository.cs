using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Domain.Interfaces;

public interface IRefreshTokenRepository
{
    Task AdicionarAsync(RefreshToken token, CancellationToken cancellationToken = default);
    Task<RefreshToken?> ObterPorHashAsync(string hash, CancellationToken cancellationToken = default);

    /// <summary>Revoga na hora todos os tokens ativos do usuário (não depende do SaveChanges).</summary>
    Task<int> RevogarTodosDoUsuarioAsync(Guid usuarioId, DateTime agora, CancellationToken cancellationToken = default);
}