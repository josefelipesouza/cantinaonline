using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Domain.Interfaces;

public interface ICategoriaRepository
{
    Task<bool> NomeExisteAsync(string nome, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Categoria categoria, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Categoria>> ListarAsync(CancellationToken cancellationToken = default);
    Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default);
}
