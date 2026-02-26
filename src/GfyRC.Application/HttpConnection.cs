namespace GfyRC.Application;

/// <summary>
/// HTTP connection.
/// </summary>
public class HttpConnection : IHttpConnection
{
    /// <inheritdoc/>
    public ValueTask Handle(
        byte[] buffer,
        int bytesRead,
        Stream upStream,
        CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(upStream);
        return upStream.WriteAsync(buffer.AsMemory(0, bytesRead), ct);
    }
}
