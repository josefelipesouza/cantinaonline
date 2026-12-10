namespace CantinaOnline.Application.Auth;

/// <summary>Token em texto puro (vai para o cliente) e o hash (vai para o banco).</summary>
public record RefreshTokenGerado(string Token, string Hash, DateTime ExpiraEm);