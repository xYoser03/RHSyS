using MediatR;
using RhSys.Application.DTOs;

namespace RhSys.Application.Features.Empleados.Commands.CrearEmpleado;

// record es como una clase pero inmutable — perfecto para Commands/Queries
// IRequest<T> le dice a MediatR que este command devuelve un EmpleadoResponseDto
public record CrearEmpleadoCommand(CrearEmpleadoDto Dto) : IRequest<EmpleadoResponseDto>;
