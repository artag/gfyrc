using GfyRC.Application;
using GfyRC.Infrastructure;
using GfyRC.Interfaces.Infrastructure;
using GfyRC.Interfaces.Logger;
using GfyRC.Logger.ZeroLog;
using Microsoft.Extensions.DependencyInjection;

namespace GfyRC.Service.Configuration;

/// <summary>
/// Services registration in DI.
/// </summary>
internal static class ServicesRegistration
{
    /// <summary>
    /// Register all application services in DI.
    /// </summary>
    /// <param name="services">Collection of service descriptors.</param>
    /// <returns>Collection of service descriptors with registered instances.</returns>
    public static IServiceCollection RegisterAllServices(
        this IServiceCollection services) =>
        services
            .RegisterApplication()
            .RegisterInfrastructure()
            .RegisterLogger();

    private static IServiceCollection RegisterApplication(
        this IServiceCollection services) =>
        services
            .AddSingleton<IHttpConnection, HttpConnection>()
            .AddSingleton<IHttpsConnection, HttpsConnection>()
            .AddSingleton<ITcpConnection, TcpConnection>()
            .AddSingleton<ITlsHandshake, TlsHandshake>();

    private static IServiceCollection RegisterInfrastructure(
        this IServiceCollection services) =>
        services
            .AddSingleton<IInboundTcpClient, InboundTcpClient>()
            .AddSingleton<IInboundTcpClientProvider, InboundTcpClientProvider>()
            .AddSingleton<IOutboundTcpClient, OutboundTcpClient>()
            .AddSingleton<IOutboundTcpClientProvider, OutboundTcpClientProvider>()
            .AddSingleton<IRandomGenerator, RandomGenerator>();

    private static IServiceCollection RegisterLogger(
        this IServiceCollection services) =>
        services
            .AddSingleton<ILog, ZeroLogAdapter>();
}
