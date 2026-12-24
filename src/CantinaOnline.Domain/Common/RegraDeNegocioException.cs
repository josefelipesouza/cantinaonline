namespace CantinaOnline.Domain.Common;

/// <summary>
/// Violação de regra de negócio por estado inválido (ex.: misturar lojas no carrinho).
/// A API devolve 409. Já os argumentos inválidos continuam sendo ArgumentException (400).
/// </summary>
public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string message) : base(message) { }
}