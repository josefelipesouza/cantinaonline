using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.Interfaces;
using CantinaOnline.Domain.ValueObjects;
using MediatR;

namespace CantinaOnline.Application.Estabelecimentos.Commands.CriarEstabelecimento;

public class CriarEstabelecimentoHandler : IRequestHandler<CriarEstabelecimentoCommand, EstabelecimentoDto>
{
    private readonly IEstabelecimentoRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CriarEstabelecimentoHandler(
        IEstabelecimentoRepository repository, IUnitOfWork unitOfWork, ICurrentUser currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<EstabelecimentoDto> Handle(
        CriarEstabelecimentoCommand request, CancellationToken cancellationToken)
    {
        var idAdmin = _currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        var cnpj = new string(request.Cnpj.Where(char.IsDigit).ToArray());

        if (await _repository.CnpjExisteAsync(cnpj, cancellationToken))
            throw new ConflictException("Já existe um estabelecimento cadastrado com este CNPJ.");

        var endereco = new Endereco(
            request.Estado.Trim().ToUpperInvariant(),
            request.Cidade.Trim(),
            request.Latitude,
            request.Longitude);

        var estabelecimento = new Estabelecimento(idAdmin, request.RazaoSocial, cnpj, endereco);

        await _repository.AdicionarAsync(estabelecimento, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return estabelecimento.ToDto();
    }
}