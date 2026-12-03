using FluentValidation;

namespace CantinaOnline.Application.Estabelecimentos.Queries.ListarEstabelecimentos;

public class ListarEstabelecimentosQueryValidator : AbstractValidator<ListarEstabelecimentosQuery>
{
    public ListarEstabelecimentosQueryValidator()
    {
        RuleFor(x => x.Pagina)
            .GreaterThanOrEqualTo(1).WithMessage("A página deve ser maior ou igual a 1.");

        RuleFor(x => x.TamanhoPagina)
            .InclusiveBetween(1, 50).WithMessage("O tamanho da página deve estar entre 1 e 50.");
    }
}