using AutoMapper;
using MediatR;
using RhSys.Application.DTOs;
using RhSys.Application.Interfaces;
using RhSys.Domain.Entities;
using RhSys.Domain.Enums;
using RhSys.Domain.Exceptions;

namespace RhSys.Application.Features.Nomina.Commands.GenerarNomina;

public class GenerarNominaHandler : IRequestHandler<GenerarNominaCommand, NominaResponseDto>
{
    private readonly IEmpleadoRepository _empleadoRepo;
    private readonly INominaRepository _nominaRepo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public GenerarNominaHandler(IEmpleadoRepository empleadoRepo, INominaRepository nominaRepo,
                                IUnitOfWork uow, IMapper mapper)
    {
        _empleadoRepo = empleadoRepo;
        _nominaRepo   = nominaRepo;
        _uow          = uow;
        _mapper       = mapper;
    }

    public async Task<NominaResponseDto> Handle(GenerarNominaCommand request,
                                                CancellationToken cancellationToken)
    {
        var empleado = await _empleadoRepo.ObtenerPorIdAsync(request.EmpleadoId)
            ?? throw new KeyNotFoundException($"Empleado {request.EmpleadoId} no encontrado.");

        // Regla de negocio: solo generamos nómina a empleados activos
        if (empleado.EstadoContrato != EstadoContrato.Activo)
            throw new EmpleadoNoElegibleException(request.EmpleadoId, "El contrato no está activo.");

        // Regla de negocio: no generar nómina duplicada para el mismo período
        var existente = await _nominaRepo.ObtenerPorPeriodoAsync(request.EmpleadoId, request.Periodo);
        if (existente is not null)
            throw new NominaYaGeneradaException(request.EmpleadoId, request.Periodo);

        // Cálculo simple: 10% de deducciones (IMSS, ISR, etc.)
        var deducciones  = empleado.Salario * 0.10m;
        var salarioNeto  = empleado.Salario - deducciones;

        var nomina = new Domain.Entities.Nomina
        {
            Id              = Guid.NewGuid(),
            EmpleadoId      = request.EmpleadoId,
            Periodo         = request.Periodo,
            SalarioBruto    = empleado.Salario,
            Deduccion       = deducciones,
            SalarioNeto     = salarioNeto,
            Fecha           = DateTime.UtcNow
        };

        await _nominaRepo.AgregarAsync(nomina);
        await _uow.CommitAsync(cancellationToken);

        return _mapper.Map<NominaResponseDto>(nomina);
    }
}
