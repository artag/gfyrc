using GfyRC.Interfaces;

namespace GfyRC.Application;

/// <summary>
/// Handshake on HTTPS connection.
/// </summary>
public interface IHttpsHandshake : IDIMarker
{
    /// <summary>
    /// Fragment input data to random chunks.
    /// </summary>
    /// <param name="data">Input data.</param>
    /// <returns>Fragmented data.</returns>
    public byte[] FragmentData(byte[] data);
}
