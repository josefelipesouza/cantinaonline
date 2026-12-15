namespace CantinaOnline.Application.Usuarios;

public record UsuarioPerfilDto(Guid Id, string Nome, string Email, string Tipo, EnderecoDto? Endereco);