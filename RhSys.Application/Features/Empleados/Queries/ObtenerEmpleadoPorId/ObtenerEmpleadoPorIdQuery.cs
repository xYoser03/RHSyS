using MediatR;
using RhSys.Application.DTOs;

namespace RhSys.Application.Features.Empleados.Queries.ObtenerEmpleadoPorId;

// Query con parámetro Id — trae un empleado específico
public record ObtenerEmpleadoPorIdQuery(Guid Id) : IRequest<EmpleadoResponseDto?>;
