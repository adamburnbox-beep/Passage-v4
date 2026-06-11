# Plan: Linux GUI Parity for Passage Screenwriting Software

The goal is to restore features, layout, and visual fidelity from the original Windows WPF version of Passage to the newly ported Linux Avalonia app. The current Avalonia version successfully builds and runs, but is missing critical components like the **Workspace Sidebar** (which includes Outline, Notes, Scratchpad, and Goal tabs), autocomplete suggestions, rich screenplay formatting, and fully integrated dialogs.

---

## User Review Required

> [!IMPORTANT]
> **WPF to Avalonia Component Choices:**
> 1. **Screenplay Editor (Rich Text vs. AvalonEdit):** The original app used WPF's native `RichTextBox` with a flow document to handle screenplay layout and formatting. In Avalonia, there is no direct equivalent. We propose using `AvalonEdit` (via `AvaloniaEdit` package) or extending `TextBox` with custom text formatting to ensure font rendering, margins, and autocomplete feel identical to the original.
> 2. **Drag and Drop:** Avalonia's drag-and-drop API differs from WPF's. We will implement native Avalonia Drag-and-Drop handlers for reordering outline nodes in the Workspace sidebar and cards in the Beat Board.

---

## Open Questions

> [!IMPORTANT]
> 1. **Visual Reference Validation:** Please confirm if the provided `Screenshot_2026-06-11_22-30-44.png`, `Screenshot_2026-06-11_22-32-55.png`, and `Screenshot_2026-06-11_22-33-09.png` represent the exact target designs you want us to match.
> 2. **Rich Text Editing Expectations:** Do you expect full rich-text editor features (like arbitrary bold/italic formatting on specific words), or is the editor primarily standard text with custom line-by-line Fountain syntax coloring/rendering?
> 3. **Goal Tracking System:** Should we re-implement the original timer-based recovery and session goals logic exactly as it was in the WPF app's `GoalTimerRuntime.cs` and `SessionStorage.cs` services?

---

## Proposed Changes

We propose a 5-phase approach to bring the application to full parity.

### Phase 1: Workspace Sidebar & Layout Restoration
*Restore the overall application structure, including the collapsible left workspace sidebar with its tabs.*

#### [MODIFY] [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml)
- Reorganize the root window grid to support a collapsible left column for the Workspace.
- Implement the collapsible panel header (`WorkspaceTitleText` and `<` button).
- Implement the TabControl within the sidebar for Outline, Notes, Scratchpad, and Goal views.

#### [NEW] [OutlineNodeViewModel.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/ViewModels/OutlineNodeViewModel.cs)
- Port the tree-node view model representing acts, sequences, scenes, and notes.

#### [NEW] [GoalPanel.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/GoalPanel.axaml) (with code-behind)
- Port the goal panel to Avalonia to show session and overall word counts, target configuration, and progress.

---

### Phase 2: Screenplay Editor Parity
*Restore screenplay styling, fonts, margins, line formatting, and auto-complete popup.*

#### [MODIFY] [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml)
- Set up a clean paper-like border margin with drop shadows for the editor canvas.
- Incorporate Courier Prime/New typography matching standard screenplay requirements.
- Add the `Popup` control for auto-complete options (character names, transitions, parentheticals).

---

### Phase 3: Dialogs and Service Integration
*Restore missing dialog windows and business logic connection.*

#### [NEW] [GoToSceneDialog.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/GoToSceneDialog.axaml) (with code-behind and VM)
- Implement scene navigation dialog.

#### [MODIFY] [FindReplaceDialog.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/FindReplaceDialog.axaml.cs) / [GoToLineDialog.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/GoToLineDialog.axaml.cs)
- Connect dialog buttons and inputs to the underlying document model text manipulation methods.

#### [NEW] [GoalTimerRuntime.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Services/GoalTimerRuntime.cs) & [RecoveryStorage.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Services/RecoveryStorage.cs)
- Re-introduce services for automatic script recovery, backup storage, and session timer goals.

---

### Phase 4: Beat Board & Outline Drag-and-Drop
*Support drag-and-drop card organization and interactive board controls.*

#### [MODIFY] [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml)
- Recreate nested templates for Acts, Sequences, and Scenes.
- Implement inline title/description editing on individual cards.
- Add Drag-and-Drop behaviors on the Beat Board container.

---

### Phase 5: Polish & UI Styling Parity
*Refining color schemes, hover states, icons, window state restoration, and Adwaita/COSMIC integration.*

#### [MODIFY] [App.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/App.axaml)
- Implement fine-grained styling resources matching the "Adwaita Desert" color palette.
- Implement window size and position restoration on application start/exit.

---

## Verification Plan

### Automated Tests
- Build and run the existing test suite:
  `dotnet test Passage/Passage.Tests/Passage.Tests.csproj`

### Manual Verification
- Run the application on Linux:
  `dotnet run --project Passage/Passage.App/Passage.App.csproj`
- Confirm Workspace toggle button `<` hides and shows the sidebar.
- Confirm tabs in the sidebar switch correctly and render nodes.
- Verify Fountain file loading, editing, saving, and rich screenplay presentation.
