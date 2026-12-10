using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, SessaoDto>
{
    private readonly IIdentityService _identity;
    private readonly EmissorDeSessao _emissor;
    private readonly IUnitOfWork _unitOfWork;

    public LoginHandler(IIdentityService identity, EmissorDeSessao emissor, IUnitOfWork unitOfWork)
    {
        _identity = identity;
        _emissor = emissor;
        _unitOfWork = unitOfWork;
    }

    public async Task<SessaoDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var usuario = await _identity.ValidarCredenciaisAsync(email, request.Senha, cancellationToken)
            ?? throw new CredenciaisInvalidasException();

        var sessao = await _emissor.EmitirAsync(usuario, anterior: null, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return sessao;
    }
}