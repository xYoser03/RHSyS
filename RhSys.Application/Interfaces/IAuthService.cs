using RhSys.Domain.Entities;
namespace RhSys.Application.Interfaces;

public interface IAuthService
{
    string GenerarToken(Empleado empleado);
    string HashearPassword(string password);
    bool VerificarPassword(string password, string hash);
    string GenerarRefreshToken();
}
