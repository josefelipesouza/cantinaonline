namespace CantinaOnline.Domain.ValueObjects;

public sealed record Endereco(
    string Estado,
    string Cidade,
    double Latitude,
    double Longitude);