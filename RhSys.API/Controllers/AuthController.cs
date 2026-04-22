using MediatR;
using Microsoft.AspNetCore.Mvc;
using RhSys.Application.Features.Auth.Commands.Login;
using RhSys.Application.DTOs;

[ApiController]
[Route("api/[controller]")]   // →  /api/auth, /api/empleados, /api/nomina
public class AuthController : ControllerBase
{
    private readonly ISender _sender;  // ISender es de MediatR

    public AuthController(ISender sender) => _sender = sender;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _sender.Send(new LoginCommand(dto));
        return Ok(result);
    }
}
