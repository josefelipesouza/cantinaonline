using MediatR;

namespace CantinaOnline.Application.Auth.Commands.RenovarSessao;

public record RenovarSessaoCommand(string RefreshToken) : IRequest<SessaoDto>;