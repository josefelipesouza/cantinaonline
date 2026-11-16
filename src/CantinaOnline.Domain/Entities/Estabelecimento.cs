using CantinaOnline.Domain.Common;
using CantinaOnline.Domain.ValueObjects;

namespace CantinaOnline.Domain.Entities;

public class Estabelecimento : Entity
{
    public Guid IdAdmin { get; private set; }          // Usuário comerciante dono
    public string RazaoSocial { get; private set; } = null!;
    public string Cnpj { get; private set; } = null!;
    public Endereco Endereco { get; private set; } = null!;

    private readonly List<Produto> _produtos = new();
    public IReadOnlyCollection<Produto> Produtos => _produtos;

    private Estabelecimento() { }

    public Estabelecimento(Guid idAdmin, string razaoSocial, string cnpj, Endereco endereco)
    {
        if (idAdmin == Guid.Empty) throw new ArgumentException("Admin é obrigatório.", nameof(idAdmin));
        if (string.IsNullOrWhiteSpace(razaoSocial)) throw new ArgumentException("Razão social é obrigatória.", nameof(razaoSocial));

        var cnpjLimpo = new string(cnpj.Where(char.IsDigit).ToArray());
        if (cnpjLimpo.Length != 14) throw new ArgumentException("CNPJ deve ter 14 dígitos.", nameof(cnpj));

        IdAdmin = idAdmin;
        RazaoSocial = razaoSocial.Trim();
        Cnpj = cnpjLimpo;
        Endereco = endereco;
    }

    public Produto AdicionarProduto(Guid categoriaId, string nome, string descricao, decimal preco)
    {
        var produto = new Produto(Id, categoriaId, nome, descricao, preco);
        _produtos.Add(produto);
        return produto;
    }
}