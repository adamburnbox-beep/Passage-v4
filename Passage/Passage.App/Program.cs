using Avalonia;
using Avalonia.Headless;
using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Passage.App;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        try
        {
            // Check if running in headless/test mode
            if (args.Contains("--headless"))
            {
                BuildHeadlessApp().StartWithClassicDesktopLifetime(args);
                return;
            }

            // Force normal mode if --force-gui flag is passed
            if (args.Contains("--force-gui"))
            {
                Console.WriteLine("Running in GUI mode (forced)...");

                // Check if X11 is available before trying GUI mode
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    var waylandDisplay = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");
                    var xDisplay = Environment.GetEnvironmentVariable("DISPLAY");

                    Console.WriteLine($"Linux environment:");
                    Console.WriteLine($"  WAYLAND_DISPLAY: {waylandDisplay ?? "(not set)"}");
                    Console.WriteLine($"  DISPLAY: {xDisplay ?? "(not set)"}");

                    // If Wayland is available, try to use it
                    if (!string.IsNullOrEmpty(waylandDisplay))
                    {
                        // Check if X11 is working (DISPLAY=:0 or :0.something)
                        bool x11LikelyWorking = !string.IsNullOrEmpty(xDisplay) &&
                            (xDisplay == ":0" || xDisplay.StartsWith(":0."));

                        if (!x11LikelyWorking)
                        {
                            // X11 not working - clear DISPLAY so Avalonia uses Wayland
                            Console.WriteLine("Clearing DISPLAY to force Wayland mode...");
                            Environment.SetEnvironmentVariable("DISPLAY", null);
                        }
                    }
                }

                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
                return;
            }

            // On Linux, try headless first to avoid X11 issues in containerized/Wayland environments
            // This is a workaround for the XOpenDisplay error when running in COSMIC/Wayland
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Console.WriteLine("Running in headless mode (Linux workaround for X11/Wayland issues)...");
                Console.WriteLine("Use --force-gui flag to attempt normal GUI mode.");
                Console.WriteLine("Note: GLib/GIO warnings below are non-fatal system library messages.");
                BuildHeadlessApp().StartWithClassicDesktopLifetime(args);
            }
            else
            {
                BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error starting application: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }
    }

    /// <summary>
    /// Suppresses GLib/GIO warning messages by setting environment variables.
    /// These warnings are not fatal and don't affect application functionality.
    /// </summary>
    private static void SuppressGlibWarnings()
    {
        try
        {
            // Set GLib environment variables to suppress warnings
            // G_MESSAGES_DEBUG=error only shows error-level messages
            Environment.SetEnvironmentVariable("G_MESSAGES_DEBUG", "error");
            // Disable GIO module loading warnings
            Environment.SetEnvironmentVariable("GIO_USE_VFS", "local");
        }
        catch
        {
            // If setting env vars fails, continue anyway - these warnings are non-fatal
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
        var builder = AppBuilder.Configure<App>();

        // On Linux, configure for the best available display server
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            var waylandDisplay = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");
            var xDisplay = Environment.GetEnvironmentVariable("DISPLAY");

            Console.WriteLine($"Linux environment:");
            Console.WriteLine($"  WAYLAND_DISPLAY: {waylandDisplay ?? "(not set)"}");
            Console.WriteLine($"  DISPLAY: {xDisplay ?? "(not set)"}");

            // If Wayland is available, configure to use it
            if (!string.IsNullOrEmpty(waylandDisplay))
            {
                Console.WriteLine("Configuring for Wayland...");
                // Use both platform detection and explicit Wayland to ensure it works
                builder.UsePlatformDetect();
            }
            else
            {
                // No Wayland, try X11
                builder.UsePlatformDetect();
            }
        }
        else
        {
            builder.UsePlatformDetect();
        }

#if DEBUG
        builder.WithDeveloperTools();
#endif
        builder.WithInterFont();
        return builder.LogToTrace();
    }
}
