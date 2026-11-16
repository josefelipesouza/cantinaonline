using CantinaOnline.Domain.Common;

namespace CantinaOnline.Domain.Entities;

public class Categoria : Entity
{
    public string Nome { get; private set; } = null!;
    public string? Descricao { get; private set; }

    private Categoria() { }

    public Categoria(string nome, string? descricao = null)
    {
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        Nome = nome.Trim();
        Descricao = descricao?.Trim();
    }
}