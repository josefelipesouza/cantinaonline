using CantinaOnline.Application.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CantinaOnline.Infrastructure.Identity;

public static class IdentitySeeder
{
    private static readonly string[] PapeisIniciais =
        { Papeis.Admin, Papeis.Comerciante, Papeis.Cliente };

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();

        await CriarPapeisAsync(scope.ServiceProvider);
        await CriarAdminAsync(scope.ServiceProvider);
    }

    private static async Task CriarPapeisAsync(IServiceProvider provider)
    {
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        foreach (var papel in PapeisIniciais)
        {
            if (!await roleManager.RoleExistsAsync(papel))
                await roleManager.CreateAsync(new IdentityRole<Guid>(papel));
        }
    }

    private static async Task CriarAdminAsync(IServiceProvider provider)
    {
        var configuration = provider.GetRequiredService<IConfiguration>();
        var email = configuration["Admin:Email"];
        var senha = configuration["Admin:Senha"];

        // Sem configuração, não cria admin (é o caso do CI, por exemplo)
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            return;

        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await userManager.FindByEmailAsync(email) is not null)
            return;

        var admin = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var criacao = await userManager.CreateAsync(admin, senha);
        if (!criacao.Succeeded)
            throw new InvalidOperationException(
                "Não foi possível criar o Admin: " +
                string.Join(" ", criacao.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(admin, Papeis.Admin);
    }
}