using CantinaOnline.Domain.Carrinhos;

namespace CantinaOnline.Domain.Interfaces;

public interface ICarrinhoRepository
{
    /// <summary>Devolve o carrinho do cliente, ou um carrinho vazio se ainda não existir.</summary>
    Task<Carrinho> ObterAsync(Guid clienteId, CancellationToken cancellationToken = default);

    /// <summary>Grava o carrinho e renova a validade. Carrinho vazio apaga a chave.</summary>
    Task SalvarAsync(Carrinho carrinho, CancellationToken cancellationToken = default);

    Task RemoverAsync(Guid clienteId, CancellationToken cancellationToken = default);
}