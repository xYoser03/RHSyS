namespace RhSys.Domain.Exceptions;

/// <summary>
/// Se lanza cuando un empleado no cumple las condiciones para una operación.
/// Por ejemplo: intentar generar nómina a un empleado con contrato Terminado.
/// </summary>
public class EmpleadoNoElegibleException : Exception
{
    // Constructor simple: recibe el Id del empleado y arma el mensaje automáticamente.
    // "base(...)" llama al constructor de la clase padre (Exception) con ese mensaje.
    public EmpleadoNoElegibleException(Guid empleadoId)
        : base($"El empleado con Id '{empleadoId}' no es elegible para esta operación.") { }

    // Constructor alternativo: cuando quieres especificar el motivo exacto.
    public EmpleadoNoElegibleException(Guid empleadoId, string motivo)
        : base($"El empleado con Id '{empleadoId}' no es elegible: {motivo}") { }
}
