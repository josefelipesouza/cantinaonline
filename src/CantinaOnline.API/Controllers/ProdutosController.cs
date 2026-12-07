using CantinaOnline.API.Contracts;
using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Common;
using CantinaOnline.Application.Produtos;
using CantinaOnline.Application.Produtos.Commands.AdicionarProduto;
using CantinaOnline.Application.Produtos.Commands.AlterarDisponibilidade;
using CantinaOnline.Application.Produtos.Commands.AtualizarProduto;
using CantinaOnline.Application.Produtos.Queries.ListarProdutos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CantinaOnline.API.Controllers;

[ApiController]
public class ProdutosController : ControllerBase
{
    private readonly ISender _sender;

    public ProdutosController(ISender sender) => _sender = sender;

    [HttpPost("api/estabelecimentos/{estabelecimentoId:guid}/produtos")]
    [Authorize(Roles = Papeis.Comerciante)]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Adicionar(
        Guid estabelecimentoId, AdicionarProdutoRequest body, CancellationToken cancellationToken)
    {
        var command = new AdicionarProdutoCommand(
            estabelecimentoId, body.CategoriaId, body.Nome, body.Descricao, body.Preco);

        var produto = await _sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, produto);
    }

    [HttpGet("api/estabelecimentos/{estabelecimentoId:guid}/produtos")]
    [ProducesResponseType(typeof(PagedResult<ProdutoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Listar(
        Guid estabelecimentoId,
        [FromQuery] Guid? categoriaId,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 20,
        CancellationToken cancellationToken = default)
        => Ok(await _sender.Send(
            new ListarProdutosQuery(estabelecimentoId, categoriaId, pagina, tamanhoPagina),
            cancellationToken));

    [HttpPut("api/produtos/{id:guid}")]
    [Authorize(Roles = Papeis.Comerciante)]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(
        Guid id, AtualizarProdutoRequest body, CancellationToken cancellationToken)
    {
        var command = new AtualizarProdutoCommand(
            id, body.CategoriaId, body.Nome, body.Descricao, body.Preco);

        return Ok(await _sender.Send(command, cancellationToken));
    }

    [HttpPatch("api/produtos/{id:guid}/disponibilidade")]
    [Authorize(Roles = Papeis.Comerciante)]
    [ProducesResponseType(typeof(ProdutoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AlterarDisponibilidade(
        Guid id, AlterarDisponibilidadeRequest body, CancellationToken cancellationToken)
        => Ok(await _sender.Send(new AlterarDisponibilidadeCommand(id, body.Disponivel), cancellationToken));
}