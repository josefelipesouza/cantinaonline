using MediatR;

namespace CantinaOnline.Application.Usuarios.Queries.ObterMeuPerfil;

public record ObterMeuPerfilQuery : IRequest<UsuarioPerfilDto>;