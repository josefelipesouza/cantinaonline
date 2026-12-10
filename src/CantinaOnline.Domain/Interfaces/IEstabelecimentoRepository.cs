using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Domain.Interfaces;

public interface IEstabelecimentoRepository
{
    Task<bool> CnpjExisteAsync(string cnpj, CancellationToken cancellationToken = default);
    Task AdicionarAsync(Estabelecimento estabelecimento, CancellationToken cancellationToken = default);
    Task<Estabelecimento?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Estabelecimento> Itens, int Total)> ListarAsync(
        int pagina, int tamanhoPagina, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Estabelecimento>> ListarPorDonoAsync(
        Guid idAdmin, CancellationToken cancellationToken = default);    
}