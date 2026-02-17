namespace GfyRC.Interfaces;

/// <summary>
/// Command. Fragment input data to random chunks.
/// </summary>
public interface IFragmentDataCommand : IDIMarker
{
    /// <summary>
    /// Fragment input data to random chunks.
    /// </summary>
    /// <param name="data">Input data.</param>
    /// <returns>Fragmented data.</returns>
    public byte[] Execute(byte[] data);
}
