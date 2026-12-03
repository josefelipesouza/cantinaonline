namespace CantinaOnline.Application.Common;

public record PagedResult<T>(IReadOnlyList<T> Itens, int Pagina, int TamanhoPagina, int Total);