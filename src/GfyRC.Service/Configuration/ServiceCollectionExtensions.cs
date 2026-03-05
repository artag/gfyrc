using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using GfyRC.Application;
using GfyRC.Infrastructure;
using GfyRC.Interfaces;
using GfyRC.Logger.ZeroLog;
using Microsoft.Extensions.DependencyInjection;

namespace GfyRC.Service.Configuration;

/// <summary>
/// Extension methods for <see cref="IServiceCollection"/>.
/// </summary>
internal static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register all instances with interfaces <see cref="IDIMarker"/>.
    /// </summary>
    /// <param name="services">Collection of service descriptors.</param>
    /// <returns>Collection of service descriptors with registered instances.</returns>
    [RequiresUnreferencedCode(
        "Calls RegisterAllAsSingleton<TBase>(Assembly)")]
    public static IServiceCollection RegisterAll(
        this IServiceCollection services)
    {
        var app = typeof(AssemblyApplicationMarker).Assembly;
        var inf = typeof(AssemblyInfrastructureMarker).Assembly;
        var log = typeof(AssemblyLoggerZeroLogMarker).Assembly;

        return services
            .RegisterAllAsSingleton<IDIMarker>(app)
            .RegisterAllAsSingleton<IDIMarker>(inf)
            .RegisterAllAsSingleton<IDIMarker>(log);
    }

    [RequiresUnreferencedCode(
        "This method uses reflection to find types " +
        "and may break if trimming is enabled.")]
    private static IServiceCollection RegisterAllAsSingleton<TBase>(
        this IServiceCollection services, Assembly assembly)
    {
        var baseType = typeof(TBase);
        var implementations = assembly
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                        && baseType.IsAssignableFrom(t));

        Console.WriteLine($"--- Регистрация сервисов {assembly.GetName().Name} ---");

        foreach (var type in implementations)
        {
            var serviceInterface = type
                .GetInterfaces()
                .FirstOrDefault(i =>
                    i != baseType
                    && baseType.IsAssignableFrom(i)) ?? baseType;

            Console.WriteLine($"[DI] {serviceInterface.Name} -> {type.Name}");

            services.AddSingleton(serviceInterface, type);
        }

        return services;
    }

    private static IServiceCollection Decorate<TService>(
        this IServiceCollection services,
        Func<TService, IServiceProvider, TService> decoratorFactory)
        where TService : class
    {
        var descriptor = services.FirstOrDefault(s => s.ServiceType == typeof(TService));

        if (descriptor is null)
        {
            return services;
        }

        services.AddSingleton(provider =>
        {
            var implementation = (TService)provider.CreateInstance(descriptor);
            return decoratorFactory(implementation, provider);
        });

        return services;
    }

    private static object CreateInstance(
        this IServiceProvider provider, ServiceDescriptor descriptor)
    {
        if (descriptor.ImplementationInstance is not null)
        {
            return descriptor.ImplementationInstance;
        }

        if (descriptor.ImplementationFactory is not null)
        {
            return descriptor.ImplementationFactory(provider);
        }

        return ActivatorUtilities.GetServiceOrCreateInstance(
            provider, descriptor.ImplementationType!);
    }
}
