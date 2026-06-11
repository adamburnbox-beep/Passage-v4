# Handover Document: Passage Linux Port - Phase 5 (Drag-and-Drop and Theme Polish)

**Status:** Phase 4 (Beat Board Inline Editing, Title Page, Context Menus, Window States) Complete. Ready for Phase 5.

---

## Phase 4 Accomplishments

We have successfully completed all core functional requirements of Phase 4:
1. **Window Size, Position, and State Restoration**:
   - Expanded `SessionState` to persist window bounds.
   - Added logic in `OnOpened()` and `OnClosing()` within `MainWindow.axaml.cs` to seamlessly save/restore window bounds and maximized/normal state.
2. **Title Page Configuration Dialog**:
   - Created `TitlePageViewModel` and `TitlePageDialog` displaying dynamic, live cover page previews in portrait layout (scaling to 8.5"x11" standard proportions).
   - Hooked up Fountain headers serialization (Title, Episode, Author, Credit, Source, Contact, Notes, Revision, Draft date) to the beginning of the script editor.
3. **Editor Context Menus**:
   - Integrated a right-click `ContextFlyout` on the main text editor.
   - Connected Cut/Copy/Paste items to code-behind handlers that interface directly with standard `TextBox` API methods.
   - Added menu options for Find/Replace and element type classification overrides (Action, Scene Heading, Character, etc.).
4. **Beat Board Inline Card Editing**:
   - Redesigned the card template inside `MainWindow.axaml` into a clean dual-state visual template toggle.
   - Included watermark placeholder support, custom save/cancel green action buttons, and type selection dropdowns.
   - Wired immediate script inline replacement and re-parsing in `MainWindowViewModel.cs`.
   - Connected card double-taps to navigate the script tab directly to the selected card's line.

---

## Next Steps: Phase 5 - Drag-and-Drop and Theme Polish

The next agent should proceed with Phase 5, focusing on:
- Implementing drag-and-drop card reordering on the **Beat Board**.
- Implementing drag-and-drop outline node reordering in the **Workspace Outline Sidebar**.
- Finalizing the visual theme color resources to match Linux COSMIC and Adwaita styling.

### 1. Drag-and-Drop in Avalonia (Technical Reference)
Unlike WPF which uses static DragDrop methods, Avalonia implements drag-and-drop through standard event handlers:
- **Initiating a Drag**: In a control's `PointerPressed` handler, check for a left mouse press and start dragging:
  ```csharp
  var dragData = new DataObject();
  dragData.Set("ContextType", myDraggedObject);
  var result = await DragDrop.DoDragDrop(pointerPressedEventArgs, dragData, DragDropEffects.Move);
  ```
- **Allowing Drop**: Set `DragDrop.AllowDrop="True"` on target panels or controls.
- **Handling Drag Over & Drop**:
  ```csharp
  private void OnDragOver(object? sender, DragEventArgs e)
  {
      // Check formatting/types and set e.DragEffects
      e.DragEffects = DragDropEffects.Move;
  }
  
  private void OnDrop(object? sender, DragEventArgs e)
  {
      var myObject = e.Data.Get("ContextType");
      // Perform reordering in VM collection or script text
  }
  ```

### 2. Beat Board Reordering
- Cards on the Beat Board represent structural Fountain blocks. Reordering them physically shifts their text segments (heading + synopsis blocks) in `EditorContent` and triggers a re-parse.
- The drag target can detect the insertion index based on relative mouse positions in the wrap panel.

### 3. Outline Node Reordering
- Moving scenes, sequences, or acts in the Outline tree structure should update their line index ranges in the script editor correspondingly.

---

## Reference Files
- [MainWindow.axaml](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml)
- [MainWindow.axaml.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/Views/MainWindow.axaml.cs)
- [MainWindowViewModel.cs](file:///home/arosa/Code%20Projects/Passage%20Screenwriting%20Software%20-%20v4/Passage/Passage.App/ViewModels/MainWindowViewModel.cs)
