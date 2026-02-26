using GfyRC.Interfaces;

namespace GfyRC.Application;

/// <summary>
/// HTTPS connection.
/// </summary>
public interface IHttpsConnection : IDIMarker
{
    /// <summary>
    /// Handle HTTPS connection.
    /// </summary>
    /// <param name="downStream">Stream from server to client.</param>
    /// <param name="upStream">Stream from client to server.</param>
    /// <param name="ct">Propagates notification that operations should be canceled.</param>
    /// <returns>Represents an asynchronous operation.</returns>
    Task Handle(Stream downStream, Stream upStream, CancellationToken ct);
}
