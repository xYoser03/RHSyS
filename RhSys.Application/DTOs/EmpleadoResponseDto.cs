namespace RhSys.Application.DTOs;

public class EmpleadoResponseDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal Salario { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string EstadoContrato { get; set; } = string.Empty;
    public string TipoContrato { get; set; } = string.Empty;
}
