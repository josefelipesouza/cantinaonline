namespace CantinaOnline.Application.Auth;

public record ResultadoRegistro(bool Sucesso, IReadOnlyList<string> Erros)
{
    public static ResultadoRegistro Ok() => new(true, Array.Empty<string>());

    public static ResultadoRegistro Falha(IEnumerable<string> erros) => new(false, erros.ToList());
}