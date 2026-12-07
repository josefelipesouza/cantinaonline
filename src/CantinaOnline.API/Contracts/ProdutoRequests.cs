namespace CantinaOnline.API.Contracts;

public record AdicionarProdutoRequest(Guid CategoriaId, string Nome, string? Descricao, decimal Preco);

public record AtualizarProdutoRequest(Guid CategoriaId, string Nome, string? Descricao, decimal Preco);

public record AlterarDisponibilidadeRequest(bool Disponivel);