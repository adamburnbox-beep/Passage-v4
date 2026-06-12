# Linux GUI & Keyboard Input Troubleshooting Guide

This guide documents the design, behavior, and configurations of the Linux GUI theme detection and display server launching mechanisms implemented in the Passage Screenwriting Software.

---

## 1. Startup Keyboard Delay Resolution (Synchronous Theme Detection)

### The Problem
If system theme detection runs asynchronously in the background, updating the theme variant (`RequestedThemeVariant`) and resource dictionaries after the main window is opened causes Avalonia to re-apply window styles and rebuild the `TextBox` control template. Re-applying the template resets the visual tree of the editor textbox, clearing its active focus and caret state, which interrupts the user's initial typing.

### The Solution
Theme detection is executed **synchronously** *before* the `MainWindow` is created in [App.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/App.axaml.cs):
```csharp
public override void OnFrameworkInitializationCompleted()
{
    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
        // Detect system theme on Linux before creating the window
        DetectAndApplySystemTheme();

        desktop.MainWindow = new MainWindow();
    }

    base.OnFrameworkInitializationCompleted();
}
```

### Shortened Process Timeouts
Because the theme detection queries `gsettings` via process execution, it can hang for up to 5 minutes in headless or nested virtual display environments where the D-Bus daemon is unreachable.
To keep the synchronous startup sequence fast, we enforce a **250ms timeout** on the `gsettings` process checks. Even in the worst-case scenario (unreachable D-Bus), the maximum startup delay is capped at 500ms (250ms for color-scheme + 250ms for gtk-theme), which is completely imperceptible to the user and guarantees the window opens immediately with the correct styles and uninterrupted keyboard focus.

---

## 2. Linux GUI Launching & Display Server Detection
In [Program.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Program.cs):
- **Headless Default**: Running without flags defaults to headless mode (`BuildHeadlessApp()`) to avoid startup crashes in containerized/headless environments.
- **Forcing GUI Mode**: Passing the `--force-gui` argument attempts to run the application in classic desktop mode (`BuildAvaloniaApp()`).
- **Wayland/X11 Detection**: 
  - If `--force-gui` is passed and `WAYLAND_DISPLAY` is present:
    - The application checks if X11 is likely working by verifying if the `DISPLAY` environment variable is set to `:0` or starts with `:0.`.
    - If `DISPLAY` is not `:0` (e.g. `:1` or unset), the application clears the `DISPLAY` variable to force Avalonia to use the Wayland windowing backend.
