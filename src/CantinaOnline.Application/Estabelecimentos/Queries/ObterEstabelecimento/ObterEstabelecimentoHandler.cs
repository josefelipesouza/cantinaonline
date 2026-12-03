using CantinaOnline.Application.Exceptions;
using CantinaOnline.Domain.Interfaces;
using MediatR;

namespace CantinaOnline.Application.Estabelecimentos.Queries.ObterEstabelecimento;

public class ObterEstabelecimentoHandler : IRequestHandler<ObterEstabelecimentoQuery, EstabelecimentoDto>
{
    private readonly IEstabelecimentoRepository _repository;

    public ObterEstabelecimentoHandler(IEstabelecimentoRepository repository) => _repository = repository;

    public async Task<EstabelecimentoDto> Handle(
        ObterEstabelecimentoQuery request, CancellationToken cancellationToken)
    {
        var estabelecimento = await _repository.ObterPorIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Estabelecimento não encontrado.");

            return estabelecimento.ToDto();
    }
}