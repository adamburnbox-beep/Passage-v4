---
phase: 1
plan: 1
type: autonomous
wave: 1
depends_on: []
---

# Plan for Phase 1: Critical Feature Implementation

## Objective
Restore core functionality that is currently missing or incomplete. Visuals will be secondary; the focus is on making the application functional.

## Context
This plan is based on the `HANDOVER_LINUX_PORT.md` and `MILESTONE-GUI-PARITY.md` documents. The primary goal is to address the functional gaps identified in the porting process.

## Tasks

<task type="auto">
  <name>Implement Rich Text Editing with Avalonia.Controls.RichTextEditor</name>
  <files>
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/Passage.App/Passage.App.csproj
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/App.axaml
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/Views/MainWindow.axaml
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/Views/MainWindow.axaml.cs
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/ViewModels/MainWindowViewModel.cs
  </files>
  <action>
    The original WPF `RichTextBox` was replaced with a basic `TextBox`. This task involves integrating a suitable rich text editor for Avalonia. Based on research, `AvRichTextBox` (from `cuikp/AvRichTextBox` on GitHub) is chosen as it aims to mimic WPF's `RichTextBox` and supports basic formatting.
    
    1. Add the `AvRichTextBox` NuGet package to `Passage.App/Passage.App.csproj`.
    2. Include the necessary namespace in `Passage/App.axaml` or `MainWindow.axaml`.
    3. Include the editor theme in `Passage/App.axaml`.
    4. Replace the existing `TextBox` in `Passage/Views/MainWindow.axaml` with `avrtb:RichTextBox`.
    5. Update `MainWindow.axaml.cs` and `MainWindowViewModel.cs` to bind the `FlowDocument` content of the `RichTextBox` and handle basic text manipulation (e.g., loading/saving screenplay text).
    6. Ensure basic screenplay formatting (bold, italic, underline) can be applied and saved.
  </action>
  <verify>
    1. Launch the application.
    2. Open a screenplay file with rich text formatting (if available, otherwise apply some formatting manually).
    3. Verify that the rich text formatting is displayed correctly.
    4. Apply bold, italic, and underline formatting to text.
    5. Save the file and reopen it to confirm formatting persistence.
  </verify>
  <done>
    The main screenplay editor now uses `Avalonia.Controls.RichTextEditor` and supports basic rich text formatting, which persists across save/load operations.
  </done>
</task>

<task type="auto">
  <name>Connect Find/Replace and Go to Line Dialog ViewModels</name>
  <files>
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/Views/FindReplaceDialog.axaml.cs
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/Views/GoToLineDialog.axaml.cs
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/ViewModels/MainWindowViewModel.cs
    /home/arosa/Code Projects/Passage Screenwriting Software - v4/Passage/Views/MainWindow.axaml
  </files>
  <action>
    The `Find/Replace` and `Go to Line` dialogs have been created but are not yet connected to their respective ViewModels and logic.
    1. Implement the `ViewModel` logic for `FindReplaceDialog` to handle search, replace, and replace all operations within the `RichTextEditor`.
    2. Implement the `ViewModel` logic for `GoToLineDialog` to navigate to a specific line number in the `RichTextEditor`.
    3. Connect these dialogs to commands in `MainWindowViewModel` and ensure they can be opened from the main window (e.g., via menu items or keyboard shortcuts).
    4. Pass necessary data (e.g., current editor content, current caret position) to the dialog ViewModels.
  </action>
  <verify>
    1. Launch the application and open a screenplay.
    2. Open the "Find/Replace" dialog (Ctrl+F).
    3. Enter a search term and verify that "Find Next" highlights occurrences in the editor.
    4. Test "Replace" and "Replace All" functionality.
    5. Open the "Go to Line" dialog (Ctrl+G).
    6. Enter a line number and verify that the editor navigates to that line.
  </verify>
  <done>
    The `Find/Replace` and `Go to Line` dialogs are fully functional and integrated with the main editor, allowing users to perform text searches, replacements, and line navigation.
  </done>
</task>