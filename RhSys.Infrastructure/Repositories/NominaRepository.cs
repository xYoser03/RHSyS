using Microsoft.EntityFrameworkCore;
using RhSys.Application.Interfaces;
using RhSys.Domain.Entities;
using RhSys.Infrastructure.Persistence;

namespace RhSys.Infrastructure.Repositories;

public class NominaRepository : INominaRepository
{
    private readonly ApplicationDbContext _context;

    public NominaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Nomina>> ObtenerPorEmpleadoAsync(Guid empleadoId)
    {
        return await _context.Nominas
                             .AsNoTracking()
                             .Where(n => n.EmpleadoId == empleadoId)
                             .ToListAsync();
    }

    public async Task<Nomina?> ObtenerPorPeriodoAsync(Guid empleadoId, string periodo)
    {
        return await _context.Nominas
                             .AsNoTracking()
                             .FirstOrDefaultAsync(n => n.EmpleadoId == empleadoId &&
                                                       n.Periodo == periodo);
    }

    public async Task AgregarAsync(Nomina nomina)
    {
        await _context.Nominas.AddAsync(nomina);
    }
}
