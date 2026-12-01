using System.IdentityModel.Tokens.Jwt;
using System.Text;
using CantinaOnline.Application.Auth;
using CantinaOnline.Infrastructure.Identity;
using FluentAssertions;
using Microsoft.IdentityModel.Tokens;

namespace CantinaOnline.UnitTests;

public class JwtTokenGeneratorTests
{
    private static JwtOptions Opcoes =>
        new("CantinaOnline", "CantinaOnline.Clientes", new string('k', 64), 60);

    private static UsuarioAutenticado NovoUsuario() =>
        new(Guid.NewGuid(), "admin@teste.com", new[] { Papeis.Admin, Papeis.Comerciante });

    [Fact]
    public void Gerar_DeveIncluirSubEmissorEPapeis()
    {
        var usuario = NovoUsuario();

        var token = new JwtTokenGenerator(Opcoes).Gerar(usuario);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token.AccessToken);
        jwt.Subject.Should().Be(usuario.Id.ToString());
        jwt.Issuer.Should().Be("CantinaOnline");
        jwt.Claims.Where(c => c.Type == "role").Select(c => c.Value)
            .Should().BeEquivalentTo(Papeis.Admin, Papeis.Comerciante);
        token.ExpiraEm.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public void Gerar_TokenDeveSerAceitoPelasMesmasRegrasDaApi()
    {
        var token = new JwtTokenGenerator(Opcoes).Gerar(NovoUsuario());

        var parametros = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "CantinaOnline",
            ValidateAudience = true,
            ValidAudience = "CantinaOnline.Clientes",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(new string('k', 64))),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = "role"
        };

        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var principal = handler.ValidateToken(token.AccessToken, parametros, out _);

        principal.IsInRole(Papeis.Admin).Should().BeTrue();
        principal.IsInRole(Papeis.Comerciante).Should().BeTrue();
    }
}