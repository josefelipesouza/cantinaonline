namespace CantinaOnline.Application.Exceptions;

public class RefreshTokenInvalidoException : Exception
{
    public RefreshTokenInvalidoException()
        : base("Sessão inválida ou expirada. Faça login novamente.") { }
}