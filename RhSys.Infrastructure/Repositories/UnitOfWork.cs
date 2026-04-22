using RhSys.Application.Interfaces;
using RhSys.Infrastructure.Persistence;

namespace RhSys.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    // Guarda todos los cambios pendientes en la BD en una sola transacción
    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
