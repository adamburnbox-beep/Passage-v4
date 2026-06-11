# Milestone: Linux GUI Parity

> **Status**: `Planning`
> **Objective**: Achieve functional and visual parity between the new Linux Avalonia app and the original Windows WPF application.

## 1. Information Gathering

To ensure a successful outcome, the following context has been gathered.

### ✅ **Available: Visual Source of Truth**

To achieve visual parity, visual references of the original Windows application's appearance and behavior have been provided.

*   **Screenshots:** `Screenshot_1.png`, `Screenshot_2.png`, `Screenshot_3.png` (assumed to be in the project root).
*   **Screen Recording:** Not yet provided, but screenshots will suffice for initial visual parity.

The `HANDOVER_LINUX_PORT.md` document mentions that original `.xaml` files are available in the git history. While helpful for understanding the structure, they are not a substitute for a direct visual reference of the rendered application.

### ✅ **Available: Functional Defect List**

The `HANDOVER_LINUX_PORT.md` document provides an excellent and detailed breakdown of completed work and remaining features. This will serve as the primary source for creating the functional execution plans.

## 2. Phased Execution Plan

As per the strategy in `GUI Parity Plan.md`, this milestone will be broken down into sequential phases. We will not proceed to the next phase until the current one is complete and verified.

---

### Phase 1: Critical Feature Implementation

**Status**: ⬜ Not Started
**Objective**: Restore core functionality that is currently missing or incomplete. Visuals will be secondary; the focus is on making the application functional.

**Key Tasks (derived from `HANDOVER_LINUX_PORT.md`):**
1.  **Implement Rich Text Editing**:
    *   **Problem**: The original WPF `RichTextBox` was replaced with a basic `TextBox`, losing all formatting.
    *   **Action**: Research and integrate a suitable rich text editor for Avalonia (e.g., `AvalonEdit`). The goal is to support basic screenplay formatting.
2.  **Connect Dialog ViewModels**:
    *   **Problem**: The `Find/Replace` and `Go to Line` dialogs are created but not connected to any logic.
    *   **Action**: Implement the `ViewModel` logic for these dialogs and connect them to the main editor view.
3.  **Enable Beat Board Editing**:
    *   **Problem**: The Beat Board is currently read-only.
    *   **Action**: Implement inline editing for card headings and descriptions, and recreate the `ComboBox` for selecting the card type (Act, Scene, etc.).
4.  **Recreate 'Go to Scene' Dialog**:
    *   **Problem**: This dialog is missing entirely.
    *   **Action**: Create the `GoToSceneDialog.axaml` and its corresponding ViewModel and logic.

---

### Phase 2: Visual & Component Reconstruction

**Status**: ⬜ Not Started
**Objective**: Replicate the look and feel of the original application using the provided visual references. This phase will begin once the visual source of truth is available.

**Key Tasks (derived from `HANDOVER_LINUX_PORT.md`):**
1.  **Style Beat Board Cards**:
    *   **Problem**: Basic card display exists.
    *   **Action**: Implement the custom `DataTemplate` and `ControlTemplate` for the Beat Board cards and watermark, matching the original design.
2.  **Implement Auto-Complete Popup**:
    *   **Problem**: The auto-complete feature is missing.
    *   **Action**: Re-implement the auto-complete logic using an Avalonia `Popup` that suggests elements as the user types in the editor.
3.  **Restore Context Menus**:
    *   **Problem**: Editor context menus are not yet ported.
    *   **Action**: Add right-click context menus to the main screenplay editor.
4.  **Implement Remaining UI Features**:
    *   **Action**: Port other missing UI elements like the Title Page dialog, Goal Panel, and Syntax Reference panel.

---

### Phase 3: Polish & Finalization

**Status**: ⬜ Not Started
**Objective**: Address minor bugs, improve UX, and ensure cross-platform stability.

**Key Tasks:**
1.  **Window State Restoration**:
    *   **Action**: Implement logic to save and restore the main window's size and position between sessions.
2.  **Drag and Drop**:
    *   **Action**: Implement drag-and-drop support where applicable (e.g., reordering beat board cards).
3.  **UX Review**:
    *   **Action**: Review the application against standard Linux UX/UI guidelines (especially for the COSMIC desktop environment) and make minor adjustments for native feel.
4.  **Final Testing**:
    *   **Action**: Complete the full testing checklist from `HANDOVER_LINUX_PORT.md`.

---

## Next Steps

1.  **Provide the "Visual Source of Truth"** as requested in Section 1.
2.  Once provided, I will create the detailed `PLAN.md` for **Phase 1** as per the GSD workflow.