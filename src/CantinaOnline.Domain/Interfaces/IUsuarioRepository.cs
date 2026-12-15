using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<bool> EmailExisteAsync(string email, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Usuario usuario, CancellationToken cancellationToken = default);
    Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
}