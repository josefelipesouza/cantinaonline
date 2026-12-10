using CantinaOnline.Application.Auth;

namespace CantinaOnline.Application.Interfaces;

public interface IIdentityService
{
    Task<ResultadoRegistro> RegistrarAsync(
        Guid id, string email, string senha, string papel,
        CancellationToken cancellationToken = default);

    Task<UsuarioAutenticado?> ValidarCredenciaisAsync(
        string email, string senha,
        CancellationToken cancellationToken = default);

    Task<UsuarioAutenticado?> ObterAutenticadoAsync(
        Guid id, CancellationToken cancellationToken = default);    
}