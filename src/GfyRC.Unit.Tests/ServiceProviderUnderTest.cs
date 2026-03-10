using GfyRC.Service.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GfyRC.Unit.Tests;

/// <summary>
/// Service provider <see cref="ServiceProvider"/> for testing purposes.
/// </summary>
internal static class ServiceProviderUnderTest
{
    /// <summary>
    /// Creates a service provider <see cref="ServiceProvider"/> for tests.
    /// </summary>
    /// <param name="mappings">Mappings to replace registered services with test doubles.</param>
    /// <returns>Service provider.</returns>
    public static ServiceProvider Create(
        params (Type ServiceType, object Instance)[]? mappings)
    {
        var services = new ServiceCollection();
        services.RegisterAllServices();

        if (mappings is null)
        {
            return services.BuildServiceProvider();
        }

        foreach (var (service, instance) in mappings)
        {
            var descriptor = ServiceDescriptor.Singleton(service, instance);
            services.Replace(descriptor);
        }

        return services.BuildServiceProvider();
    }
}
