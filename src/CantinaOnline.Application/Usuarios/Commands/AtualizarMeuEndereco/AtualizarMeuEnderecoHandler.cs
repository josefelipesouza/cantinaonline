using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using MediatR;

namespace CantinaOnline.Application.Usuarios.Commands.AtualizarMeuEndereco;

public class AtualizarMeuEnderecoHandler : IRequestHandler<AtualizarMeuEnderecoCommand, UsuarioPerfilDto>
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public AtualizarMeuEnderecoHandler(
        IUsuarioRepository usuarios, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    {
        _usuarios = usuarios;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<UsuarioPerfilDto> Handle(
        AtualizarMeuEnderecoCommand request, CancellationToken cancellationToken)
    {
        var id = _currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        var usuario = await _usuarios.ObterPorIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Perfil não encontrado.");

        usuario.DefinirEndereco(new Endereco(
            request.Estado.Trim().ToUpperInvariant(),
            request.Cidade.Trim(),
            request.Latitude,
            request.Longitude));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return usuario.ToPerfilDto();
    }
}