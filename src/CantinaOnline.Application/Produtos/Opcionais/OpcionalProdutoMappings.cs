using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Application.Produtos.Opcionais;

public static class OpcionalProdutoMappings
{
    public static OpcionalProdutoDto ToDto(this OpcionalProduto o)
        => new(o.Id, o.ProdutoId, o.Nome, o.Gratis, o.Valor);
}