using MediatR;
using RhSys.Application.DTOs;

namespace RhSys.Application.Features.Nomina.Commands.GenerarNomina;

public record GenerarNominaCommand(Guid EmpleadoId, string Periodo) : IRequest<NominaResponseDto>;
