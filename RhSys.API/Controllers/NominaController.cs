using MediatR;
using Microsoft.AspNetCore.Mvc;
using RhSys.Application.DTOs;
using RhSys.Application.Features.Nomina.Commands.GenerarNomina;
using RhSys.Application.Features.Nomina.Queries.ObtenerNominasPorEmpleado;

namespace RhSys.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NominaController : ControllerBase
{
    private readonly ISender _sender;

    public NominaController(ISender sender) => _sender = sender;

    [HttpPost("generar")]
    public async Task<IActionResult> GenerarNomina([FromBody] GenerarNominaDto dto)
    {
        // GenerarNominaCommand recibe (Guid EmpleadoId, string Periodo)
        var result = await _sender.Send(new GenerarNominaCommand(dto.EmpleadoId, dto.Periodo));
        return Ok(result);
    }

    [HttpGet("{empleadoId}")]
    public async Task<IActionResult> GetByEmpleado(Guid empleadoId)
    {
        var result = await _sender.Send(new ObtenerNominasPorEmpleadoQuery(empleadoId));
        return Ok(result);
    }
}