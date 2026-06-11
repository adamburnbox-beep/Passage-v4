# Handover Document: Passage Linux Port - Phase 6 (Syntax Quick Reference and Final Port Review)

**Status:** Phase 5 (Drag-and-Drop and Theme Polish) Complete. Ready for Phase 6.

---

## Phase 5 Accomplishments

We have successfully completed all core functional requirements of Phase 5:
1. **Drag-and-Drop Reordering**:
   - **Beat Board**: Implemented `MoveBeatBoardCardText` to physically relocate Fountain cards (headings and synopses) inside the screenplay text editor and trigger a re-parse.
   - **Workspace Outline Sidebar**: Implemented `MoveOutlineNodeText` to shift structural text ranges (Acts, Sequences, Scenes, and nested dialogue/action blocks) in `EditorContent`.
   - **Interactive Wiring**: Connected mouse pointer events (`PointerPressed`, `DragOver`, `DragLeave`, `Drop`) in `MainWindow.axaml.cs` to transfer ViewModel references using process-scoped static fields (`DraggedOutlineNode`, `DraggedBeatBoardCard`), bypassing strict serialization constraints on standard data transfer.
2. **GNOME Adwaita & COSMIC Styling**:
   - Polished color resources (`ControlAccent` `#3584E4`, surface background `#242424` for dark themes, `#F1F1F1` / `#FFFFFF` for light themes) in both `MainWindowViewModel.cs` and `App.axaml.cs`.
3. **Test Parsing Fixes**:
   - Resolved test failure in `TestVMDragAndDropReordering` by replacing mock alphanumeric IDs (e.g. `act1`) with valid hexadecimal GUIDs. The Fountain parser's strict `IdCommentRegex` now correctly extracts the ID and prevents misidentifying section headings as title page fields.
   - Added case-insensitive matching for outline node queries in tests to accommodate `OutlineNodeViewModel` automatically converting scene headings to uppercase.
   - Ensured all 7 unit tests pass cleanly.

---

## Next Steps: Phase 6 - Syntax Quick Reference Sidebar and Final Port Review

The next agent should proceed with Phase 6, focusing on:
- Porting the missing **Syntax Quick Reference Sidebar** from the original WPF application.
- Integrating toggling controls on the main window toolbar and menus to show/hide the sidebar.
- Performing a final, comprehensive QA checklist and review of the entire Linux port to ensure feature parity.

### 1. Syntax Quick Reference Sidebar (Technical Directions)
- Create `SyntaxQuickReferencePanel.axaml` and `SyntaxQuickReferencePanel.axaml.cs` under `Views/` in `Passage.App`.
- Adapt the backup WPF XAML markup from [SyntaxQuickReferencePanel.xaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/Views/SyntaxQuickReferencePanel.xaml) into modern Avalonia XAML syntax. Keep card borders, consolas text styles, and the copy buttons.
- Connect the copy buttons to clipboard copy commands using the Avalonia Clipboard API:
  ```csharp
  var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
  if (clipboard != null)
  {
      await clipboard.SetTextAsync(syntaxText);
  }
  ```

### 2. Layout Integration in MainWindow
- Update the layout grid in [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml) to include the third column for the syntax panel (with a `GridSplitter` for resizing), similar to the original WPF design.
- Implement the "Show Syntax" / "Hide Syntax" toggle handlers in `MainWindow.axaml.cs` and `MainWindowViewModel.cs` to show/hide the columns (e.g. setting column width to `0` or Auto and toggling visibility of the panel border).

---

## Reference Files
- Original WPF syntax reference:
  - [SyntaxQuickReferencePanel.xaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/Views/SyntaxQuickReferencePanel.xaml)
  - [SyntaxQuickReferencePanel.xaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/Views/SyntaxQuickReferencePanel.xaml.cs)
  - WPF MainWindow grid splitters: [MainWindow.xaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/MainWindow.xaml#L4128-L4142)
- Current Avalonia view and code-behind:
  - [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml)
  - [MainWindow.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml.cs)
