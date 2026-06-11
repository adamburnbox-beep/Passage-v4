# Handover Document: Passage Linux Port - Phase 3 (Dialogs and Service Integration)

**Status:** Phase 2 (Screenplay Editor Parity) Complete. Ready for Phase 3.

---

## Phase 2 Accomplishments

We have successfully completed Phase 2, establishing parity for the screenplay editor's visual style and autocompletion interactivity:
1. **Editor Page-like Styling**:
   - The editor is now styled as a standard Letter-sized paper sheet (`816px` width, `1056px` minimum height) with a premium soft drop shadow (`BoxShadow="0 4 12 0 #20000000"`).
   - The sheet adapts its background based on light/dark theme switches (`SurfaceRaisedBackground`).
   - Margins represent standard screenplay layouts (`Padding="72,96,72,96"`) and use typography standard fonts (`Courier Prime, Courier New, Courier`).
2. **Autocomplete Suggestions**:
   - Added an `AutoCompletePopup` to the Script editor tab which tracks character names and scene headings dynamically as the user types.
   - Wired up a tunneling `KeyDown` event handler to intercept arrow navigation keys (Up/Down), selection confirmation keys (Enter/Tab), and dismissal keys (Escape) when suggestions are visible.
   - Leveraged reflection on TextBox's internal `TextPresenter` to extract caret coordinates and position the autocomplete popup dynamically near the insertion point.
   - Built a parser element scanner inside the ViewModel to keep tracking collections (`_uniqueSceneHeadings` and `_uniqueCharacterNames`) updated, along with prefix-matching queries.
3. **Automated Testing**:
   - Ran unit tests confirming that parsing and text analysis functions remained stable.

---

## Next Steps: Phase 3 - Dialogs and Service Integration

The next agent should proceed with Phase 3, which focuses on:
- Porting and implementing the missing navigation dialogs (e.g. `GoToSceneDialog`).
- Connecting existing find/replace and jump controls to editor text search and cursor manipulation.
- Integrating automatic script recovery, backup storage, and timer/session goal tracking services.

### Key Tasks & Starting Points

1. **Go to Scene Dialog (`GoToSceneDialog.axaml`)**:
   - Implement `GoToSceneDialog.axaml` and its code-behind under `Views/`.
   - Wire it up to the `MainWindowViewModel.OutlineRoots` collection so the user can filter/double-click to jump to scenes.
   - Refer to the backup WPF `GoToSceneDialog.xaml` and `GoToSceneDialog.xaml.cs` under the backup folder.
2. **Connecting Go To Line and Find/Replace Dialogs**:
   - Connect `GoToLineDialog.axaml.cs` and `FindReplaceDialog.axaml.cs` to the editor text manipulation logic.
   - Hook up finding/replacing keywords and selecting ranges inside the editor.
3. **Backup Recovery & Services**:
   - Re-introduce background file recovery and auto-saving services if needed, using standard cross-platform file storage paths.
   - Integrate timer goal services and runtime status.

### Reference Files
- Original WPF go-to-scene dialog:
  - [GoToSceneDialog.xaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/GoToSceneDialog.xaml)
  - [GoToSceneDialog.xaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/GoToSceneDialog.xaml.cs)
- New Avalonia views to connect/create:
  - [FindReplaceDialog.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/FindReplaceDialog.axaml)
  - [GoToLineDialog.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/GoToLineDialog.axaml)
  - [MainWindow.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml.cs)
