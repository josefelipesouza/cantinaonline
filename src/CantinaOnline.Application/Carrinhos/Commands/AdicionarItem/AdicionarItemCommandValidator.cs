using CantinaOnline.Domain.Carrinhos;
using FluentValidation;

namespace CantinaOnline.Application.Carrinhos.Commands.AdicionarItem;

public class AdicionarItemCommandValidator : AbstractValidator<AdicionarItemCommand>
{
    public AdicionarItemCommandValidator()
    {
        RuleFor(x => x.ProdutoId)
            .NotEmpty().WithMessage("O produto é obrigatório.");

        RuleFor(x => x.Quantidade)
            .InclusiveBetween(1, Carrinho.MaxQuantidadePorItem)
            .WithMessage($"A quantidade deve estar entre 1 e {Carrinho.MaxQuantidadePorItem}.");

        RuleFor(x => x.OpcionaisIds)
            .Must(ids => ids is null || ids.Count <= 20)
            .WithMessage("Informe no máximo 20 opcionais.");

        RuleForEach(x => x.OpcionaisIds)
            .NotEmpty().WithMessage("Opcional inválido.");
    }
}