using System.Security.Cryptography;
using System.Text;
using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace CantinaOnline.Infrastructure.Identity;

public class RefreshTokenGenerator : IRefreshTokenGenerator
{
    private readonly JwtOptions _options;

    public RefreshTokenGenerator(JwtOptions options) => _options = options;

    public RefreshTokenGerado Gerar(DateTime agora)
    {
        var token = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));

        return new RefreshTokenGerado(token, CalcularHash(token), agora.AddDays(_options.RefreshExpiraEmDias));
    }

    public string CalcularHash(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
}