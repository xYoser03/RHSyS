namespace RhSys.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; set; }

    public string Token { get; set; } = string.Empty;

    public Guid EmpleadoId { get; set; }

    public Empleado Empleado { get; set; } = null!;

    public DateTime FechaExpiracion { get; set; }

    public bool IsActive { get; set; } = true;
}