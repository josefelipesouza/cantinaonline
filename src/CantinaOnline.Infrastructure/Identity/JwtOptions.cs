namespace CantinaOnline.Infrastructure.Identity;

public sealed record JwtOptions(
    string Issuer,
    string Audience,
    string Key,
    int ExpiraEmMinutos,
    int RefreshExpiraEmDias = 7);