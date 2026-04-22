using MediatR;
using RhSys.Application.Interfaces;
using RhSys.Domain.Exceptions;

namespace RhSys.Application.Features.Empleados.Commands.EliminarEmpleado;

public class EliminarEmpleadoHandler : IRequestHandler<EliminarEmpleadoCommand, Unit>
{
    private readonly IEmpleadoRepository _repo;
    private readonly IUnitOfWork _uow;

    public EliminarEmpleadoHandler(IEmpleadoRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow  = uow;
    }

    public async Task<Unit> Handle(EliminarEmpleadoCommand request, CancellationToken cancellationToken)
    {
        var empleado = await _repo.ObtenerPorIdAsync(request.Id);

        if (empleado is null)
            throw new KeyNotFoundException($"No se encontró el empleado con Id '{request.Id}'.");

        // Soft delete — el repositorio se encarga de marcar IsDeleted = true
        await _repo.EliminarAsync(request.Id);
        await _uow.CommitAsync(cancellationToken);

        return Unit.Value;
    }
}
