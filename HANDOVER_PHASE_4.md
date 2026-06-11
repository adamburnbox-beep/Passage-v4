# Handover Document: Passage Linux Port - Phase 4 (Beat Board and Advanced Editor Features)

**Status:** Phase 3 (Dialogs and Service Integration) Complete. Ready for Phase 4.

---

## Phase 3 Accomplishments

We have successfully completed Phase 3, implementing all navigation dialogs, search/replace functionality, and automatic state/session persistence:
1. **Search & Navigation Dialogs**:
   - **Go To Line Dialog**: Fully connected `GoToLineDialog` to the editor text navigation. Focusing the window now auto-selects the text box for direct input.
   - **Go To Scene Dialog**: Recreated `GoToSceneDialog` using a strongly-typed data template (`SceneJumpItem`). It flattens the screenplay parser outlines, shows the list of scenes, and jumps/scrolls the editor when double-clicked or confirmed.
   - **Find/Replace Dialog**: Fully hooked up the non-modal `FindReplaceDialog` events (`FindNextRequested`, `ReplaceRequested`, `ReplaceAllRequested`) to editor-level text manipulation logic in `MainWindow.axaml.cs` supporting case-matching and whole-word queries.
2. **Auto-Save & Recovery Service**:
   - Implemented `RecoveryStorage.cs` to serialize unsaved document states, overall/session goal metrics, and zoom level to `~/.local/share/Passage/recovery.json`.
   - Wired a `_recoveryTimer` running every 3 seconds to auto-save recovery snapshots whenever the document is modified and marked `IsDirty`.
   - Programmed the editor startup lifecycle to prompt the user (via a new custom `RecoveryPromptDialog`) to restore any recovered unsaved files.
3. **Session Persistence Service**:
   - Implemented `SessionStorage.cs` to serialize/deserialize session settings and active document configurations on application startup and clean closing lifecycle hooks.
4. **Goal Timer Runtime**:
   - Fully connected active session timers and goal display tracking calculations with the UI updates.

---

## Next Steps: Phase 4 - Beat Board and Advanced Editor Features

The next agent should proceed with Phase 4, focusing on:
- Porting and implementing inline card editing (heading, description) on the **Beat Board**.
- Recreating the card type selector (Act, Sequence, Scene, Note) using dropdown selections.
- Porting editor right-click context menus.
- Implementing the **Title Page** configuration dialog.
- Setting up window size and position state restoration on launch.

### Key Starting Points

1. **Beat Board Card Interaction**:
   - Update `BeatBoardCard` elements in `MainWindow.axaml` to support editing states rather than simple read-only labels.
   - Wire up changes to `MainWindowViewModel` to support syncing the beat board back to the script.
2. **Title Page Dialog**:
   - Create a dialog view under `Views/` for modifying Title Page fields.
   - Bind it to `MainWindowViewModel` variables.
3. **Editor Context Menus**:
   - Add right-click context menus (`ContextFlyout` in Avalonia) to `EditorTextBox` to access Cut/Copy/Paste, Find/Replace, and element classification overrides.

### Reference Files
- Original WPF dialogs and layouts under:
  - `original_wpf_backup/Passage/Passage.App/Views/`
- Current Avalonia views to connect/modify:
  - [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml)
  - [MainWindow.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml.cs)
  - [MainWindowViewModel.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/ViewModels/MainWindowViewModel.cs)
