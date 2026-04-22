using AutoMapper;
using MediatR;
using RhSys.Application.DTOs;
using RhSys.Application.Interfaces;

namespace RhSys.Application.Features.Empleados.Queries.ObtenerEmpleadoPorId;

public class ObtenerEmpleadoPorIdHandler : IRequestHandler<ObtenerEmpleadoPorIdQuery, EmpleadoResponseDto?>
{
    private readonly IEmpleadoRepository _repo;
    private readonly IMapper _mapper;

    public ObtenerEmpleadoPorIdHandler(IEmpleadoRepository repo, IMapper mapper)
    {
        _repo   = repo;
        _mapper = mapper;
    }

    public async Task<EmpleadoResponseDto?> Handle(ObtenerEmpleadoPorIdQuery request,
                                                    CancellationToken cancellationToken)
    {
        var empleado = await _repo.ObtenerPorIdAsync(request.Id);

        // Si no existe, devolvemos null — el controlador devolverá 404 Not Found
        if (empleado is null) return null;

        return _mapper.Map<EmpleadoResponseDto>(empleado);
    }
}
