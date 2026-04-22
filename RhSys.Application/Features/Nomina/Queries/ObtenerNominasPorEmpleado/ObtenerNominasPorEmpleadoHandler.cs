using AutoMapper;
using MediatR;
using RhSys.Application.DTOs;
using RhSys.Application.Interfaces;

namespace RhSys.Application.Features.Nomina.Queries.ObtenerNominasPorEmpleado;

public class ObtenerNominasPorEmpleadoHandler
    : IRequestHandler<ObtenerNominasPorEmpleadoQuery, IEnumerable<NominaResponseDto>>
{
    private readonly INominaRepository _repo;
    private readonly IMapper _mapper;

    public ObtenerNominasPorEmpleadoHandler(INominaRepository repo, IMapper mapper)
    {
        _repo   = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<NominaResponseDto>> Handle(
        ObtenerNominasPorEmpleadoQuery request, CancellationToken cancellationToken)
    {
        var nominas = await _repo.ObtenerPorEmpleadoAsync(request.EmpleadoId);
        return _mapper.Map<IEnumerable<NominaResponseDto>>(nominas);
    }
}
