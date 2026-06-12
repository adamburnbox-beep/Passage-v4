using Avalonia;
using Avalonia.Headless;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace Passage.App;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        // Suppress non-fatal GLib/GIO module warnings before any toolkit code runs.
        SuppressGlibWarnings();

        try
        {
            bool forceGui = args.Contains("--force-gui");
            bool explicitHeadless = args.Contains("--headless");

            // Explicit headless mode always wins when the user asks for it.
            if (explicitHeadless)
            {
                Console.WriteLine("Starting in headless mode (--headless)...");
                BuildHeadlessApp().StartWithClassicDesktopLifetime(args);
                return;
            }

            // Decide whether a display server is available to host a GUI.
            string? waylandDisplay = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");
            string? xDisplay = Environment.GetEnvironmentVariable("DISPLAY");
            bool hasDisplay = !string.IsNullOrEmpty(xDisplay) || !string.IsNullOrEmpty(waylandDisplay);

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Console.WriteLine("Linux environment:");
                Console.WriteLine($"  WAYLAND_DISPLAY: {waylandDisplay ?? "(not set)"}");
                Console.WriteLine($"  DISPLAY: {xDisplay ?? "(not set)"}");
            }

            bool shouldAttemptGui = forceGui || !RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || hasDisplay;

            if (!shouldAttemptGui)
            {
                Console.WriteLine("No display server detected. Use --headless to run without a GUI.");
                Environment.ExitCode = 1;
                return;
            }

            if (forceGui)
                Console.WriteLine("GUI mode requested (--force-gui). Starting...");
            else
                Console.WriteLine("Display server detected. Starting GUI...");

            StartGui(args);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error starting application: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
            Environment.ExitCode = 1;
        }
    }

    /// <summary>
    /// Start the Avalonia GUI. On Linux we ensure the X11 display is actually
    /// alive, and if it is not (for example because XWayland died and left a
    /// stale lock/socket on COSMIC), we clean up the stale state and start a
    /// fresh XWayland instance. Avalonia 12 only supports X11 on Linux, so
    /// this is required for the GUI to open on a Wayland-only session where
    /// XWayland is not running.
    /// </summary>
    private static void StartGui(string[] args)
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            EnsureX11Ready();
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>
    /// Ensures the X11 display referenced by DISPLAY is ready. If it is not,
    /// detects stale XWayland lock/socket files, removes them, and starts a
    /// new XWayland instance for this display.
    /// </summary>
    private static void EnsureX11Ready()
    {
        string? display = Environment.GetEnvironmentVariable("DISPLAY");
        if (string.IsNullOrEmpty(display))
        {
            throw new InvalidOperationException("DISPLAY environment variable is not set. Cannot start GUI.");
        }

        // Give an already-running X server a brief moment to become ready.
        if (WaitForX11Ready(TimeSpan.FromSeconds(2)))
        {
            return;
        }

        Console.WriteLine($"X display {display} is not responding. Checking for stale XWayland state...");

        if (!TryParseDisplayNumber(display, out int displayNumber))
        {
            throw new InvalidOperationException($"Cannot parse DISPLAY value '{display}'.");
        }

        bool cleaned = CleanupStaleXState(displayNumber);
        if (cleaned)
        {
            Console.WriteLine("Cleaned up stale XWayland lock/socket.");
        }

        // Try to start XWayland. If it was already running and we just had a
        // transient race, this will fail to bind and we will then connect to
        // the existing server below.
        StartXWayland(displayNumber);

        // Wait for the display to come up.
        if (!WaitForX11Ready(TimeSpan.FromSeconds(10)))
        {
            throw new InvalidOperationException(
                $"X display {display} is still not ready after starting XWayland. " +
                "Ensure XWayland is installed and can be started.");
        }
    }

    /// <summary>
    /// Probe the X server by calling XOpenDisplay directly via libX11.
    /// Retries with a short delay until it succeeds or the timeout elapses.
    /// </summary>
    private static bool WaitForX11Ready(TimeSpan maxWait)
    {
        string? display = Environment.GetEnvironmentVariable("DISPLAY");
        if (string.IsNullOrEmpty(display))
        {
            return false;
        }

        DateTime deadline = DateTime.UtcNow + maxWait;
        int attempt = 0;
        const int delayMs = 250;

        while (DateTime.UtcNow < deadline)
        {
            attempt++;
            IntPtr displayPtr = XOpenDisplay(display);
            if (displayPtr != IntPtr.Zero)
            {
                XCloseDisplay(displayPtr);
                return true;
            }

            if (attempt == 1)
            {
                Console.WriteLine($"XOpenDisplay({display}) not ready yet, retrying...");
            }

            Thread.Sleep(delayMs);
        }

        return false;
    }

    /// <summary>
    /// Parses a DISPLAY value such as ":1" or ":1.0" and returns the display
    /// number (1 in both examples).
    /// </summary>
    private static bool TryParseDisplayNumber(string display, out int displayNumber)
    {
        displayNumber = 0;

        // Strip optional host prefix, e.g. "localhost:1.0" -> ":1.0".
        int colonIndex = display.LastIndexOf(':');
        if (colonIndex < 0)
        {
            return false;
        }

        string afterColon = display.Substring(colonIndex + 1);
        int dotIndex = afterColon.IndexOf('.');
        if (dotIndex >= 0)
        {
            afterColon = afterColon.Substring(0, dotIndex);
        }

        return int.TryParse(afterColon, NumberStyles.Integer, CultureInfo.InvariantCulture, out displayNumber);
    }

    /// <summary>
    /// Removes stale X11 lock and socket files for the given display number.
    /// Returns true if any stale files were removed.
    /// </summary>
    private static bool CleanupStaleXState(int displayNumber)
    {
        bool removedAnything = false;

        string lockFile = $"/tmp/.X{displayNumber}-lock";
        if (File.Exists(lockFile))
        {
            bool stale = true;
            try
            {
                string content = File.ReadAllText(lockFile).Trim();
                // Lock files store the PID in hex (old format) or decimal.
                if (int.TryParse(content, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int pidHex) &&
                    IsProcessAlive(pidHex))
                {
                    stale = false;
                }
                else if (int.TryParse(content, NumberStyles.Integer, CultureInfo.InvariantCulture, out int pidDec) &&
                         IsProcessAlive(pidDec))
                {
                    stale = false;
                }
            }
            catch
            {
                // If we cannot read the lock file, treat it as stale.
            }

            if (stale)
            {
                try
                {
                    File.Delete(lockFile);
                    removedAnything = true;
                }
                catch
                {
                    // Ignore cleanup failures.
                }
            }
        }

        string socketFile = $"/tmp/.X11-unix/X{displayNumber}";
        if (File.Exists(socketFile))
        {
            try
            {
                File.Delete(socketFile);
                removedAnything = true;
            }
            catch
            {
                // Ignore cleanup failures.
            }
        }

        return removedAnything;
    }

    private static bool IsProcessAlive(int pid)
    {
        try
        {
            return Process.GetProcessById(pid) is not null && !Process.GetProcessById(pid).HasExited;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Starts XWayland for the given display number. The process is started
    /// detached so it outlives this method. We do not try to manage its
    /// lifetime; it will terminate on its own when the last X11 client
    /// disconnects if supported by the installed XWayland.
    /// </summary>
    private static void StartXWayland(int displayNumber)
    {
        string? xwaylandPath = FindXWayland();
        if (xwaylandPath == null)
        {
            throw new InvalidOperationException("XWayland executable not found. Cannot start GUI on this Wayland session.");
        }

        // Use a shell wrapper so XWayland's verbose output is discarded and the
        // process we track is XWayland itself (exec replaces the shell).
        var psi = new ProcessStartInfo("/bin/sh", $"-c \"exec {xwaylandPath} :{displayNumber} >/dev/null 2>&1\"")
        {
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        Console.WriteLine($"Starting XWayland for display :{displayNumber}...");

        try
        {
            Process? process = Process.Start(psi);
            if (process == null)
            {
                throw new InvalidOperationException("Failed to start XWayland process.");
            }

            // Give XWayland a moment to fail fast (e.g. port already in use).
            if (process.WaitForExit(TimeSpan.FromMilliseconds(500)) && process.ExitCode != 0)
            {
                throw new InvalidOperationException($"XWayland exited with code {process.ExitCode}.");
            }
        }
        catch (Exception ex) when (ex is not InvalidOperationException)
        {
            throw new InvalidOperationException($"Could not start XWayland: {ex.Message}");
        }
    }

    private static string? FindXWayland()
    {
        string[] candidates =
        {
            "/usr/bin/Xwayland",
            "/usr/local/bin/Xwayland",
            "/usr/libexec/Xwayland",
        };

        foreach (string candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        // Fall back to PATH.
        string? pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (!string.IsNullOrEmpty(pathEnv))
        {
            foreach (string dir in pathEnv.Split(':'))
            {
                string candidate = Path.Combine(dir, "Xwayland");
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    // P/Invoke declarations for libX11. We only call XOpenDisplay/XCloseDisplay
    // to check whether the X server is accepting connections; we do not use
    // the handle for anything else (Avalonia opens its own connection).
    private const string LibX11 = "libX11.so.6";

    [DllImport(LibX11, EntryPoint = "XOpenDisplay", CharSet = CharSet.Ansi, BestFitMapping = false, ThrowOnUnmappableChar = true)]
    private static extern IntPtr XOpenDisplay([MarshalAs(UnmanagedType.LPStr)] string? displayName);

    [DllImport(LibX11, EntryPoint = "XCloseDisplay")]
    private static extern int XCloseDisplay(IntPtr display);

    /// <summary>
    /// Suppresses non-fatal GLib/GIO warning messages by disabling modules that
    /// often mismatch the bundled/runtime GLib version on Linux.
    /// </summary>
    private static void SuppressGlibWarnings()
    {
        try
        {
            Environment.SetEnvironmentVariable("G_MESSAGES_DEBUG", string.Empty);
            Environment.SetEnvironmentVariable("GIO_USE_VFS", "local");
            // Point GIO at a non-directory so no system modules are loaded.
            Environment.SetEnvironmentVariable("GIO_MODULE_DIR", "/dev/null");
            Environment.SetEnvironmentVariable("GIO_EXTRA_MODULES", string.Empty);
            Environment.SetEnvironmentVariable("GTK_MODULES", string.Empty);
        }
        catch
        {
            // If setting env vars fails, continue anyway - these warnings are non-fatal.
        }
    }

    private static AppBuilder BuildHeadlessApp()
    {
        return AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions())
            .WithInterFont()
            .LogToTrace();
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        var builder = AppBuilder.Configure<App>().UsePlatformDetect();

#if DEBUG
        builder.WithDeveloperTools();
#endif
        return builder.WithInterFont().LogToTrace();
    }
}
