using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using GfyRC.Application;
using GfyRC.Infrastructure;
using GfyRC.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GfyRC.Service;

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

        return services
            .RegisterAllAsSingleton<IDIMarker>(app)
            .RegisterAllAsSingleton<IDIMarker>(inf);
    }

    [RequiresUnreferencedCode(
        "This method uses reflection to find types " +
        "and may break if trimming is enabled.")]
    private static IServiceCollection RegisterAllAsSingleton<TBase>(
        this IServiceCollection services, Assembly assembly)
    {
        var implementations = assembly
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                        && typeof(TBase).IsAssignableFrom(t));

        foreach (var types in implementations)
        {
            var serviceInterface = types
                .GetInterfaces()
                .FirstOrDefault(i =>
                    i != typeof(TBase)
                    && typeof(TBase).IsAssignableFrom(i)) ?? typeof(TBase);

            services.AddSingleton(serviceInterface, types);
        }

        return services;
    }

    private static IServiceCollection Decorate<TService>(
        this IServiceCollection services,
        Func<TService, IServiceProvider, TService> decoratorFactory)
        where TService : class
    {
        var descriptor = services
            .FirstOrDefault(s => s.ServiceType == typeof(TService));

        if (descriptor is null)
        {
            return services;
        }

        services.AddSingleton<TService>(provider =>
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
