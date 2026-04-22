using Microsoft.EntityFrameworkCore;
using RhSys.Application.Interfaces;
using RhSys.Domain.Entities;
using RhSys.Infrastructure.Persistence;

namespace RhSys.Infrastructure.Repositories;

public class EmpleadoRepository : IEmpleadoRepository
{
    private readonly ApplicationDbContext _context;

    public EmpleadoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Empleado>> ObtenerTodosAsync()
    {
        // AsNoTracking mejora el rendimiento en consultas de solo lectura
        // El Global Query Filter de IsDeleted se aplica automáticamente
        return await _context.Empleados.AsNoTracking().ToListAsync();
    }

    public async Task<Empleado?> ObtenerPorIdAsync(Guid id)
    {
        return await _context.Empleados.AsNoTracking()
                                       .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task AgregarAsync(Empleado empleado)
    {
        await _context.Empleados.AddAsync(empleado);
    }

    public async Task ActualizarAsync(Empleado empleado)
    {
        // EF Core detecta los cambios automáticamente con Update
        _context.Empleados.Update(empleado);
        await Task.CompletedTask;
    }

    public async Task EliminarAsync(Guid id)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado is null) return;

        // Soft Delete: marcamos como eliminado, no borramos el registro
        empleado.IsDeleted = true;
        empleado.DeletedAt = DateTime.UtcNow;
        _context.Empleados.Update(empleado);
    }
}
