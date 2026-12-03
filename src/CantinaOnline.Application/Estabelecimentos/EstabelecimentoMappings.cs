using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Application.Estabelecimentos;

public static class EstabelecimentoMappings
{
    public static EstabelecimentoDto ToDto(this Estabelecimento e) => new(
        e.Id,
        e.RazaoSocial,
        e.Cnpj,
        e.Endereco.Estado,
        e.Endereco.Cidade,
        e.Endereco.Latitude,
        e.Endereco.Longitude);
}