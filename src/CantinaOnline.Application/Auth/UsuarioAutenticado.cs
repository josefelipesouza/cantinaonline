namespace CantinaOnline.Application.Auth;

public record UsuarioAutenticado(Guid Id, string Email, IReadOnlyList<string> Papeis);