using CantinaOnline.Application.Auth;

namespace CantinaOnline.Application.Interfaces;

public interface IRefreshTokenGenerator
{
    RefreshTokenGerado Gerar(DateTime agora);
    string CalcularHash(string token);
}