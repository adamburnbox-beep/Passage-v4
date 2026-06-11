## User

[@Fix Passage Avalonia Linux GUI Errors](zed:///agent/thread/abe98ce8-009c-4fc1-b6d7-1d6f82a0433d?name=Fix+Passage+Avalonia+Linux+GUI+Errors)
The app now runs on Linux after having first been a Windows based app. However, it looks nothing like the original Windows app. Majority of the features are missing and it is largely non-functional.

What would be the smartest approach to prompting a coding agent to fix the new Linux-based code so that the app shows all the same features and functions that the original project had?

I have the original in a Github repo, if that helps.

## Assistant

<thinking>

The user wants advice on the "smartest approach to prompting a coding agent" to fix their Avalonia UI application after porting it from Windows to Linux.

The core problem is that while the app *runs* (it's no longer crashing), its GUI and features are missing or non-functional compared to the original Windows version, despite successfully running on Linux. The user has provided a detailed summary of previous troubleshooting steps regarding environment detection (`DISPLAY`, Wayland/X11) which seems unrelated to fixing the missing features/GUI functionality itself, but establishes the context that the project is an Avalonia application with platform-specific UI issues.

Since this is a meta-task—asking for advice on prompting another agent—I need to synthesize the technical details (Avalonia GUI, platform differences, feature parity) into best practices for prompt engineering aimed at software engineering agents.

The response should not be code changes but rather structured guidance. I will structure my advice around:
1.  **Goal Definition:** Clear statement of the desired outcome (feature and visual parity).
2.  **Information Gathering:** What context the agent needs (old code, new environment details, specific broken features).
3.  **Implementation Strategy:** How the agent should approach fixing platform-specific bugs (diffing, component-by-component testing).

I will avoid using any file manipulation tools since the request is advisory. I will focus on providing a comprehensive and actionable guide for the user to follow when they prompt the next agent.

Plan:
1. Acknowledge the goal (fixing feature/GUI parity after porting from Windows to Linux).
2. Provide structured advice on how to construct a prompt for an AI coding agent, focusing on clarity, scope, context, and validation loops.
</thinking>

This is a classic cross-platform development challenge, where functional parity is achieved before visual or behavioral parity. Since you are asking for the *smartest approach* to prompting another agent, I will provide a structured strategy that maximizes the chances of success, treating this as an architectural/process task rather than a simple code fix.

The key mistake most agents make when tackling this kind of problem is being too broad ("make it look like Windows"). You need to constrain the scope and break the task into verifiable components.

Here is the suggested process for prompting the coding agent:

***

### 💡 The Smart Prompting Strategy (Goal: Feature/Visual Parity)

The prompt must be structured, requiring the agent to act as a **Cross-Platform UI Engineer** with specific constraints.

#### 1. Establish the High-Level Goal and Constraints

Start by defining *what* success means. Do not let the agent assume "working" means "good enough."

**Key Instructions:**
*   **Goal:** Achieve complete functional and visual parity with the original Windows application using modern Linux GUI standards (e.g., GTK/Material Design if that is Avalonia's default on PopOS).
*   **Constraint 1: Feature Parity (Mandatory):** Every feature present in the original Windows app must be functionally reproducible on Linux, regardless of visual differences.
*   **Constraint 2: Visual Parity (Targeted):** The UI elements must mimic the look and feel of the Windows version *as closely as possible*, while respecting native Linux widget conventions where necessary for stability.

#### 2. Provide Exhaustive Context & Artifacts

The agent cannot guess what's missing. You need to give it three types of context:

| Type | What to Include | Why it helps |
| :--- | :--- | :--- |
| **A. The Source of Truth (Windows)** | A link/read-only snapshot of the original Windows GUI (e.g., a video recording, high-resolution screenshots, or even an exported `.xaml` file if available). | This sets the non-negotiable baseline for visual design and interaction flow. |
| **B. The Codebase** | Access to the entire current Linux source code (`/home/arosa/Code Projects/Passage Screenwriting Software - v4`). | Allows the agent to read, analyze, and modify existing components. |
| **C. The Failures (Defects List)** | A detailed, itemized list of discrepancies. *Do not just say "it looks wrong."* Be specific: e.g., "The 'Save' button on the Main Editor screen is missing its hover state/shadow," or "The text area in the Story Detail view truncates input after 200 characters (expected limit was 5,000)." | This turns vague complaints into quantifiable bugs that can be tracked and fixed sequentially. |

#### 3. Implement a Phased, Iterative Plan (Crucial Step)

Do not ask the agent to fix everything at once. You must use the `planner` or guide it to create an execution plan based on increasing complexity:

**Phase 1: Core Functionality & Layout (Highest Priority)**
*   **Task:** Verify that all major components and data flows work end-to-end (e.g., Can a user open, edit, save, and close a passage? Does the search function return results?).
*   **Agent Instruction:** Focus solely on *functionality*. Ignore visual bugs for now. Use unit tests if they exist, or write simple manual test cases that verify data state changes.

**Phase 2: Visual Component Reconstruction (Medium Priority)**
*   **Task:** Address the UI discrepancies identified in your defect list (from Step 2C). Work component by component.
*   **Agent Instruction:** "Using the provided screenshot/design guide, reconstruct the following components: [List of specific elements, e.g., 'The main toolbar', 'The sidebar navigation tree']. The primary goal is visual fidelity while maintaining Avalonia best practices."

**Phase 3: Polish and Edge Cases (Lowest Priority)**
*   **Task:** Address minor polish items—error messaging, animation timing, accessibility features, etc.
*   **Agent Instruction:** "Review the entire application against standard cross-platform UX guidelines for Linux/COSMIC desktop environments to improve user experience."

### 📝 Summary Prompt Template for the Agent

If you were writing this prompt now, it would look like this:

> **Role:** You are a Senior Cross-Platform UI Engineer specializing in Avalonia MVVM.
>
> **Goal:** Achieve feature and visual parity with the original Windows GUI of this application when running on Linux (PopOS/COSMIC).
>
> **Contexts Provided:** [List files, links, or artifacts provided].
>
> **Constraint Summary:** Functionality must be 100% preserved. Visual elements must match the Windows source-of-truth images provided.
>
> **Action Plan (Mandatory Sequence):**
> 1.  First, generate a detailed plan that breaks down the fix into sequential, verifiable sub-tasks using the Planner skill/tool.
> 2.  Start with Phase 1: Functional parity verification across all core data flows. Do not proceed to visual fixes until these flows are confirmed stable and repeatable.
> 3.  After confirming Phase 1 stability, tackle UI elements in manageable groups (e.g., "Fix the entire editor toolbar," then "Fix the sidebar navigation").
> 4.  For every fix, provide a small, reproducible test case (manual or code) that verifies both function and appearance *after* your change.

---
By giving the agent this level of structured direction—especially the staged approach and the clear definition of "success"—you elevate it from a simple coder to an architectural partner capable of managing the complexity of cross-platform development.

