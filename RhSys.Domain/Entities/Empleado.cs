using RhSys.Domain.Enums;

namespace RhSys.Domain.Entities;

/// <summary>
/// Entidad principal del dominio. C# puro — sin ningún using de EF Core o ASP.NET.
/// Las propiedades de navegación (como Nominas) las entiende EF Core desde Infrastructure,
/// pero aquí solo son propiedades de C#.
/// </summary>
public class Empleado
{
    public Guid Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// NUNCA almacenes la contraseña en texto plano.
    /// Aquí va el hash generado por BCrypt o ASP.NET Identity.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    public decimal Salario { get; set; }

    public DateTime FechaIngreso { get; set; }

    // ── Enums ────────────────────────────────────────────────────────────────
    // Nota: los enums viven en RhSys.Domain.Enums — esta capa SÍ puede usar
    // otras partes de Domain sin problema.

    public EstadoContrato EstadoContrato { get; set; }

    public TipoContrato TipoContrato { get; set; }

    // ── Soft Delete ───────────────────────────────────────────────────────────
    // En lugar de borrar el registro, marcamos IsDeleted = true.
    // EF Core usará un Global Query Filter para ignorar estos registros
    // automáticamente en todas las consultas.

    public bool IsDeleted { get; set; } = false;

    public DateTime? DeletedAt { get; set; }

    // ── Propiedades de navegación ─────────────────────────────────────────────
    // EF Core las necesita para hacer JOINs. Desde el dominio solo son listas.

    public ICollection<Nomina> Nominas { get; set; } = new List<Nomina>();

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
