using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CantinaOnline.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AppDbContext _db;

    public IdentityService(UserManager<ApplicationUser> userManager, AppDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }

    public async Task<ResultadoRegistro> RegistrarAsync(
        Guid id, string email, string senha, string papel,
        CancellationToken cancellationToken = default)
    {
        // Transação: ou grava usuário + papel, ou não grava nada
        await using var transacao = await _db.Database.BeginTransactionAsync(cancellationToken);

        var usuario = new ApplicationUser { Id = id, UserName = email, Email = email };

        var criacao = await _userManager.CreateAsync(usuario, senha);
        if (!criacao.Succeeded)
        {
            await transacao.RollbackAsync(cancellationToken);
            return ResultadoRegistro.Falha(criacao.Errors.Select(e => e.Description));
        }

        var atribuicao = await _userManager.AddToRoleAsync(usuario, papel);
        if (!atribuicao.Succeeded)
        {
            await transacao.RollbackAsync(cancellationToken);
            return ResultadoRegistro.Falha(atribuicao.Errors.Select(e => e.Description));
        }

        await transacao.CommitAsync(cancellationToken);
        return ResultadoRegistro.Ok();
    }

        public async Task<UsuarioAutenticado?> ValidarCredenciaisAsync(
        string email, string senha,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _userManager.FindByEmailAsync(email);
        if (usuario is null)
            return null;

        if (!await _userManager.CheckPasswordAsync(usuario, senha))
            return null;

        var papeis = await _userManager.GetRolesAsync(usuario);

        return new UsuarioAutenticado(usuario.Id, usuario.Email!, papeis.ToList());
    }

        public async Task<UsuarioAutenticado?> ObterAutenticadoAsync(
        Guid id, CancellationToken cancellationToken = default)
    {
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario is null)
            return null;

        var papeis = await _userManager.GetRolesAsync(usuario);

        return new UsuarioAutenticado(usuario.Id, usuario.Email!, papeis.ToList());
    }
}