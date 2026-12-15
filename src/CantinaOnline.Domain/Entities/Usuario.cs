using CantinaOnline.Domain.Common;
using CantinaOnline.Domain.Enums;
using CantinaOnline.Domain.ValueObjects;

namespace CantinaOnline.Domain.Entities;

public class Usuario : Entity
{
    public string Nome { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public TipoUsuario Tipo { get; private set; }
    public Endereco? Endereco { get; private set; }

    private Usuario() { } // EF Core

    public Usuario(string nome, string email, TipoUsuario tipo, Endereco? endereco = null)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("E-mail é obrigatório.", nameof(email));

        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        Tipo = tipo;
        Endereco = endereco;
    }

    public void DefinirEndereco(Endereco endereco)
    {
        ArgumentNullException.ThrowIfNull(endereco);

        Endereco = endereco;
        MarcarAtualizado();
    }
}