using CantinaOnline.Application.Usuarios;
using CantinaOnline.Application.Usuarios.Commands.AtualizarMeuEndereco;
using CantinaOnline.Application.Usuarios.Queries.ObterMeuPerfil;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CantinaOnline.API.Controllers;

[ApiController]
[Authorize]
[Route("api/usuarios/me")]
public class UsuariosController : ControllerBase
{
    private readonly ISender _sender;

    public UsuariosController(ISender sender) => _sender = sender;

    [HttpGet]
    [ProducesResponseType(typeof(UsuarioPerfilDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(CancellationToken cancellationToken)
        => Ok(await _sender.Send(new ObterMeuPerfilQuery(), cancellationToken));

    [HttpPut("endereco")]
    [ProducesResponseType(typeof(UsuarioPerfilDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtualizarEndereco(
        AtualizarMeuEnderecoCommand command, CancellationToken cancellationToken)
        => Ok(await _sender.Send(command, cancellationToken));
}