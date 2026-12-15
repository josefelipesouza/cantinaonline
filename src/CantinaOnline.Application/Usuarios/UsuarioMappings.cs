using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Application.Usuarios;

public static class UsuarioMappings
{
    public static UsuarioPerfilDto ToPerfilDto(this Usuario u) => new(
        u.Id,
        u.Nome,
        u.Email,
        u.Tipo.ToString(),
        u.Endereco is null
            ? null
            : new EnderecoDto(u.Endereco.Estado, u.Endereco.Cidade, u.Endereco.Latitude, u.Endereco.Longitude));
}