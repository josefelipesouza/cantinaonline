using CantinaOnline.Domain.Common;

namespace CantinaOnline.Domain.Entities;

public class RefreshToken : Entity
{
    public Guid UsuarioId { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public DateTime ExpiraEm { get; private set; }
    public DateTime? RevogadoEm { get; private set; }
    public string? SubstituidoPorHash { get; private set; }

    private RefreshToken() { } // EF Core

    public RefreshToken(Guid usuarioId, string tokenHash, DateTime expiraEm)
    {
        if (usuarioId == Guid.Empty) throw new ArgumentException("Usuário é obrigatório.", nameof(usuarioId));
        if (string.IsNullOrWhiteSpace(tokenHash)) throw new ArgumentException("Hash é obrigatório.", nameof(tokenHash));

        UsuarioId = usuarioId;
        TokenHash = tokenHash;
        ExpiraEm = expiraEm;
    }

    public bool Revogado => RevogadoEm.HasValue;

    public bool Expirado(DateTime agora) => agora >= ExpiraEm;

    public bool EstaAtivo(DateTime agora) => !Revogado && !Expirado(agora);

    public void Revogar(DateTime agora, string? substituidoPorHash = null)
    {
        if (Revogado) return;

        RevogadoEm = agora;
        SubstituidoPorHash = substituidoPorHash;
        MarcarAtualizado();
    }
}