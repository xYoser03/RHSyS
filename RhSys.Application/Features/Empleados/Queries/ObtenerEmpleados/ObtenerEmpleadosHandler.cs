using AutoMapper;
using MediatR;
using RhSys.Application.DTOs;
using RhSys.Application.Interfaces;

namespace RhSys.Application.Features.Empleados.Queries.ObtenerEmpleados;

public class ObtenerEmpleadosHandler : IRequestHandler<ObtenerEmpleadosQuery, IEnumerable<EmpleadoResponseDto>>
{
    private readonly IEmpleadoRepository _repo;
    private readonly IMapper _mapper;

    public ObtenerEmpleadosHandler(IEmpleadoRepository repo, IMapper mapper)
    {
        _repo   = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<EmpleadoResponseDto>> Handle(ObtenerEmpleadosQuery request,
                                                               CancellationToken cancellationToken)
    {
        var empleados = await _repo.ObtenerTodosAsync();
        // Convierte la lista de Empleado a lista de EmpleadoResponseDto
        return _mapper.Map<IEnumerable<EmpleadoResponseDto>>(empleados);
    }
}
