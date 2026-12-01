using CantinaOnline.Domain.Enums;
using MediatR;

namespace CantinaOnline.Application.Auth.Commands.RegistrarUsuario;

public record RegistrarUsuarioCommand(
    string Nome,
    string Email,
    string Senha,
    TipoUsuario Tipo) : IRequest<UsuarioDto>;