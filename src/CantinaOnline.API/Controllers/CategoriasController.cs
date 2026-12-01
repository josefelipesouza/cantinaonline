using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Categorias;
using CantinaOnline.Application.Categorias.Commands.CriarCategoria;
using CantinaOnline.Application.Categorias.Queries.ListarCategorias;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CantinaOnline.API.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController : ControllerBase
{
    private readonly ISender _sender;

    public CategoriasController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CategoriaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new ListarCategoriasQuery(), cancellationToken));

    [HttpPost]
    [Authorize(Roles = Papeis.Admin)]
    [ProducesResponseType(typeof(CategoriaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(CriarCategoriaCommand command, CancellationToken cancellationToken)
    {
        var categoria = await _sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, categoria);
    }
}