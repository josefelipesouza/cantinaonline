using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Infrastructure.Identity;
using CantinaOnline.Infrastructure.Persistence;
using CantinaOnline.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CantinaOnline.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default não configurada.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddErrorDescriber<IdentityErrorDescriberPtBr>();

        // A leitura da chave só acontece no primeiro uso,
        // então ferramentas como o dotnet ef não quebram sem a chave configurada.
        services.AddSingleton(_ =>
        {
            var chave = configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(chave) || chave.Length < 32)
                throw new InvalidOperationException(
                    "Jwt:Key não configurada (mínimo de 32 caracteres). Configure com dotnet user-secrets.");

            return new JwtOptions(
                configuration["Jwt:Issuer"] ?? "CantinaOnline",
                configuration["Jwt:Audience"] ?? "CantinaOnline.Clientes",
                chave,
                int.TryParse(configuration["Jwt:ExpiraEmMinutos"], out var minutos) ? minutos : 15,
                int.TryParse(configuration["Jwt:RefreshExpiraEmDias"], out var dias) ? dias : 7);
        });

        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IIdentityService, IdentityService>();

        services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IEstabelecimentoRepository, EstabelecimentoRepository>();
        services.AddScoped<IProdutoRepository, ProdutoRepository>();
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var opcoes = ConfigurationOptions.Parse(
                configuration.GetConnectionString("Redis") ?? "localhost:6379");

            // A API sobe mesmo sem o Redis; só as chamadas do carrinho falham enquanto ele estiver fora
            opcoes.AbortOnConnectFail = false;

            return ConnectionMultiplexer.Connect(opcoes);
        });
        services.AddScoped<ICarrinhoRepository, CarrinhoRepository>();
        services.AddScoped<ICarrinhoRepository, CarrinhoRepository>();
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        return services;
    }
}