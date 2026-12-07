using FluentValidation;

namespace CantinaOnline.Application.Produtos.Commands.AdicionarProduto;

public class AdicionarProdutoCommandValidator : AbstractValidator<AdicionarProdutoCommand>
{
    public AdicionarProdutoCommandValidator()
    {
        RuleFor(x => x.CategoriaId)
            .NotEmpty().WithMessage("A categoria é obrigatória.");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MaximumLength(150).WithMessage("O nome deve ter no máximo 150 caracteres.");

        RuleFor(x => x.Descricao)
            .MaximumLength(500).WithMessage("A descrição deve ter no máximo 500 caracteres.");

        RuleFor(x => x.Preco)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.")
            .LessThan(100_000_000m).WithMessage("O preço é muito alto.");
    }
}