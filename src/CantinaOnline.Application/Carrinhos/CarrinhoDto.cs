namespace CantinaOnline.Application.Carrinhos;

public record CarrinhoOpcionalDto(Guid Id, string Nome, decimal Valor);

public record CarrinhoItemDto(
    Guid Id,
    Guid ProdutoId,
    string Nome,
    decimal PrecoUnitario,
    int Quantidade,
    IReadOnlyList<CarrinhoOpcionalDto> Opcionais,
    decimal Subtotal,
    bool Disponivel);

public record CarrinhoDto(
    Guid? EstabelecimentoId,
    string? EstabelecimentoNome,
    IReadOnlyList<CarrinhoItemDto> Itens,
    decimal Total,
    bool PodeFinalizar);