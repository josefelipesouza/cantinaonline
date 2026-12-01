using FluentValidation;

namespace CantinaOnline.Application.Auth.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("O e-mail é obrigatório.");
        RuleFor(x => x.Senha).NotEmpty().WithMessage("A senha é obrigatória.");
    }
}