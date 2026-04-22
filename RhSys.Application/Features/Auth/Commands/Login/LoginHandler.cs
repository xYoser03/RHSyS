using MediatR;
using RhSys.Application.DTOs;
using RhSys.Application.Interfaces;

namespace RhSys.Application.Features.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, TokenResponseDto>
{
    private readonly IEmpleadoRepository _repo;
    private readonly IAuthService _auth;

    public LoginHandler(IEmpleadoRepository repo, IAuthService auth)
    {
        _repo = repo;
        _auth = auth;
    }

    public async Task<TokenResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var empleados = await _repo.ObtenerTodosAsync();
        var empleado  = empleados.FirstOrDefault(e => e.Email == request.Dto.Email);

        if (empleado is null)
            throw new UnauthorizedAccessException("Credenciales inválidas.");

        // Verificamos el password contra el hash guardado en BD
        var passwordValido = _auth.VerificarPassword(request.Dto.Password, empleado.PasswordHash);
        if (!passwordValido)
            throw new UnauthorizedAccessException("Credenciales inválidas.");

        var accessToken   = _auth.GenerarToken(empleado);
        var refreshToken  = _auth.GenerarRefreshToken();

        return new TokenResponseDto
        {
            AccessToken  = accessToken,
            RefreshToken = refreshToken,
            Expiracion   = DateTime.UtcNow.AddMinutes(15)
        };
    }
}
