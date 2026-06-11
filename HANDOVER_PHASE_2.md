# Handover Document: Passage Linux Port - Phase 2 (Screenplay Editor Parity)

**Status:** Phase 1 Complete, ready for Phase 2.

---

## Phase 1 Accomplishments

We have successfully restored the collateral application layout, bringing back the collapsible left sidebar workspace and its core tabs:
1. **Collapsible left sidebar**:
   - Three-column main layout grid (`300px` width by default).
   - Sidebar header with title "Workspace" and toggle button (`<` / `>`) which collapses/expands the sidebar. When collapsed, the column width reduces to `40px` and the GridSplitter hides.
2. **Workspace TabControl**:
   - **Outline tab**: TreeView displaying Acts, Sequences, and Scenes. Jumps to corresponding line in the editor upon double-click. Shows a placeholder text when empty.
   - **Notes tab**: TreeView displaying notes. Jumps to corresponding line upon double-click.
   - **Scratchpad tab**: ListBox containing loose idea cards. Supports title filtering/searching and deleting selected cards. Double-clicking jumps to the corresponding card line.
   - **Goal tab**: Fully ported WPF GoalPanel showing Session and Overall word counts, page counts, targets, progress rings, and timer controls (Start/Pause/Stop/Reset).
3. **Throttled parsing loop**:
   - Document changes throttle-parsed asynchronously every `250ms` using `FountainParser` and `ScreenplayPageEstimator` to build the tree views and refresh target indicators.

---

## Next Steps: Phase 2 - Screenplay Editor Parity

The next agent should proceed with Phase 2, which focuses on:
- Restoring screenplay margins, page-like borders, and typography (Courier Prime/New).
- Adding autocomplete popups for character names, parentheticals, and transitions.

### Key Starting Points

1. **Editor Styling**:
   - Currently, the screenplay editor in [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml) is a plain `TextBox` wrapped in a `ScrollViewer` and a `ScaleTransform`.
   - Update its visual styling to look like a clean paper document with page margins and soft drop shadows, matching the original WPF app.
2. **Autocomplete Suggestions**:
   - The VM already has placeholder properties/methods for autocomplete:
     - `AutoCompleteSuggestions`
     - `IsAutoCompleteOpen`
     - `SelectedSuggestionIndex`
   - You need to add the `Popup` control inside [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml) and wire it up to show suggestions for characters, transitions, etc. as the user types. Refer to the backup WPF `MainWindow.xaml` lines 3801–3860 for how `AutoCompletePopup` was styled and positioned relative to the editor.

### Reference Files
- Original WPF main window: [MainWindow.xaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/original_wpf_backup/Passage/Passage.App/MainWindow.xaml)
- New Avalonia view: [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml)
- Main ViewModel: [MainWindowViewModel.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/ViewModels/MainWindowViewModel.cs)

---
*End of Handover*
