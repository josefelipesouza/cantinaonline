using System.Text.Json;
using CantinaOnline.Domain.Carrinhos;
using CantinaOnline.Domain.Interfaces;
using StackExchange.Redis;

namespace CantinaOnline.Infrastructure.Repositories;

public class CarrinhoRepository : ICarrinhoRepository
{
    private static readonly TimeSpan Validade = TimeSpan.FromDays(7);

    private readonly IConnectionMultiplexer _redis;

    public CarrinhoRepository(IConnectionMultiplexer redis) => _redis = redis;

    public async Task<Carrinho> ObterAsync(Guid clienteId, CancellationToken cancellationToken = default)
    {
        var json = await _redis.GetDatabase().StringGetAsync(Chave(clienteId)).WaitAsync(cancellationToken);

        if (json.IsNullOrEmpty)
            return new Carrinho(clienteId);

        try
        {
            var snapshot = JsonSerializer.Deserialize<CarrinhoSnapshot>(json.ToString());
            if (snapshot is null)
                return new Carrinho(clienteId);

            var itens = (snapshot.Itens ?? new List<ItemSnapshot>()).Select(i =>
                CarrinhoItem.Restaurar(
                    i.Id, i.ProdutoId, i.OpcionaisIds ?? new List<Guid>(), i.Quantidade));

            return Carrinho.Restaurar(clienteId, snapshot.EstabelecimentoId, itens);
        }
        catch (JsonException)
        {
            // Dado corrompido: recomeça com um carrinho vazio em vez de travar o cliente
            return new Carrinho(clienteId);
        }
    }

    public async Task SalvarAsync(Carrinho carrinho, CancellationToken cancellationToken = default)
    {
        var db = _redis.GetDatabase();
        var chave = Chave(carrinho.ClienteId);

        if (carrinho.Vazio)
        {
            await db.KeyDeleteAsync(chave).WaitAsync(cancellationToken);
            return;
        }

        var snapshot = new CarrinhoSnapshot(
            carrinho.ClienteId,
            carrinho.EstabelecimentoId,
            carrinho.Itens
                .Select(i => new ItemSnapshot(i.Id, i.ProdutoId, i.OpcionaisIds.ToList(), i.Quantidade))
                .ToList());

        await db.StringSetAsync(chave, JsonSerializer.Serialize(snapshot), Validade)
            .WaitAsync(cancellationToken);
    }

    public async Task RemoverAsync(Guid clienteId, CancellationToken cancellationToken = default)
        => await _redis.GetDatabase().KeyDeleteAsync(Chave(clienteId)).WaitAsync(cancellationToken);

    private static string Chave(Guid clienteId) => $"carrinho:{clienteId}";
}

// Formato gravado no Redis (separado do modelo de domínio, que não tem setters públicos)
internal sealed record CarrinhoSnapshot(Guid ClienteId, Guid? EstabelecimentoId, List<ItemSnapshot> Itens);

internal sealed record ItemSnapshot(Guid Id, Guid ProdutoId, List<Guid> OpcionaisIds, int Quantidade);