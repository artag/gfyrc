using System.Buffers.Text;
using System.Text;
using GfyRC.Interfaces;

namespace GfyRC.Application;

/// <summary>
/// Extracted HTTP(S) header data.
/// </summary>
/// <param name="method">Method.</param>
/// <param name="host">Target host.</param>
/// <param name="port">Target path.</param>
public readonly ref struct HttpHeaderData(
    string method,
    string host,
    int port)
{
    /// <summary>
    /// HTTP(S) method.
    /// </summary>
    public string Method { get; } = method;

    /// <summary>
    /// HTTP(S) host.
    /// </summary>
    public string Host { get; } = host;

    /// <summary>
    /// Http(S) port.
    /// </summary>
    public int Port { get; } = port;
}

/// <summary>
/// HTTP(S) request.
/// </summary>
public static class HttpRequest
{
    private const byte CharSpace = (byte)' ';

    /// <summary>
    /// Extract <see cref="HttpHeaderData"/> from HTTP(S) request.
    /// </summary>
    /// <param name="request">HTTP(S) request data.</param>
    /// <returns>Extracted HTTP(S) header data.</returns>
    /// <exception cref="GfyRCException">Invalid data in buffer.</exception>
#pragma warning disable SP2101 // Method is too long
    public static HttpHeaderData Extract(byte[] request)
#pragma warning restore SP2101 // Method is too long
    {
        var span = request.AsSpan();
        var firstLineData = FindFirstLine(span);
        var methodAndUrl = ParseMethodAndUrl(firstLineData.FirstLine);

        ReadOnlySpan<byte> host;
        int port;

        if (methodAndUrl.Method.SequenceEqual("CONNECT"u8))
        {
            var hostAndPort = ParseHostPort(methodAndUrl.Url, defaultPort: 443);
            host = hostAndPort.Host;
            port = hostAndPort.Port;
        }
        else
        {
            var headers = span.Slice(firstLineData.FirstLineEnd + 2);    // pass the first line.
            var hostAndPort = SearchHeaderHost(headers);
            host = hostAndPort.Host;
            port = hostAndPort.Port;
        }

        var m = Encoding.UTF8.GetString(methodAndUrl.Method);
        var h = Encoding.UTF8.GetString(host);
        return new HttpHeaderData(m, h, port);
    }

#pragma warning disable SP2101 // Method is too long
    private static HostAndPort SearchHeaderHost(ReadOnlySpan<byte> headers)
#pragma warning restore SP2101 // Method is too long
    {
        ReadOnlySpan<byte> host = default;
        var port = 80;
        var hostFound = false;

        var currentPos = 0;
        while (currentPos < headers.Length)
        {
            var lineEnd = headers.Slice(currentPos).IndexOf("\r\n"u8);
            if (lineEnd is -1)
            {
                break;
            }

            var line = headers.Slice(currentPos, lineEnd).Trim(CharSpace);
            if (line.StartsWith("Host:"u8))
            {
                var hostAndPort = ParseHostPort(line.Slice(5), defaultPort: 80);
                host = hostAndPort.Host;
                port = hostAndPort.Port;
                hostFound = true;
                break;
            }

            currentPos += lineEnd + 2;
        }

        if (!hostFound)
        {
           throw new GfyRCException(
                GfyRCExceptionCode.MissingHostHeader, "Missing Host header.");
        }

        return new HostAndPort(host, port);
    }

    private static FirstLineData FindFirstLine(ReadOnlySpan<byte> request)
    {
        var firstLineEnd = request.IndexOf("\r\n"u8);
        if (firstLineEnd is -1)
        {
            throw new GfyRCException(
                GfyRCExceptionCode.InvalidHttpRequest, "Invalid HTTP request.");
        }

        var firstLine = request.Slice(0, firstLineEnd).Trim(CharSpace);
        return new FirstLineData(firstLine, firstLineEnd);
    }

    private static MethodAndHost ParseMethodAndUrl(ReadOnlySpan<byte> firstLine)
    {
        var firstSpace = firstLine.IndexOf(CharSpace);
        if (firstSpace is -1)
        {
            throw new GfyRCException(
                GfyRCExceptionCode.InvalidHttpRequestFirstLine, "Invalid HTTP request first line.");
        }

        var method = firstLine.Slice(0, firstSpace);
        var host = firstLine.Slice(firstSpace + 1);
        int secondSpace = host.IndexOf(CharSpace);
        if (secondSpace is not -1)
        {
            host = host.Slice(0, secondSpace);
        }

        return new MethodAndHost(method, host);
    }

    private static HostAndPort ParseHostPort(ReadOnlySpan<byte> data, int defaultPort)
    {
        ReadOnlySpan<byte> host;
        int port;

        var colonIndex = data.IndexOf((byte)':');
        if (colonIndex is not -1)
        {
            host = data.Slice(0, colonIndex).Trim(CharSpace);
            if (!Utf8Parser.TryParse(data.Slice(colonIndex + 1).Trim(CharSpace), out port, out _))
            {
                port = defaultPort;
            }
        }
        else
        {
            host = data.Trim(CharSpace);
            port = defaultPort;
        }

        return new HostAndPort(host, port);
    }

    private readonly ref struct FirstLineData(ReadOnlySpan<byte> firstLine, int firstLineEnd)
    {
        public ReadOnlySpan<byte> FirstLine { get; } = firstLine;

        public int FirstLineEnd { get; } = firstLineEnd;
    }

    private readonly ref struct MethodAndHost(ReadOnlySpan<byte> method, ReadOnlySpan<byte> url)
    {
        public ReadOnlySpan<byte> Method { get; } = method;

        public ReadOnlySpan<byte> Url { get; } = url;
    }

    private readonly ref struct HostAndPort(ReadOnlySpan<byte> host, int port)
    {
        public ReadOnlySpan<byte> Host { get; } = host;

        public int Port { get; } = port;
    }
}
