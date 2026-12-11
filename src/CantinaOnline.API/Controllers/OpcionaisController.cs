using CantinaOnline.API.Contracts;
using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Produtos.Opcionais;
using CantinaOnline.Application.Produtos.Opcionais.Commands.AdicionarOpcional;
using CantinaOnline.Application.Produtos.Opcionais.Commands.AtualizarOpcional;
using CantinaOnline.Application.Produtos.Opcionais.Commands.RemoverOpcional;
using CantinaOnline.Application.Produtos.Opcionais.Queries.ListarOpcionais;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CantinaOnline.API.Controllers;

[ApiController]
[Route("api/produtos/{produtoId:guid}/opcionais")]
public class OpcionaisController : ControllerBase
{
    private readonly ISender _sender;

    public OpcionaisController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<OpcionalProdutoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Listar(Guid produtoId, CancellationToken cancellationToken)
        => Ok(await _sender.Send(new ListarOpcionaisQuery(produtoId), cancellationToken));

    [HttpPost]
    [Authorize(Roles = Papeis.Comerciante)]
    [ProducesResponseType(typeof(OpcionalProdutoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Adicionar(
        Guid produtoId, OpcionalProdutoRequest body, CancellationToken cancellationToken)
    {
        var dto = await _sender.Send(
            new AdicionarOpcionalCommand(produtoId, body.Nome, body.Gratis, body.Valor), cancellationToken);

        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [HttpPut("{opcionalId:guid}")]
    [Authorize(Roles = Papeis.Comerciante)]
    [ProducesResponseType(typeof(OpcionalProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(
        Guid produtoId, Guid opcionalId, OpcionalProdutoRequest body, CancellationToken cancellationToken)
        => Ok(await _sender.Send(
            new AtualizarOpcionalCommand(produtoId, opcionalId, body.Nome, body.Gratis, body.Valor),
            cancellationToken));

    [HttpDelete("{opcionalId:guid}")]
    [Authorize(Roles = Papeis.Comerciante)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(
        Guid produtoId, Guid opcionalId, CancellationToken cancellationToken)
    {
        await _sender.Send(new RemoverOpcionalCommand(produtoId, opcionalId), cancellationToken);
        return NoContent();
    }
}