namespace RhSys.Application.DTOs;
public class NominaResponseDto
{
    public Guid Id { get; set; }
    public string Periodo { get; set; } = string.Empty;
    public decimal SalarioBruto { get; set; }
    public decimal Deducciones { get; set; }
    public decimal SalarioNeto { get; set; }
    public DateTime FechaGeneracion { get; set; }
}