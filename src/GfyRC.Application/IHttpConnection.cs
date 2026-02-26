using GfyRC.Interfaces;

namespace GfyRC.Application;

/// <summary>
/// HTTP connection.
/// </summary>
public interface IHttpConnection : IDIMarker
{
    /// <summary>
    /// Handle HTTP connection.
    /// </summary>
    /// <param name="buffer">Buffer with data.</param>
    /// <param name="bytesRead">Bytes read count.</param>
    /// <param name="upStream">Stream from client to server.</param>
    /// <param name="ct">Propagates notification that operations should be canceled.</param>
    /// <returns>An awaitable result of an asynchronous operation.</returns>
    ValueTask Handle(byte[] buffer, int bytesRead, Stream upStream, CancellationToken ct);
}
