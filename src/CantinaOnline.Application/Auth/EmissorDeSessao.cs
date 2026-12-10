using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;

namespace CantinaOnline.Application.Auth;

public class EmissorDeSessao
{
    private readonly IJwtTokenGenerator _jwt;
    private readonly IRefreshTokenGenerator _refresh;
    private readonly IRefreshTokenRepository _repository;
    private readonly TimeProvider _time;

    public EmissorDeSessao(
        IJwtTokenGenerator jwt,
        IRefreshTokenGenerator refresh,
        IRefreshTokenRepository repository,
        TimeProvider time)
    {
        _jwt = jwt;
        _refresh = refresh;
        _repository = repository;
        _time = time;
    }

    /// <param name="anterior">Em uma renovação, o refresh antigo, que é revogado e aponta para o novo.</param>
    public async Task<SessaoDto> EmitirAsync(
        UsuarioAutenticado usuario, RefreshToken? anterior, CancellationToken cancellationToken)
    {
        var agora = _time.GetUtcNow().UtcDateTime;

        var access = _jwt.Gerar(usuario);
        var novo = _refresh.Gerar(agora);

        await _repository.AdicionarAsync(
            new RefreshToken(usuario.Id, novo.Hash, novo.ExpiraEm), cancellationToken);

        anterior?.Revogar(agora, novo.Hash);

        return new SessaoDto(access.AccessToken, access.ExpiraEm, novo.Token, novo.ExpiraEm);
    }
}