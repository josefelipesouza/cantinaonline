using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Enums;
using CantinaOnline.Domain.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace CantinaOnline.Application.Auth.Commands.RegistrarUsuario;

public class RegistrarUsuarioHandler : IRequestHandler<RegistrarUsuarioCommand, UsuarioDto>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IIdentityService _identity;

    public RegistrarUsuarioHandler(IUsuarioRepository usuarios, IIdentityService identity)
    {
        _usuarios = usuarios;
        _identity = identity;
    }

    public async Task<UsuarioDto> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _usuarios.EmailExisteAsync(email, cancellationToken))
            throw new ConflictException("Já existe um usuário cadastrado com este e-mail.");

        var usuario = new Usuario(request.Nome, email, request.Tipo);
        await _usuarios.AdicionarAsync(usuario, cancellationToken);

        var papel = request.Tipo == TipoUsuario.Comerciante ? Papeis.Comerciante : Papeis.Cliente;

        // O Identity salva o ApplicationUser e, na mesma transação, o Usuario acima
        // (os dois usam o mesmo DbContext da requisição).
        var resultado = await _identity.RegistrarAsync(
            usuario.Id, usuario.Email, request.Senha, papel, cancellationToken);

        if (!resultado.Sucesso)
            throw new ValidationException(
                resultado.Erros.Select(erro => new ValidationFailure("Senha", erro)));

        return new UsuarioDto(usuario.Id, usuario.Nome, usuario.Email, usuario.Tipo.ToString());
    }
}