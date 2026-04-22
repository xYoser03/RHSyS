using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace RhSys.Application;

/// <summary>
/// Registra todos los servicios de la capa Application en el contenedor de DI.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // MediatR — registra todos los Handlers del assembly automáticamente
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // AutoMapper 16.x — nueva API: AddMaps en lugar de pasar el assembly directo
        services.AddAutoMapper(cfg => cfg.AddMaps(assembly));

        // FluentValidation — registra todos los Validators del assembly
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
