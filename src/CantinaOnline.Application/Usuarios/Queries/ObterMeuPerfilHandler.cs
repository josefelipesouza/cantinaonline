using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Usuarios.Queries.ObterMeuPerfil;

public class ObterMeuPerfilHandler : IRequestHandler<ObterMeuPerfilQuery, UsuarioPerfilDto>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly ICurrentUser _currentUser;

    public ObterMeuPerfilHandler(IUsuarioRepository usuarios, ICurrentUser currentUser)
    {
        _usuarios = usuarios;
        _currentUser = currentUser;
    }

    public async Task<UsuarioPerfilDto> Handle(ObterMeuPerfilQuery request, CancellationToken cancellationToken)
    {
        var id = _currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        var usuario = await _usuarios.ObterPorIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Perfil não encontrado.");

        return usuario.ToPerfilDto();
    }
}