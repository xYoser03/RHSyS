using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RhSys.Application.Interfaces;
using RhSys.Infrastructure.Persistence;
using RhSys.Infrastructure.Repositories;
using RhSys.Infrastructure.Services;

namespace RhSys.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
                                                        IConfiguration configuration)
    {
        // Registra el DbContext con SQL Server
        // La cadena de conexión viene del appsettings.json
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositorios — Scoped = una instancia por petición HTTP
        services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
        services.AddScoped<INominaRepository, NominaRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Servicios
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
