using System.Net.Sockets;

namespace GfyRC.Application;

/// <summary>
/// TCP connection.
/// </summary>
public interface ITcpConnection
{
    /// <summary>
    /// Handle TCP connection.
    /// </summary>
    /// <param name="socket">The Berkeley sockets interface.</param>
    /// <param name="ct">Propagates notification that operations should be canceled.</param>
    /// <returns>Represents an asynchronous operation.</returns>
    Task Handle(Socket socket, CancellationToken ct);
}
