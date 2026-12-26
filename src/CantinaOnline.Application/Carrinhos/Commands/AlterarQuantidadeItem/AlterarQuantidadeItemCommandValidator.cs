using CantinaOnline.Domain.Carrinhos;
using FluentValidation;

namespace CantinaOnline.Application.Carrinhos.Commands.AlterarQuantidadeItem;

public class AlterarQuantidadeItemCommandValidator : AbstractValidator<AlterarQuantidadeItemCommand>
{
    public AlterarQuantidadeItemCommandValidator()
    {
        RuleFor(x => x.ItemId)
            .NotEmpty().WithMessage("O item é obrigatório.");

        RuleFor(x => x.Quantidade)
            .InclusiveBetween(1, Carrinho.MaxQuantidadePorItem)
            .WithMessage($"A quantidade deve estar entre 1 e {Carrinho.MaxQuantidadePorItem}.");
    }
}