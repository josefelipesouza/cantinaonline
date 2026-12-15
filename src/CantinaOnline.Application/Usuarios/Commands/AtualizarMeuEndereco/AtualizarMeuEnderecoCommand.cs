using MediatR;

namespace CantinaOnline.Application.Usuarios.Commands.AtualizarMeuEndereco;

public record AtualizarMeuEnderecoCommand(
    string Estado,
    string Cidade,
    double Latitude,
    double Longitude) : IRequest<UsuarioPerfilDto>;