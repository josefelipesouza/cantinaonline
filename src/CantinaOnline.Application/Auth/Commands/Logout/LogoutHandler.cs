using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Auth.Commands.Logout;

public class LogoutHandler : IRequestHandler<LogoutCommand>
{
    private readonly IRefreshTokenRepository _tokens;
    private readonly IRefreshTokenGenerator _gerador;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _time;

    public LogoutHandler(
        IRefreshTokenRepository tokens,
        IRefreshTokenGenerator gerador,
        IUnitOfWork unitOfWork,
        TimeProvider time)
    {
        _tokens = tokens;
        _gerador = gerador;
        _unitOfWork = unitOfWork;
        _time = time;
    }

    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var hash = _gerador.CalcularHash(request.RefreshToken.Trim());
        var token = await _tokens.ObterPorHashAsync(hash, cancellationToken);

        if (token is null || token.Revogado)
            return;

        token.Revogar(_time.GetUtcNow().UtcDateTime);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}