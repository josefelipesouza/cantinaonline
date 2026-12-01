using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace CantinaOnline.Infrastructure.Identity;

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly JwtOptions _options;

    public JwtTokenGenerator(JwtOptions options) => _options = options;

    public TokenDto Gerar(UsuarioAutenticado usuario)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Um claim "role" para cada papel do usuário
        claims.AddRange(usuario.Papeis.Select(papel => new Claim("role", papel)));

        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var expiraEm = DateTime.UtcNow.AddMinutes(_options.ExpiraEmMinutos);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiraEm,
            signingCredentials: credenciais);

        return new TokenDto(new JwtSecurityTokenHandler().WriteToken(token), expiraEm);
    }
}