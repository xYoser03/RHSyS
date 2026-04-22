using MediatR;
using Microsoft.AspNetCore.Mvc;
using RhSys.Application.DTOs;
using RhSys.Application.Features.Empleados.Commands.CrearEmpleado;
using RhSys.Application.Features.Empleados.Commands.EliminarEmpleado;
using RhSys.Application.Features.Empleados.Queries.ObtenerEmpleados;
using RhSys.Application.Features.Empleados.Queries.ObtenerEmpleadoPorId;

namespace RhSys.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadosController : ControllerBase
{
    private readonly ISender _sender;

    public EmpleadosController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _sender.Send(new ObtenerEmpleadosQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _sender.Send(new ObtenerEmpleadoPorIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CrearEmpleadoDto dto)
    {
        var result = await _sender.Send(new CrearEmpleadoCommand(dto));
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _sender.Send(new EliminarEmpleadoCommand(id));
        return NoContent(); // HTTP 204 — operación exitosa sin contenido que devolver
    }
}