using AutoMapper;
using MediatR;
using RhSys.Application.DTOs;
using RhSys.Application.Interfaces;
using RhSys.Domain.Entities;

namespace RhSys.Application.Features.Empleados.Commands.CrearEmpleado;

public class CrearEmpleadoHandler : IRequestHandler<CrearEmpleadoCommand, EmpleadoResponseDto>
{
    private readonly IEmpleadoRepository _repo;
    private readonly IAuthService _auth;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CrearEmpleadoHandler(IEmpleadoRepository repo, IAuthService auth,
                                IUnitOfWork uow, IMapper mapper)
    {
        _repo   = repo;
        _auth   = auth;
        _uow    = uow;
        _mapper = mapper;
    }

    public async Task<EmpleadoResponseDto> Handle(CrearEmpleadoCommand request,
                                                   CancellationToken cancellationToken)
    {
        // AutoMapper copia las propiedades del DTO a la entidad
        var empleado = _mapper.Map<Empleado>(request.Dto);
        empleado.Id           = Guid.NewGuid();
        // Nunca guardes la contraseña en texto plano — siempre hasheada
        empleado.PasswordHash = _auth.HashearPassword(request.Dto.Password);

        await _repo.AgregarAsync(empleado);
        // CommitAsync guarda todos los cambios en la BD en una sola transacción
        await _uow.CommitAsync(cancellationToken);

        return _mapper.Map<EmpleadoResponseDto>(empleado);
    }
}
