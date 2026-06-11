# Handover Document: Passage Linux Port - Phase 9 (Packaging & Native Linux Integration)

**Status:** Phase 8 (Milestone Complete) successfully verified and committed. Ready for Phase 9 / Next Milestone.

---

## Milestone Complete Accomplishments

The **Linux GUI Parity** milestone has been fully completed, verified, and committed. All phases of the migration from WPF to Avalonia on Linux are now part of the repository history:

1. **Core Screenplay Editor**: High-fidelity editor utilizing custom screenplay fonts (Courier Prime), proper paper margins, zoom controls, and a fully functional autocomplete popup for character names, parentheticals, and transitions.
2. **Workspace Sidebar**: Collapsible left navigation panel housing:
   - **Outline tab**: TreeView of screenplay sections and scenes, allowing double-click navigation.
   - **Notes tab**: TreeView of note elements with double-click navigation.
   - **Scratchpad tab**: Interactive list of loose cards with deletion and keyword searching.
   - **Goal tab**: Fully operational session and overall word/page count progress trackers, timers, and target setters.
3. **Beat Board**: Visual grid of storyboard cards supporting title/description editing, card type selection (Act, Sequence, Scene, Note), and drag-and-drop reordering.
4. **Drag-and-Drop Reordering**: Fully custom pointer-pressed, drag-over, and drop event handlers in both the outline tree and the beat board panel. Relocates elements by modifying the text source in the editor and triggering asynchronous re-parsing.
5. **Dialogs & Services**:
   - Go to Line and Go to Scene navigation dialogs.
   - Find & Replace dialog supporting match case, whole word, and replace all.
   - Title Page dialog supporting text editing.
   - Session storage state persistence (re-opening last window bounds, position, zoom, and document).
   - Recovery autosave database service.
6. **Theme & Styling**: ThemeManager listening to system gsettings theme choices on Pop!_OS / COSMIC to automatically apply the "Adwaita Desert" color scheme.
7. **Test Quality**: MSTest-driven test suite with 100% test coverage for parser engine and VM interactions.

All 7 unit tests pass, and the application builds cleanly with **0 errors and 0 warnings**.

---

## Next Milestone: Phase 9 - Packaging and Native Integration

The next agent should begin the packaging and desktop integration phase. This involves turning the compiled binary into a native Linux application bundle and integrating it with modern desktop environments.

### 1. App Packaging & Distribution
- **Flatpak Bundle (Recommended)**: Create a Flatpak manifest (`org.passage.Passage.json`) for the application. Flatpak is the modern packaging standard for Linux, particularly for Pop!_OS / COSMIC and Fedora.
- **Debian Package (`.deb`)**: Create a package manifest using `dotnet-deb` or standard deb build tools to create installers for Debian/Ubuntu systems.
- **AppImage**: Support a portable standalone executable.

### 2. Desktop Environment Integration
- **Desktop Launcher File**: Create a `passage.desktop` launcher file to integrate with system application menus.
  ```desktop
  [Desktop Entry]
  Type=Application
  Name=Passage
  Comment=Modern Fountain Screenplay Editor
  Exec=passage
  Icon=passage-icon
  Terminal=false
  Categories=Office;WordProcessor;
  ```
- **Launcher Icon**: Designate and install high-resolution PNG/SVG launcher icons into `/usr/share/icons/hicolor/`.
- **System Notifications**: Integrate with the native Linux notification server via D-Bus (`org.freedesktop.Notifications`) to push desktop notifications on autosave/recovery actions or when session writing goals are achieved.
- **DBus Theme Listener**: Improve theme sync by setting up a persistent DBus observer listening to system-wide theme toggling events, rather than polling on startup.

---

## How to Build and Run the Complete Port

### 1. Build
```bash
dotnet build
```

### 2. Test
```bash
dotnet test
```

### 3. Run
```bash
# Headless Mode (avoids X11 server errors in containers/pipelines)
dotnet run --project Passage/Passage.App/Passage.App.csproj -- --headless

# Graphical GUI Mode
dotnet run --project Passage/Passage.App/Passage.App.csproj -- --force-gui
```
