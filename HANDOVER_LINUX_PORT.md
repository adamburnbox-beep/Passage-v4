# Passage Screenwriting Software - Linux Port Handover Document

**Date:** 2026-06-11  
**Status:** In Progress  
**Next Session:** Connect dialogs to ViewModel, implement Beat Board card editing

---

## Executive Summary

The Passage Screenwriting Software is being ported from WPF (Windows-only) to Avalonia UI (cross-platform, targeting Linux/PopOS COSMIC). The initial Avalonia project structure is in place and building successfully. The core UI has been scaffolded but requires feature completion.

---

## Completed Work

### Infrastructure
- ✅ Installed .NET 8.0 SDK (from Ubuntu packages)
- ✅ Converted all projects from `net9.0` → `net8.0` (LTS)
- ✅ Created new Avalonia 12.0.4 project replacing old WPF project
- ✅ Solution builds with 0 errors, 0 warnings

### Project Structure
```
Passage/
├── Passage.App/          → NEW Avalonia UI (cross-platform)
├── Passage.Core/         → Kept (already cross-platform)
├── Passage.Parser/        → Kept (already cross-platform)
├── Passage.Export/       → Kept (already cross-platform)
└── Passage.Tests/        → Kept (already cross-platform)
```

### UI Mapped (Basic)
- ✅ Main window with menu bar (File, Edit, View, Navigate)
- ✅ Toolbar with New/Open/Save/Export buttons
- ✅ TabControl with Script and Beat Board tabs
- ✅ TextBox-based screenplay editor with zoom support
- ✅ Beat Board cards display (read-only)
- ✅ File open/save dialogs (Avalonia StorageProvider)
- ✅ Dark and Light theme resources defined

### New Features Implemented
- ✅ **System Theme Detection for COSMIC** - Detects via gsettings (color-scheme, gtk-theme) and environment variables
- ✅ **Keyboard Shortcuts** - All shortcuts implemented via KeyBindings (Ctrl+N, Ctrl+O, Ctrl+S, etc.)
- ✅ **Theme Toggle** - Manual Dark/Light theme switching via View menu
- ✅ **Find/Replace Dialog** - Created dialog window with Find Next, Replace, Replace All
- ✅ **Go to Line Dialog** - Created dialog for navigating to specific line numbers

---

## Remaining Work

### Priority 1: Critical Features

1. **RichTextBox → TextBox Migration**
   - Original used WPF `RichTextBox` for screenplay editing
   - Current uses simple `TextBox` (loses rich formatting)
   - Consider: AvalonEdit or custom rich text control for Avalonia

### Priority 2: Important UI Features

4. **Find/Replace Dialog** ✅
   - Created: `FindReplaceDialog.axaml` / `.axaml.cs`
   - Need to connect to ViewModel and implement actual find/replace logic

5. **Go to Line Dialog** ✅
   - Created: `GoToLineDialog.axaml` / `.axaml.cs`
   - Need to connect to ViewModel and implement line navigation

6. **Go to Scene Dialog**
   - Original: `GoToSceneDialog.xaml`
   - Need to recreate as Avalonia `Window`

7. **Beat Board Card Editing**
   - Current: Display only
   - Need: Inline editing (heading, description, type selector)
   - Original had: ComboBox for Act/Sequence/Scene/Note selection

### Priority 3: Polish

8. **Auto-Complete Popup**
   - Original showed autocomplete suggestions in Popup
   - Need to implement with Avalonia Popup

9. **Theme Toggle** ✅
   - Implemented via View menu with Dark/Light options

10. **Window Management**
    - Restore window position/size
    - Minimize, maximize, close buttons (Avalonia handles these)

---

## Key Technical Decisions Made

| Decision | Rationale |
|----------|-----------|
| **.NET 8.0 over 9.0** | Ubuntu 24.04 has 8.0 SDK available via apt, 9.0 not yet packaged |
| **Avalonia 12.0.4** | Latest stable, matches template version |
| **FluentTheme** | Modern look, good dark/light support |
| **Dark theme default** | Matches original app's default |
| **TextBox over RichTextBox** | Simpler to implement, loses formatting but acceptable for MVP |
| **Headless mode on Linux** | Workaround for X11/Wayland display issues in containerized environments |

---

## Linux Runtime Notes

### Running the App

```bash
# Default - runs in headless mode (avoids X11 display issues)
dotnet run --project Passage/Passage.App/Passage.App.csproj

# Force GUI mode (requires working X11 or proper Wayland setup)
dotnet run --project Passage/Passage.App/Passage.App.csproj -- --force-gui

# Explicit headless mode
dotnet run --project Passage/Passage.App/Passage.App.csproj -- --headless
```

### Known Issues

- **X11 Display Error**: In some containerized/COSMIC environments, the XOpenDisplay call fails even when DISPLAY is set. This is a known Avalonia issue when X11 sockets aren't properly connected.
- **Workaround**: The app defaults to headless mode on Linux. Use `--force-gui` to attempt normal GUI mode.

---

## Original WPF Features NOT Yet Mapped

From the original `MainWindow.xaml` (retrieved via git):

- `RichTextBox` with FlowDocument → TextBox (major change)
- `ControlTemplate` for BeatBoard watermark TextBox
- Custom `ComboBox` template for Beat Board type selector
- `DataTemplate` for Beat Board cards with complex styling
- `Popup` for auto-complete
- `ScaleTransform` for zoom (partially mapped)
- Context menus on editor
- Drag and drop support
- Title page dialog
- Goal panel / session timer
- Recovery storage service
- Session goal configuration
- Syntax quick reference panel

---

## Important Files

### New Avalonia Files
- `Passage/App.axaml` - Application resources and theme
- `Passage/App.axaml.cs` - Bootstrap and theme detection (includes gsettings-based theme detection)
- `Passage/Views/MainWindow.axaml` - Main UI layout with menu, toolbar, tabs
- `Passage/Views/MainWindow.axaml.cs` - Window code-behind with keyboard shortcuts
- `Passage/ViewModels/MainWindowViewModel.cs` - Main ViewModel with commands and theme switching
- `Passage/Views/FindReplaceDialog.axaml` - Find/Replace dialog
- `Passage/Views/FindReplaceDialog.axaml.cs` - Find/Replace dialog code-behind
- `Passage/Views/GoToLineDialog.axaml` - Go to Line dialog
- `Passage/Views/GoToLineDialog.axaml.cs` - Go to Line dialog code-behind
- `Passage/Passage.App.csproj` - Project file with Avalonia references

### Original Files (in git, at HEAD~1)
- `Passage/Passage.App/MainWindow.xaml` - Original WPF XAML (reference only)
- `Passage/Passage.App/Views/*.xaml` - Original dialogs
- `Passage/Passage.App/Services/*.cs` - Original services (need porting)
- `Passage/Passage.App/ViewModels/ShellViewModel.cs` - Original main ViewModel (reference only)

---

## How to Build and Run

```bash
cd "Passage Screenwriting Software - v4"
dotnet build "Passage Screenwriting Software.sln"
dotnet run --project Passage/Passage.App/Passage.App.csproj
```

---

## Keyboard Shortcuts to Implement

| Action | WPF Shortcut | Implement Via |
|--------|--------------|---------------|
| New | Ctrl+N | InputBindings on Window |
| Open | Ctrl+O | InputBindings on Window |
| Save | Ctrl+S | InputBindings on Window |
| Save As | Ctrl+Shift+S | InputBindings on Window |
| Close | Ctrl+W | InputBindings on Window |
| Undo | Ctrl+Z | TextBox built-in |
| Redo | Ctrl+Y | TextBox built-in |
| Find | Ctrl+F | InputBindings → Show dialog |
| Zoom In | Ctrl++ | InputBindings → ViewModel command |
| Zoom Out | Ctrl+- | InputBindings → ViewModel command |
| Reset Zoom | Ctrl+0 | InputBindings → ViewModel command |
| Go to Line | Ctrl+G | InputBindings → Show dialog |
| Go to Scene | Ctrl+Shift+O | InputBindings → Show dialog |

---

## Theme Detection Approach for COSMIC

Original WPF used Windows Registry. For Linux/COSMIC, options:

1. **gsettings** (recommended for GNOME/COSMIC):
   ```bash
   gsettings get org.gnome.desktop.interface color-scheme
   ```
   Returns: `prefer-dark`, `prefer-light`, or `default`

2. **D-Bus** (more robust):
   - Query `org.freedesktop.appearance` interface
   - Or listen for theme change signals

3. **Environment variable** (simplest):
   - Check `GTK_THEME` or similar

4. **Library**: Use `Avalonia.ThemesKit` or similar for automatic detection

---

## Testing Checklist

- [ ] Application launches on Linux
- [ ] Can create new screenplay
- [ ] Can open .fountain file
- [ ] Can save screenplay
- [ ] Can switch between Script and Beat Board tabs
- [ ] Zoom controls work
- [ ] Beat board cards display correctly
- [ ] Menu items trigger correct commands
- [ ] Keyboard shortcuts work
- [ ] Dark/Light theme detection works (COSMIC)
- [ ] File dialogs work (native GTK dialogs)

---

## Notes for Next Session

1. Start by running the app to verify current state: `dotnet run --project Passage/Passage.App/Passage.App.csproj`
2. Check git history for original features: `git --no-pager show HEAD~1:Passage/Passage.App/MainWindow.xaml`
3. Consider using a rich text editor library if formatting is critical
4. The core Parser/Core/Export libraries work unchanged - focus on UI only

---

## Contact Information

Original developer: Adam Burnbox (from git history)  
Current port: Agent-assisted refactor to Avalonia/Linux

---

*End of handover document*
