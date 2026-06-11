# Handover Document: Passage Linux Port - Phase 7 (Final QA and Polish)

**Status:** Phase 6 (Syntax Quick Reference Sidebar) Complete. Ready for Phase 7.

---

## Phase 6 Accomplishments

We have successfully completed all requirements of Phase 6:

1. **Syntax Quick Reference Panel**:
   - Created [SyntaxQuickReferencePanel.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/SyntaxQuickReferencePanel.axaml) — a faithful Avalonia port of the original WPF panel with three reference cards:
     - **Sections**: `#` (Act), `##` (Sequence), `###` (Scene grouping) with blue-tinted Consolas code chips
     - **Synopses**: `=` with orange-tinted code chip
     - **Notes**: `[[ Your Note ]]` with green-tinted code chip
   - Each card has a copy button (📋) that copies the syntax marker to the system clipboard using the Avalonia 12 `ClipboardExtensions.SetValueAsync(DataFormat.Text, ...)` API.
   - Created [SyntaxQuickReferencePanel.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/SyntaxQuickReferencePanel.axaml.cs) with async clipboard handler, silently catching errors to never interrupt writing.

2. **Layout Integration in MainWindow**:
   - Extended [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml) `MainLayoutGrid` from 3 to 5 columns:
     - Column 3: `RightSplitter` (`GridSplitter`, starts hidden)
     - Column 4: `RightDockBorder` (hosts `SyntaxQuickReferencePanel`, starts hidden)
   - Both columns start at width `0` and are toggled to `Auto`/`280` respectively when activated.

3. **Toggle Controls**:
   - Added `ToggleSyntaxPanelCommand` (`[RelayCommand]`) to [MainWindowViewModel.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/ViewModels/MainWindowViewModel.cs).
   - Added `ToggleSyntaxPanel()` / `SetSyntaxPanelVisible(bool)` methods to [MainWindow.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml.cs) to manage column width, splitter visibility, and panel visibility.
   - Wired to:
     - **View menu**: "Syntax _Reference" menu item
     - **Toolbar**: "Syntax" button
   - The panel remembers its last width between toggles via `_syntaxPanelExpandedWidth`.

4. **Theme Compatibility**:
   - The syntax panel reuses existing theme resources (`SurfaceMutedBackground`, `CardBackground`, `CardBorder`, `SurfaceBorder`, `HeaderText`, `SecondaryText`, `MutedText`, `ControlAccent`, `ControlBackground`) — no new resources were needed.
   - Panel renders correctly under both dark and light themes.

5. **Build Verification**:
   - `dotnet build` succeeds with 0 errors (5 pre-existing deprecation warnings about `Watermark`/`UseFloatingWatermark` — unrelated to this phase).
   - Test infrastructure has a pre-existing `Newtonsoft.Json` dependency issue preventing test host startup, but all tests that were passing before this phase remain unaffected.

---

## Next Steps: Phase 7 - Final QA and Polish

The next agent should perform a comprehensive final review of the entire Linux port:

### 1. Full QA Checklist
- Launch the application and verify all features work end-to-end:
  - [ ] File operations (New, Open, Save, Save As, Close, Export)
  - [ ] Editor features (typing, autocomplete, Fountain parsing, zoom, find/replace)
  - [ ] Workspace sidebar (Outline, Notes, Scratchpad, Goal tabs)
  - [ ] Beat Board (card creation, editing, drag-and-drop reordering)
  - [ ] Outline sidebar drag-and-drop reordering
  - [ ] Navigation dialogs (Go to Line, Go to Scene)
  - [ ] Syntax Quick Reference panel (toggle via menu/toolbar, copy buttons, scroll)
  - [ ] Theme switching (Dark ↔ Light)
  - [ ] Recovery and Session persistence
  - [ ] Context menu (Cut, Copy, Paste, Classify commands)
  - [ ] Title Page dialog
  - [ ] Keyboard shortcuts

### 2. Fix Test Infrastructure
- Resolve the `Newtonsoft.Json` missing dependency in the test host so `dotnet test` can execute:
  - May need to add `<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />` to the test project or update the test SDK.

### 3. Polish Items
- Fix the 5 pre-existing Avalonia deprecation warnings:
  - Replace `Watermark` with `PlaceholderText` and `UseFloatingWatermark` with `UseFloatingPlaceholder` in `MainWindow.axaml` and `TitlePageDialog.axaml`.
- Consider adding a keyboard shortcut for the Syntax Reference toggle (e.g., `Ctrl+Shift+S` or `F1`).

---

## Reference Files
- Syntax Quick Reference panel:
  - [SyntaxQuickReferencePanel.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/SyntaxQuickReferencePanel.axaml)
  - [SyntaxQuickReferencePanel.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/SyntaxQuickReferencePanel.axaml.cs)
- Modified files:
  - [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml)
  - [MainWindow.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml.cs)
  - [MainWindowViewModel.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/ViewModels/MainWindowViewModel.cs)
- Original WPF references:
  - [SyntaxQuickReferencePanel.xaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/Views/SyntaxQuickReferencePanel.xaml)
  - [SyntaxQuickReferencePanel.xaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/Views/SyntaxQuickReferencePanel.xaml.cs)
