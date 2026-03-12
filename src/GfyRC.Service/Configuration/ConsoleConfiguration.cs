#if WINDOWS

using System.Runtime.InteropServices;

namespace GfyRC.Service.Configuration;

/// <summary>
/// Console configuration.
/// </summary>
internal static class ConsoleConfiguration
{
    /// <summary>
    /// Enable ANSI support in legacy Windows console.
    /// </summary>
    /// <remarks>
    /// To prevent printing symbols in console like '[0m'.
    /// </remarks>
    public static void EnableAnsiSupportInWindowsConsole()
    {
        // STD_OUTPUT_HANDLE
        var handle = GetStdHandle(-11);
        if (GetConsoleMode(handle, out uint mode))
        {
            // ENABLE_VIRTUAL_TERMINAL_PROCESSING
            SetConsoleMode(handle, mode | 0x0004);
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll")]
        static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [DllImport("kernel32.dll")]
        static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);
    }
}

#endif
