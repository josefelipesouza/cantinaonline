using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Auth.Commands.RenovarSessao;

public class RenovarSessaoHandler : IRequestHandler<RenovarSessaoCommand, SessaoDto>
{
    private readonly IRefreshTokenRepository _tokens;
    private readonly IRefreshTokenGenerator _gerador;
    private readonly IIdentityService _identity;
    private readonly EmissorDeSessao _emissor;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _time;

    public RenovarSessaoHandler(
        IRefreshTokenRepository tokens,
        IRefreshTokenGenerator gerador,
        IIdentityService identity,
        EmissorDeSessao emissor,
        IUnitOfWork unitOfWork,
        TimeProvider time)
    {
        _tokens = tokens;
        _gerador = gerador;
        _identity = identity;
        _emissor = emissor;
        _unitOfWork = unitOfWork;
        _time = time;
    }

    public async Task<SessaoDto> Handle(RenovarSessaoCommand request, CancellationToken cancellationToken)
    {
        var agora = _time.GetUtcNow().UtcDateTime;
        var hash = _gerador.CalcularHash(request.RefreshToken.Trim());

        var token = await _tokens.ObterPorHashAsync(hash, cancellationToken)
            ?? throw new RefreshTokenInvalidoException();

        // Token já usado ou revogado sendo apresentado de novo: provável vazamento.
        // Revoga todas as sessões do usuário (efeito imediato, independe do SaveChanges).
        if (token.Revogado)
        {
            await _tokens.RevogarTodosDoUsuarioAsync(token.UsuarioId, agora, cancellationToken);
            throw new RefreshTokenInvalidoException();
        }

        if (token.Expirado(agora))
            throw new RefreshTokenInvalidoException();

        var usuario = await _identity.ObterAutenticadoAsync(token.UsuarioId, cancellationToken)
            ?? throw new RefreshTokenInvalidoException();

        var sessao = await _emissor.EmitirAsync(usuario, token, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return sessao;
    }
}