using Microsoft.EntityFrameworkCore;
using RhSys.Domain.Entities;

namespace RhSys.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Nomina> Nominas => Set<Nomina>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Empleado ──────────────────────────────────────────────────────────
        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Apellido).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique(); // email único en BD
            entity.Property(e => e.Salario).HasColumnType("decimal(18,2)");

            // Global Query Filter — filtra automáticamente los soft-deleted
            // Cada vez que hagas _context.Empleados.ToListAsync(), EF Core
            // agrega WHERE IsDeleted = 0 automáticamente
            entity.HasQueryFilter(e => !e.IsDeleted);
        });

        // ── Nomina ────────────────────────────────────────────────────────────
        modelBuilder.Entity<Nomina>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.SalarioBruto).HasColumnType("decimal(18,2)");
            entity.Property(n => n.Deduccion).HasColumnType("decimal(18,2)");
            entity.Property(n => n.SalarioNeto).HasColumnType("decimal(18,2)");
            entity.Property(n => n.Periodo).IsRequired().HasMaxLength(10);

            // Relación: un Empleado tiene muchas Nominas
            entity.HasOne(n => n.Empleado)
                  .WithMany(e => e.Nominas)
                  .HasForeignKey(n => n.EmpleadoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ── RefreshToken ──────────────────────────────────────────────────────
        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Token).IsRequired();

            entity.HasOne(r => r.Empleado)
                  .WithMany(e => e.RefreshTokens)
                  .HasForeignKey(r => r.EmpleadoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
