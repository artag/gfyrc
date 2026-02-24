namespace GfyRC.Utils;

/// <summary>
/// Extensions methods for <see cref="string"/>.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Indicates whether the specified string is null or an empty string ("").
    /// </summary>
    /// <param name="value">The string to test.</param>
    /// <returns>
    /// true if the <paramref name="value"/> parameter is null or an empty string ("");<br/>
    /// otherwise, false.
    /// </returns>
    public static bool IsNullOrEmpty(this string? value) =>
        string.IsNullOrEmpty(value);

    /// <summary>
    /// Indicates whether a specified string is null, empty,
    /// or consists only of white-space characters.
    /// </summary>
    /// <param name="value">The string to test.</param>
    /// <returns>
    /// true if the <paramref name="value"/> parameter is null or Empty,
    /// or if <paramref name="value"/> consists exclusively of white-space characters.
    /// </returns>
    public static bool IsNullOrWhiteSpace(this string? value) =>
        string.IsNullOrWhiteSpace(value);

    /// <summary>
    /// Indicates whether the specified string is NOT null or NOT an empty string ("").
    /// </summary>
    /// <param name="value">The string to test.</param>
    /// <returns>
    /// true if the <paramref name="value"/> parameter is NOT null
    /// or NOT an empty string ("");<br/>
    /// otherwise, false.
    /// </returns>
    public static bool IsNotNullOrEmpty(this string? value) =>
        !string.IsNullOrEmpty(value);

    /// <summary>
    /// Indicates whether a specified string is NOT null, is NOT empty,
    /// or NOT consists only of white-space characters.
    /// </summary>
    /// <param name="value">The string to test.</param>
    /// <returns>
    /// true if the <paramref name="value"/> parameter is NOT null or NOT Empty,
    /// or if <paramref name="value"/> NOT consists exclusively of white-space characters.
    /// </returns>
    public static bool IsNotNullOrWhiteSpace(this string? value) =>
        !string.IsNullOrWhiteSpace(value);

    /// <summary>
    /// Determines whether two specified String objects have the same value
    /// with <see cref="StringComparison.OrdinalIgnoreCase"/>.
    /// </summary>
    /// <param name="a">The first string to compare, or null.</param>
    /// <param name="b">The second string to compare, or null.</param>
    /// <returns>
    /// true if the value of <paramref name="a"/> is the same
    /// as the value of <paramref name="b"/>;<br/>
    /// otherwise, false.<br/>
    /// If both <paramref name="a"/> and <paramref name="b"/> are null,
    /// the method returns true.
    /// </returns>
    public static bool EqualsIgnoreCase(this string? a, string? b) =>
        a?.Equals(b, StringComparison.OrdinalIgnoreCase) ?? (b is null);

    /// <summary>
    /// Determines whether this span and the specified other span have the same
    /// characters when compared with <see cref="StringComparison.OrdinalIgnoreCase"/>.
    /// </summary>
    /// <param name="a">The source span.</param>
    /// <param name="b">The value to compare with the source span.</param>
    /// <returns>true if equal, false otherwise.</returns>
    public static bool EqualsIgnoreCase(this ReadOnlySpan<char> a, ReadOnlySpan<char> b) =>
        a.Equals(b, StringComparison.OrdinalIgnoreCase);
}
