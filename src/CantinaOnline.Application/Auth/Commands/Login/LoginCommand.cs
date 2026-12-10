using MediatR;

namespace CantinaOnline.Application.Auth.Commands.Login;

public record LoginCommand(string Email, string Senha) : IRequest<SessaoDto>;