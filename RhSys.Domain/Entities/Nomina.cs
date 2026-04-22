// en el public se define primero el tipo de  variable y luego el nombre de la variable
// public tipo nombre { get; set; }

namespace RhSys.Domain.Entities;


public class Nomina
{
    public Guid Id { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Monto { get; set; }

    public Guid EmpleadoId { get; set; }

    public Empleado Empleado { get; set; } = null!; //el null! es para que no se queje de que no se inicializa

    public string Periodo { get; set; } = string.Empty;

    public decimal SalarioBruto { get; set; }

    public decimal SalarioNeto { get; set; }

    public decimal Deduccion { get; set; }

      
}