using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using GfyRC.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GfyRC.Service;

internal class Program
{
    const int Port = 8882;
    const int BufferSize = 8192;

    [RequiresUnreferencedCode(
        "Calls GfyRC.Service.ServiceCollectionExtensions.RegisterAll()")]
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        services.RegisterAll();
        var provider = services.BuildServiceProvider();
        await using var disposableProvider = provider.ConfigureAwait(false);

        var host = IPAddress.Loopback;

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) =>
        {
            Console.WriteLine("\nCancel signal received. Shutting down...");
            e.Cancel = true;
            cts.Cancel();
        };

        var fragmentData = provider.GetRequiredService<IFragmentDataCommand>();

        var listener = new TcpListener(host, Port);
        listener.Start();

        Console.WriteLine($"Proxy GFYRC started on {host.ToString()}:{Port}...");
        Console.WriteLine("\nPress Ctrl+C to stop.");

        try
        {
            while (!cts.IsCancellationRequested)
            {
                var browserClient = await listener.AcceptTcpClientAsync(cts.Token);
                _ = Task.Run(
                    async () =>
                    {
                        await HandleClient(browserClient, fragmentData, cts.Token);
                    },
                    cts.Token);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    static async Task HandleClient(
        TcpClient browserClient,
        IFragmentDataCommand fragmentData,
        CancellationToken ct)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(1500);
        try
        {
            await using NetworkStream browserStream = browserClient.GetStream();

            var bytesRead = await browserStream
                .ReadAsync(buffer, ct)
                .ConfigureAwait(false);

            if (bytesRead < 1)
            {
                return;
            }

            var header = Encoding.ASCII.GetString(buffer, 0, bytesRead);
            var firstLine = header.Split('\n')[0].Trim();
            if (string.IsNullOrEmpty(firstLine))
            {
                return;
            }

            var match = Regex.Match(
                firstLine,
                @"(?<method>CONNECT|GET|POST|PUT|DELETE) (?:http://)?(?<host>[^/:\s]+):?(?<port>\d+)?(?<path>\S+)?", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                return;
            }

            var method = match.Groups["method"].Value.ToUpper();
            var targetHost = match.Groups["host"].Value;
            var path = match.Groups["path"].Value;
            int targetPort = int.TryParse(match.Groups["port"].Value, out var p) ? p : (method == "CONNECT" ? 443 : 80);

            if (method == "CONNECT")
                Console.WriteLine($"[HTTPS] Connecting to: {targetHost}:{targetPort}");
            else
                Console.WriteLine($"[HTTP] Connecting to: {method} {targetHost}{path}");


            try
            {
                using var serverClient = new TcpClient();
                await serverClient
                        .ConnectAsync(targetHost, targetPort, ct)
                        .ConfigureAwait(false);

                await using var serverStream = serverClient.GetStream();

                if (method is "CONNECT")
                {
                    await HandleHttpsConnection(browserStream, serverStream, fragmentData, ct);
                }
                else
                {
                    await HandleHttpConnection(buffer, bytesRead, serverStream, ct).ConfigureAwait(false);
                }

                var clientToServer = browserStream.CopyToAsync(serverStream, ct);
                var serverToClient = serverStream.CopyToAsync(browserStream, ct);

                await Task.WhenAny(clientToServer, serverToClient).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"[ERROR] Connection to {targetHost} failed: {ex.Message}");
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
            browserClient?.Dispose();
        }
    }

    private static async Task HandleHttpsConnection(
        NetworkStream browserStream, NetworkStream serverStream, IFragmentDataCommand fragmentData, CancellationToken ct)
    {
        var okResponse = Encoding.ASCII.GetBytes("HTTP/1.1 200 Connection Established\r\n\r\n");
        await browserStream.WriteAsync(okResponse, ct).ConfigureAwait(false);
        await browserStream.FlushAsync(ct).ConfigureAwait(false);
        await HandleInitialTlsData(browserStream, serverStream, fragmentData, ct);
    }

    private static async Task HandleInitialTlsData(
        NetworkStream browserStream, NetworkStream serverStream, IFragmentDataCommand fragmentData, CancellationToken ct)
    {
        var headBuf = ArrayPool<byte>.Shared.Rent(5);
        var dataBuf = ArrayPool<byte>.Shared.Rent(2048);
        try
        {
            await browserStream.ReadExactlyAsync(headBuf.AsMemory(0, 5), ct);
            var dataRead = await browserStream.ReadAsync(dataBuf.AsMemory(0, 2048), ct);
            var processed = fragmentData.Execute(dataBuf.AsSpan(0, dataRead).ToArray());
            await serverStream.WriteAsync(processed, ct).ConfigureAwait(false);
            await serverStream.FlushAsync(ct).ConfigureAwait(false);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(headBuf);
            ArrayPool<byte>.Shared.Return(dataBuf);
        }
    }

    private static async Task HandleHttpConnection(
        byte[] buffer,
        int bytesRead,
        NetworkStream serverStream,
        CancellationToken ct)
    {
        await serverStream.WriteAsync(buffer.AsMemory(0, bytesRead), ct).ConfigureAwait(false);
    }
}
