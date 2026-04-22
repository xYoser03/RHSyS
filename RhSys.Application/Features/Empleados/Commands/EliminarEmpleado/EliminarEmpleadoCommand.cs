using MediatR;

namespace RhSys.Application.Features.Empleados.Commands.EliminarEmpleado;

// Unit es el equivalente a "void" en MediatR — no devuelve nada útil
public record EliminarEmpleadoCommand(Guid Id) : IRequest<Unit>;
