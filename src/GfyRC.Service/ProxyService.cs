#pragma warning disable SP1002 // Follow cancellation token naming convention

using System.Net;
using System.Net.Sockets;
using GfyRC.Application;
using GfyRC.Interfaces.Logger;
using Microsoft.Extensions.Hosting;
using static GfyRC.Service.Constants;

namespace GfyRC.Service;

/// <summary>
/// Proxy service as background worker.
/// </summary>
internal class ProxyService : BackgroundService
{
    private readonly IPAddress _host;
    private readonly int _port;
    private readonly ITcpConnection _tcpConnection;
    private readonly ILog _log;

    private TcpListener? _listener;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProxyService"/> class.
    /// </summary>
    /// <param name="settings">Settings.</param>
    /// <param name="tcpConnection">TCP connection.</param>
    /// <param name="log">Log.</param>
    public ProxyService(
        Settings settings,
        ITcpConnection tcpConnection,
        ILog log)
    {
        _host = IPAddress.Loopback;
        _port = settings.Proxy.Port;
        _tcpConnection = tcpConnection;
        _log = log;
    }

    private TcpListener TcpListener =>
        LazyInitializer.EnsureInitialized(
            ref _listener,
            CreateTcpListener);

    /// <inheritdoc/>
    public override Task StartAsync(CancellationToken cancellationToken)
    {
        TcpListener.Start();
        _log.Info($"Proxy {AppName} started on {_host.ToString()}:{_port}");
        _log.Info("\nPress Ctrl+C to stop.");
        return base.StartAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public override Task StopAsync(CancellationToken cancellationToken)
    {
        TcpListener?.Stop();
        TcpListener?.Dispose();
        return base.StopAsync(cancellationToken);
    }

    /// <inheritdoc/>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
#pragma warning disable CA1031 // Do not catch general exception types
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var socket = await TcpListener.AcceptSocketAsync(stoppingToken);
                _ = _tcpConnection.Handle(socket, stoppingToken); // Fire and forget
            }
            catch (OperationCanceledException)
            {
                _log.Info($"Stopping {AppName}...");
            }
            catch (Exception ex)
            {
                _log.Error().Append("Unknown error: ").Append(ex.Message).Log();
            }
        }
#pragma warning restore CA1031 // Do not catch general exception types
    }

    private TcpListener CreateTcpListener() =>
        new TcpListener(IPAddress.Any, _port);
}

#pragma warning restore SP1002 // Follow cancellation token naming convention
