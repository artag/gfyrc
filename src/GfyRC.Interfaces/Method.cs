using System.Globalization;

namespace GfyRC.Interfaces;

/// <summary>
/// Helpers for methods calling.
/// </summary>
public static class Method
{
    /// <summary>
    /// Try call the method with exception handling.
    /// </summary>
    /// <typeparam name="T">Returned value type.</typeparam>
    /// <param name="code">Exception code.</param>
    /// <param name="errorMessage">Error message.</param>
    /// <param name="func">Calling method.</param>
    /// <returns>Returned value.</returns>
    /// <exception cref="GfyRCException">Service exception.</exception>
    public static T Try<T>(
        GfyRCExceptionCode code, Func<string> errorMessage, Func<T> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        ArgumentNullException.ThrowIfNull(errorMessage);

        try
        {
            return func();
        }
        catch (Exception ex)
        {
            var msg = GetErrorMessage(errorMessage, ex.Message);
            throw new GfyRCException(code, msg);
        }
    }

    /// <summary>
    /// Try call the method with exception handling.
    /// </summary>
    /// <typeparam name="T">Returned value type.</typeparam>
    /// <param name="code">Exception code.</param>
    /// <param name="errorMessage">Error message.</param>
    /// <param name="func">Calling method.</param>
    /// <returns>Returned value.</returns>
    /// <exception cref="GfyRCException">Service exception.</exception>
    public static async Task<T> Try<T>(
        GfyRCExceptionCode code, Func<string> errorMessage, Func<Task<T>> func)
    {
        ArgumentNullException.ThrowIfNull(func);
        ArgumentNullException.ThrowIfNull(errorMessage);

        try
        {
            return await func();
        }
        catch (Exception ex)
        {
            var msg = GetErrorMessage(errorMessage, ex.Message);
            throw new GfyRCException(code, msg);
        }
    }

    private static string GetErrorMessage(
        Func<string> lazyMessage, string details) =>
        string.Format(CultureInfo.InvariantCulture, "{0}.\n{1}", lazyMessage(), details);
}
