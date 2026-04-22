using RhSys.Domain.Entities;
namespace RhSys.Application.Interfaces;

public interface INominaRepository
{
    Task<IEnumerable<Nomina>> ObtenerPorEmpleadoAsync(Guid empleadoId);
    Task<Nomina?> ObtenerPorPeriodoAsync(Guid empleadoId, string periodo);
    Task AgregarAsync(Nomina nomina);
}
