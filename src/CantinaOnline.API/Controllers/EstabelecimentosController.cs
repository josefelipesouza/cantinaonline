using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Common;
using CantinaOnline.Application.Estabelecimentos;
using CantinaOnline.Application.Estabelecimentos.Commands.CriarEstabelecimento;
using CantinaOnline.Application.Estabelecimentos.Queries.ListarEstabelecimentos;
using CantinaOnline.Application.Estabelecimentos.Queries.ObterEstabelecimento;
using CantinaOnline.Application.Estabelecimentos.Queries.ListarMeusEstabelecimentos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CantinaOnline.API.Controllers;

[ApiController]
[Route("api/estabelecimentos")]
public class EstabelecimentosController : ControllerBase
{
    private readonly ISender _sender;

    public EstabelecimentosController(ISender sender) => _sender = sender;

    [HttpPost]
    [Authorize(Roles = Papeis.Comerciante)]
    [ProducesResponseType(typeof(EstabelecimentoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(
        CriarEstabelecimentoCommand command, CancellationToken cancellationToken)
    {
        var dto = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Obter), new { id = dto.Id }, dto);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<EstabelecimentoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Listar(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _sender.Send(new ListarEstabelecimentosQuery(pagina, tamanhoPagina), cancellationToken));

    [HttpGet("meus")]
    [Authorize(Roles = Papeis.Comerciante)]
    [ProducesResponseType(typeof(IReadOnlyList<EstabelecimentoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ListarMeus(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new ListarMeusEstabelecimentosQuery(), cancellationToken));    

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EstabelecimentoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id, CancellationToken cancellationToken)
        => Ok(await _sender.Send(new ObterEstabelecimentoQuery(id), cancellationToken));
}