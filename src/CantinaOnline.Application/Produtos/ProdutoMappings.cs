using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Application.Produtos;

public static class ProdutoMappings
{
    public static ProdutoDto ToDto(this Produto p) => new(
        p.Id,
        p.EstabelecimentoId,
        p.CategoriaId,
        p.Nome,
        p.Descricao,
        p.Preco,
        p.Disponivel);
}