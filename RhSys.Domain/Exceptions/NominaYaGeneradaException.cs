namespace RhSys.Domain.Exceptions;

/// <summary>
/// Se lanza cuando se intenta generar una nómina para un período ya procesado.
/// </summary>
public class NominaYaGeneradaException : Exception
{
    public NominaYaGeneradaException(Guid empleadoId, string periodo)
        : base($"Ya se ha generado una nómina para el empleado con Id '{empleadoId}' en el período '{periodo}'.") { }
}