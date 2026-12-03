using MediatR;

namespace CantinaOnline.Application.Estabelecimentos.Commands.CriarEstabelecimento;

public record CriarEstabelecimentoCommand(
    string RazaoSocial,
    string Cnpj,
    string Estado,
    string Cidade,
    double Latitude,
    double Longitude) : IRequest<EstabelecimentoDto>;