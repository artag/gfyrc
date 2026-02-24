namespace GfyRC.Interfaces.Infrastructure;

/// <summary>
/// Outbound TCP client <see cref="IOutboundTcpClient"/> provider.
/// </summary>
public interface IOutboundTcpClientProvider : IDIMarker
{
#pragma warning disable CA1716 // Identifiers should not match keywords

    /// <summary>
    /// Create outbound TCP client <see cref="IOutboundTcpClient"/>.
    /// </summary>
    /// <returns>Outbound TCP client.</returns>
    IOutboundTcpClient Get();

#pragma warning restore CA1716 // Identifiers should not match keywords
}
