using FluentValidation;

namespace CantinaOnline.Application.Auth.Commands.RenovarSessao;

public class RenovarSessaoCommandValidator : AbstractValidator<RenovarSessaoCommand>
{
    public RenovarSessaoCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("O refresh token é obrigatório.");
    }
}