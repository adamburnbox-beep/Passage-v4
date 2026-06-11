# Handover Document: Passage Linux Port - Phase 8 (Milestone Complete)

**Status:** Linux GUI Parity Milestone Complete. All phases successfully implemented, polished, and verified.

---

## Phase 7 Accomplishments

We have successfully completed the final QA and polish of the Linux port:

1. **Test Infrastructure Resolution**:
   - Upgraded [Passage.Tests.csproj](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.Tests/Passage.Tests.csproj) with MSTest SDK and test runner adapters (`Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`, `MSTest.TestFramework`).
   - Added `Newtonsoft.Json` package dependency to avoid test host serialization errors.
   - Set `<StartupObject>` to `Passage.Tests.Program` to avoid collision with the entry point in `Passage.App`.
   - Ported all unit tests in [Program.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.Tests/Program.cs) to use MSTest class and method decorators while retaining manual console execution support.
   - Running `dotnet test` now successfully discovers and executes all 7 tests.

2. **UI Polish & Warnings**:
   - Cleaned up all Avalonia 12 deprecation warnings in [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml) and [TitlePageDialog.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/TitlePageDialog.axaml) by replacing `Watermark` with `PlaceholderText` and `UseFloatingWatermark` with `UseFloatingPlaceholder`.
   - The project builds cleanly with **0 errors and 0 warnings**.

3. **Accessibility / Keyboard Navigation**:
   - Registered `F1` as the key gesture to toggle the Syntax Reference Quick Reference panel in [MainWindow.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml.cs).

---

## Summary of the Linux Port Milestone

With all 7 phases completed, the Passage Screenwriting Software now has full visual and functional parity on Linux:
- **Core Screenplay Editor**: Complete with Fountain formatting, custom margins, Courier Prime typography, and auto-complete popup suggestions.
- **Workspace Sidebar**: Collapsible left sidebar containing Outline tree navigation, Notes tree navigation, Scratchpad card filtering/deleting, and the Session Goal panel.
- **Beat Board**: Full wrap panel displaying cards with inline editing, card type ComboBox selector (Act, Sequence, Scene, Note), and drag-and-drop reordering.
- **Dialogs & Services**: Integrated Go to Line, Go to Scene, Find & Replace, Title Page editor, recovery backup autosave, and session persistence (restoring window size, position, and document state).
- **Theme Support**: Flawless switching between Dark and Light themes utilizing dynamic resources.

---

## How to Build, Run, and Test

### 1. Build the App
```bash
dotnet build
```

### 2. Run the Tests
```bash
dotnet test
```
Or run the executable test suite directly:
```bash
dotnet run --project Passage/Passage.Tests/Passage.Tests.csproj
```

### 3. Run the App
```bash
# Headless mode (avoids X11 issues in containerized environments)
dotnet run --project Passage/Passage.App/Passage.App.csproj -- --headless

# Normal GUI mode
dotnet run --project Passage/Passage.App/Passage.App.csproj -- --force-gui
```
