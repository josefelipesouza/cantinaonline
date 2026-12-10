using MediatR;

namespace CantinaOnline.Application.Auth.Commands.Logout;

public record LogoutCommand(string RefreshToken) : IRequest;