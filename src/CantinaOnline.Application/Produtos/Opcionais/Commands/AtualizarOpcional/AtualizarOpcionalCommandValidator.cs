using FluentValidation;

namespace CantinaOnline.Application.Produtos.Opcionais.Commands.AtualizarOpcional;

public class AtualizarOpcionalCommandValidator : AbstractValidator<AtualizarOpcionalCommand>
{
    public AtualizarOpcionalCommandValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MaximumLength(100).WithMessage("O nome deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Valor)
            .Equal(0m).When(x => x.Gratis).WithMessage("Opcional grátis não pode ter valor.");

        RuleFor(x => x.Valor)
            .GreaterThan(0m).When(x => !x.Gratis).WithMessage("O valor deve ser maior que zero.");

        RuleFor(x => x.Valor)
            .LessThan(100_000m).WithMessage("O valor é muito alto.");
    }
}