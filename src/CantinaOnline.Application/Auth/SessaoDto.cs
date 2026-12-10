namespace CantinaOnline.Application.Auth;

public record SessaoDto(
    string AccessToken,
    DateTime ExpiraEm,
    string RefreshToken,
    DateTime RefreshExpiraEm);