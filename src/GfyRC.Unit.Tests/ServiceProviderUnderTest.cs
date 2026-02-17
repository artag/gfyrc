using GfyRC.Service;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GdyRC.Unit.Tests;

internal static class ServiceProviderUnderTest
{
    public static ServiceProvider Create(
        params (Type ServiceType, object Instance)[]? mappings)
    {
        var services = new ServiceCollection();
        services.RegisterAll();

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
