using CantinaOnline.Application.Auth;

namespace CantinaOnline.Application.Interfaces;

public interface IJwtTokenGenerator
{
    TokenDto Gerar(UsuarioAutenticado usuario);
}