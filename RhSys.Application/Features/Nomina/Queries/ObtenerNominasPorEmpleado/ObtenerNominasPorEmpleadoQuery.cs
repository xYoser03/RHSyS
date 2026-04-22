using MediatR;
using RhSys.Application.DTOs;

namespace RhSys.Application.Features.Nomina.Queries.ObtenerNominasPorEmpleado;

public record ObtenerNominasPorEmpleadoQuery(Guid EmpleadoId) : IRequest<IEnumerable<NominaResponseDto>>;
