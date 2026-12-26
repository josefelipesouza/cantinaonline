using CantinaOnline.API.Contracts;
using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Carrinhos;
using CantinaOnline.Application.Carrinhos.Commands.AdicionarItem;
using CantinaOnline.Application.Carrinhos.Commands.AlterarQuantidadeItem;
using CantinaOnline.Application.Carrinhos.Commands.LimparCarrinho;
using CantinaOnline.Application.Carrinhos.Commands.RemoverItem;
using CantinaOnline.Application.Carrinhos.Queries.ObterCarrinho;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CantinaOnline.API.Controllers;

[ApiController]
[Authorize(Roles = Papeis.Cliente)]
[Route("api/carrinho")]
public class CarrinhoController : ControllerBase
{
    private readonly ISender _sender;

    public CarrinhoController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Obter(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new ObterCarrinhoQuery(), cancellationToken));

    [HttpPost("itens")]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AdicionarItem(
        AdicionarItemCommand command, CancellationToken cancellationToken)
        => Ok(await _sender.Send(command, cancellationToken));

    [HttpPut("itens/{itemId:guid}")]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AlterarQuantidade(
        Guid itemId, AlterarQuantidadeRequest body, CancellationToken cancellationToken)
        => Ok(await _sender.Send(new AlterarQuantidadeItemCommand(itemId, body.Quantidade), cancellationToken));

    [HttpDelete("itens/{itemId:guid}")]
    [ProducesResponseType(typeof(CarrinhoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoverItem(Guid itemId, CancellationToken cancellationToken)
        => Ok(await _sender.Send(new RemoverItemCommand(itemId), cancellationToken));

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Limpar(CancellationToken cancellationToken)
    {
        await _sender.Send(new LimparCarrinhoCommand(), cancellationToken);
        return NoContent();
    }
}