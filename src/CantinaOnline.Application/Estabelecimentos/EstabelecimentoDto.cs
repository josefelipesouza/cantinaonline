namespace CantinaOnline.Application.Estabelecimentos;

public record EstabelecimentoDto(
    Guid Id,
    string RazaoSocial,
    string Cnpj,
    string Estado,
    string Cidade,
    double Latitude,
    double Longitude);