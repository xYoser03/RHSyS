using MediatR;
using RhSys.Application.DTOs;

namespace RhSys.Application.Features.Empleados.Queries.ObtenerEmpleados;

// Query sin parámetros — trae todos los empleados
public record ObtenerEmpleadosQuery : IRequest<IEnumerable<EmpleadoResponseDto>>;
