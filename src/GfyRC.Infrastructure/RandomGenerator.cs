using System.Security.Cryptography;
using GfyRC.Interfaces.Infrastructure;

namespace GfyRC.Infrastructure;

/// <summary>
/// Random generator.
/// </summary>
public class RandomGenerator : IRandomGenerator
{
    /// <inheritdoc/>
    public int GetRandomInt(int fromInclusive, int toExclusive) =>
        RandomNumberGenerator.GetInt32(fromInclusive, toExclusive);
}
