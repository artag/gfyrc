namespace GfyRC.Interfaces.Infrastructure;

/// <summary>
/// Random generator.
/// </summary>
public interface IRandomGenerator : IDIMarker
{
    /// <summary>
    /// Generates a random integer between a specified inclusive lower bound
    /// and a specified exclusive upper bound.
    /// </summary>
    /// <param name="fromInclusive">The inclusive lower bound of the random range.</param>
    /// <param name="toExclusive">The exclusive upper bound of the random range.</param>
    /// <returns>A random integer.</returns>
    int GetRandomInt(int fromInclusive, int toExclusive);
}
