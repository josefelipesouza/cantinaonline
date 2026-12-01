using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Auth.Commands.Login;
using CantinaOnline.Application.Auth.Commands.RegistrarUsuario;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CantinaOnline.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender) => _sender = sender;

    [HttpPost("registrar")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar(
        RegistrarUsuarioCommand command, CancellationToken cancellationToken)
    {
        var usuario = await _sender.Send(command, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, usuario);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginCommand command, CancellationToken cancellationToken)
        => Ok(await _sender.Send(command, cancellationToken));
}