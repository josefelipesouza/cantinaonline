using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, TokenDto>
{
    private readonly IIdentityService _identity;
    private readonly IJwtTokenGenerator _jwt;

    public LoginHandler(IIdentityService identity, IJwtTokenGenerator jwt)
    {
        _identity = identity;
        _jwt = jwt;
    }

    public async Task<TokenDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var usuario = await _identity.ValidarCredenciaisAsync(email, request.Senha, cancellationToken)
            ?? throw new CredenciaisInvalidasException();

        return _jwt.Gerar(usuario);
    }
}