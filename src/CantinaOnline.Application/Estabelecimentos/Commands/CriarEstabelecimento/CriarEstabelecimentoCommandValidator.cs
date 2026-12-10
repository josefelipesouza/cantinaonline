using FluentValidation;
using CantinaOnline.Domain.ValueObjects;

namespace CantinaOnline.Application.Estabelecimentos.Commands.CriarEstabelecimento;

public class CriarEstabelecimentoCommandValidator : AbstractValidator<CriarEstabelecimentoCommand>
{
    public CriarEstabelecimentoCommandValidator()
    {
        RuleFor(x => x.RazaoSocial)
            .NotEmpty().WithMessage("A razão social é obrigatória.")
            .MaximumLength(200).WithMessage("A razão social deve ter no máximo 200 caracteres.");

        RuleFor(x => x.Cnpj)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O CNPJ é obrigatório.")
            .Must(cnpj => CnpjValidador.EhValido(cnpj)).WithMessage("CNPJ inválido.");

        RuleFor(x => x.Estado)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("O estado é obrigatório.")
            .Matches("^[A-Za-z]{2}$").WithMessage("O estado deve ter 2 letras (UF).");

        RuleFor(x => x.Cidade)
            .NotEmpty().WithMessage("A cidade é obrigatória.")
            .MaximumLength(100).WithMessage("A cidade deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude deve estar entre -90 e 90.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude deve estar entre -180 e 180.");
    }
}