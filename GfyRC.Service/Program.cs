using System.Buffers;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace GfyRC.Service;

internal class Program
{
    const int Port = 8882;
    const int BufferSize = 8192;

    static async Task Main(string[] args)
    {
        var host = IPAddress.Loopback;

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (s, e) =>
        {
            Console.WriteLine("\nCancel signal received. Shutting down...");
            e.Cancel = true;
            cts.Cancel();
        };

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
                    async () => await HandleClient(browserClient, cts.Token), cts.Token);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    static async Task HandleClient(TcpClient browserClient, CancellationToken ct)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(8192);
        try
        {
            await using NetworkStream browserStream = browserClient.GetStream();

            var bytesRead = await browserStream.ReadAsync(buffer, 0, buffer.Length, ct);
            if (bytesRead < 1)
                return;

            var header = Encoding.ASCII.GetString(buffer, 0, bytesRead);
            var firstLine = header.Split('\n')[0].Trim();
            if (string.IsNullOrEmpty(firstLine))
                return;

            var match = Regex.Match(firstLine, @"(?<method>CONNECT|GET|POST|PUT|DELETE) (?:http://)?(?<host>[^/:\s]+):?(?<port>\d+)?(?<path>\S+)?", RegexOptions.IgnoreCase);
            if (!match.Success)
                return;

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
                await serverClient.ConnectAsync(targetHost, targetPort, ct);

                await using var serverStream = serverClient.GetStream();

                if (method == "CONNECT")
                {
                    var okResponse = Encoding.ASCII.GetBytes("HTTP/1.1 200 Connection Established\r\n\r\n");
                    await browserStream.WriteAsync(okResponse, 0, okResponse.Length, ct);
                    await browserStream.FlushAsync(ct);
                }
                else
                {
                    await serverStream.WriteAsync(buffer, 0, bytesRead, ct);
                }

                var clientToServer = browserStream.CopyToAsync(serverStream, ct);
                var serverToClient = serverStream.CopyToAsync(browserStream, ct);

                await Task.WhenAny(clientToServer, serverToClient);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Connection to {targetHost} failed: {ex.Message}");
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
            browserClient?.Dispose();
        }
    }
}
