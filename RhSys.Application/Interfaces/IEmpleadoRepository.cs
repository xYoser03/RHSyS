using RhSys.Domain.Entities;

namespace RhSys.Application.Interfaces;

public interface IEmpleadoRepository
{
    Task<IEnumerable<Empleado>> ObtenerTodosAsync();
    Task<Empleado?> ObtenerPorIdAsync(Guid id);
    Task AgregarAsync(Empleado empleado);
    Task ActualizarAsync(Empleado empleado);
    Task EliminarAsync(Guid id);  // Soft delete — solo cambia IsDeleted = true
}