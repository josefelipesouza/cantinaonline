namespace CantinaOnline.Application.Produtos;

public record ProdutoDto(
    Guid Id,
    Guid EstabelecimentoId,
    Guid CategoriaId,
    string Nome,
    string Descricao,
    decimal Preco,
    bool Disponivel);