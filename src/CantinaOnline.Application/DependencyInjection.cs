using CantinaOnline.Application.Auth;
using CantinaOnline.Application.Behaviors;
using FluentValidation;
using CantinaOnline.Application.Carrinhos;
using Microsoft.Extensions.DependencyInjection;

namespace CantinaOnline.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<EmissorDeSessao>();
        services.AddScoped<MontadorDeCarrinho>();

        return services;
    }
}