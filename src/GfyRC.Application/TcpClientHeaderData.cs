using System.Text;
using System.Text.RegularExpressions;

namespace GfyRC.Application;

/// <summary>
/// TCP client message header data.
/// </summary>
/// <param name="Method">Method.</param>
/// <param name="TargetHost">Target host.</param>
/// <param name="TargetPort">Target path.</param>
/// <param name="FullRequestUrl">Full request URL.</param>
public record struct HeaderData(
    string Method,
    string TargetHost,
    int TargetPort,
    string FullRequestUrl);

/// <summary>
/// TCP client message header data.
/// </summary>
public static class TcpClientHeaderData
{
    /// <summary>
    /// Extract data from TCP client message header.
    /// </summary>
    /// <param name="buffer">Buffer with data.</param>
    /// <param name="bytesRead">Bytes read count.</param>
    /// <returns>TCP client message header data.</returns>
    public static HeaderData? Extract(byte[] buffer, int bytesRead)
    {
        var header = Encoding.ASCII.GetString(buffer, 0, bytesRead);
        var firstLine = header.Split('\n')[0].Trim();
        if (string.IsNullOrEmpty(firstLine))
        {
            return null;
        }

        var match = Regex.Match(
            firstLine,
            @"(?<method>CONNECT|GET|POST|PUT|DELETE) (?:http://)?(?<host>[^/:\s]+):?(?<port>\d+)?(?<path>\S+)?",
            RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            return null;
        }

        var method = match.Groups["method"].Value.ToUpper();
        var targetHost = match.Groups["host"].Value;
        var path = match.Groups["path"].Value;
        var targetPort = int.TryParse(match.Groups["port"].Value, out var p) ? p : (method == "CONNECT" ? 443 : 80);

        return new HeaderData(method, targetHost, targetPort, path);
    }

    /*
    public static HeaderData? Execute(byte[] buffer)
    {
        // Разделяем данные на строки по \r\n
        // В C# удобнее сначала найти индекс первой строки
        var dataSpan = buffer.AsSpan();
        int firstLineEnd = dataSpan.IndexOf(Encoding.ASCII.GetBytes("\r\n"));
        if (firstLineEnd == -1)
            return null;

        var firstLine = dataSpan.Slice(0, firstLineEnd);
        var parts = firstLine.ToString().Split(' '); // method, url, version

        byte[] method = Encoding.ASCII.GetBytes(parts[0]);
        string url = parts[1];
        byte[] host;
        int port;

        if (parts[0].Equals("CONNECT", StringComparison.OrdinalIgnoreCase))
        {
            var hostPort = url.Split(':');
            host = Encoding.ASCII.GetBytes(hostPort[0]);
            port = hostPort.Length > 1 ? int.Parse(hostPort[1]) : 443;
        }
        else
        {
            // Ищем заголовок "Host: " среди всех строк
            string fullRequest = Encoding.ASCII.GetString(buffer);
            string[] headers = fullRequest.Split(new[] { "\r\n" }, StringSplitOptions.None);

            string hostHeader = headers.FirstOrDefault(h => h.StartsWith("Host: ", StringComparison.OrdinalIgnoreCase));
            if (hostHeader == null)
                return null;

            var hostPort = hostHeader.Substring(6).Split(':');
            host = Encoding.ASCII.GetBytes(hostPort[0]);
            port = hostPort.Length > 1 ? int.Parse(hostPort[1]) : 80;
        }

        return new TcpClientHeaderData(
            Encoding.UTF8.GetString(method),
            Encoding.UTF8.GetString(host),
            "",
            port);
    }
    */
}
