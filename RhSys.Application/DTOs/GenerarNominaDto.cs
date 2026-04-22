namespace RhSys.Application.DTOs;

/// <summary>
/// DTO para enviar desde el cliente al generar una nómina.
/// </summary>
public class GenerarNominaDto
{
    public Guid EmpleadoId { get; set; }
    public string Periodo { get; set; } = string.Empty; // Ej: "2025-03"
}
