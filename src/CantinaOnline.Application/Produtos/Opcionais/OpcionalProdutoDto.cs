namespace CantinaOnline.Application.Produtos.Opcionais;

public record OpcionalProdutoDto(Guid Id, Guid ProdutoId, string Nome, bool Gratis, decimal Valor);