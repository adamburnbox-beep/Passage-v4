using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Passage.Parser;
using Passage.Core;
using Passage.Export;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Passage.Tests;

[TestClass]
public class Program
{
    public static int Main(string[] args)
    {
        Console.WriteLine("=== Running Passage Screenwriting Software Unit Tests ===");
        var failures = 0;
        var p = new Program();

        failures += RunTest("Test Parse Simple Scene Heading", p.TestParseSimpleSceneHeading);
        failures += RunTest("Test Parse Character and Dialogue", p.TestParseCharacterAndDialogue);
        failures += RunTest("Test Parse Parenthetical", p.TestParseParenthetical);
        failures += RunTest("Test Parse Explicit Line Overrides", p.TestParseExplicitLineOverrides);
        failures += RunTest("Test TextAnalysis Helper Methods", p.TestTextAnalysisHelperMethods);
        failures += RunTest("Test VM Instantiation", p.TestVMInstantiation);
        failures += RunTest("Test VM Drag and Drop Reordering", p.TestVMDragAndDropReordering);
        failures += RunTest("Test Markdown Mode Layout", p.TestMarkdownModeLayout);
        failures += RunTest("Test Live Formatting Updates", p.TestLiveFormattingUpdates);

        Console.WriteLine("\n=== Test Run Completed ===");
        if (failures == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("ALL TESTS PASSED SUCCESSFULLY!");
            Console.ResetColor();
            return 0;
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{failures} TEST(S) FAILED.");
            Console.ResetColor();
            return 1;
        }
    }

    static int RunTest(string testName, Action testAction)
    {
        Console.Write($"Running: {testName}... ");
        try
        {
            testAction();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("PASSED");
            Console.ResetColor();
            return 0;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("FAILED");
            Console.WriteLine(ex.ToString());
            Console.ResetColor();
            return 1;
        }
    }

    static void Assert(bool condition, string message)
    {
        Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(condition, message);
    }

    [TestMethod]
    public void TestParseSimpleSceneHeading()
    {
        var text = "INT. COFFEE SHOP - DAY\n\nThis is action text.";
        var parser = new FountainParser();
        var screenplay = parser.Parse(text);

        Assert(screenplay.Elements.Count == 2, $"Expected 2 elements, got {screenplay.Elements.Count}");
        Assert(screenplay.Elements[0] is SceneHeadingElement, "First element should be SceneHeadingElement");
        var heading = (SceneHeadingElement)screenplay.Elements[0];
        Assert(heading.Text == "INT. COFFEE SHOP - DAY", $"Incorrect heading text: '{heading.Text}'");

        Assert(screenplay.Elements[1] is ActionElement, "Second element should be ActionElement");
        var action = (ActionElement)screenplay.Elements[1];
        Assert(action.Text == "This is action text.", $"Incorrect action text: '{action.Text}'");

        // Test lowercase scene heading
        var lowercaseText = "int. coffee shop - day\n\nThis is action text.";
        var lowercaseScreenplay = parser.Parse(lowercaseText);
        Assert(lowercaseScreenplay.Elements.Count == 2, $"Expected 2 elements for lowercase, got {lowercaseScreenplay.Elements.Count}");
        Assert(lowercaseScreenplay.Elements[0] is SceneHeadingElement, "First lowercase element should be SceneHeadingElement");
        var lowercaseHeading = (SceneHeadingElement)lowercaseScreenplay.Elements[0];
        Assert(lowercaseHeading.Text.Equals("int. coffee shop - day", StringComparison.OrdinalIgnoreCase), $"Incorrect lowercase heading text: '{lowercaseHeading.Text}'");

        // Test slash and spaceless scene headings
        var complexText = "INT./EXT. CAR - MOVING - DAY\n\nint.room - night";
        var complexScreenplay = parser.Parse(complexText);
        Assert(complexScreenplay.Elements.Count == 2, $"Expected 2 elements, got {complexScreenplay.Elements.Count}");
        Assert(complexScreenplay.Elements[0] is SceneHeadingElement, "First complex element should be SceneHeadingElement");
        Assert(complexScreenplay.Elements[0].Text == "INT./EXT. CAR - MOVING - DAY", $"Incorrect heading text: '{complexScreenplay.Elements[0].Text}'");
        Assert(complexScreenplay.Elements[1] is SceneHeadingElement, "Second complex element should be SceneHeadingElement");
        Assert(complexScreenplay.Elements[1].Text == "int.room - night", $"Incorrect heading text: '{complexScreenplay.Elements[1].Text}'");
    }

    [TestMethod]
    public void TestParseCharacterAndDialogue()
    {
        var text = "INT. COFFEE SHOP - DAY\n\nJOHN\nWhat are you doing?";
        var parser = new FountainParser();
        var screenplay = parser.Parse(text);

        Assert(screenplay.Elements.Count == 3, $"Expected 3 elements, got {screenplay.Elements.Count}");
        Assert(screenplay.Elements[1] is CharacterElement, "Second element should be CharacterElement");
        var character = (CharacterElement)screenplay.Elements[1];
        Assert(character.CharacterName == "JOHN", $"Incorrect character name: '{character.CharacterName}'");

        Assert(screenplay.Elements[2] is DialogueElement, "Third element should be DialogueElement");
        var dialogue = (DialogueElement)screenplay.Elements[2];
        Assert(dialogue.Text == "What are you doing?", $"Incorrect dialogue text: '{dialogue.Text}'");
        Assert(dialogue.CharacterName == "JOHN", $"Incorrect character on dialogue: '{dialogue.CharacterName}'");
    }

    [TestMethod]
    public void TestParseParenthetical()
    {
        var text = "JOHN\n(smiling)\nI am writing a script.";
        var parser = new FountainParser();
        var screenplay = parser.Parse(text);

        Assert(screenplay.Elements.Count == 3, $"Expected 3 elements, got {screenplay.Elements.Count}");
        Assert(screenplay.Elements[0] is CharacterElement, "First element should be CharacterElement");
        
        Assert(screenplay.Elements[1] is ParentheticalElement, "Second element should be ParentheticalElement");
        var paren = (ParentheticalElement)screenplay.Elements[1];
        Assert(paren.Text == "smiling", $"Incorrect parenthetical text: '{paren.Text}'");

        Assert(screenplay.Elements[2] is DialogueElement, "Third element should be DialogueElement");
        var dialogue = (DialogueElement)screenplay.Elements[2];
        Assert(dialogue.Text == "I am writing a script.", $"Incorrect dialogue text: '{dialogue.Text}'");
    }

    [TestMethod]
    public void TestParseExplicitLineOverrides()
    {
        // Line 1 is Character, but we override it as Scene Heading via type overrides.
        // Remember line numbers are 1-based in lineTypeOverrides
        var text = "JOHN\n(smiling)\nI am writing a script.";
        var parser = new FountainParser();
        var overrides = new Dictionary<int, ScreenplayElementType>
        {
            { 1, ScreenplayElementType.SceneHeading }
        };
        var screenplay = parser.Parse(text, overrides);

        Assert(screenplay.Elements.Count > 0, "Expected parsed elements");
        Assert(screenplay.Elements[0] is SceneHeadingElement, "First element should be overridden to SceneHeadingElement");
        var heading = (SceneHeadingElement)screenplay.Elements[0];
        Assert(heading.Text == "JOHN", $"Expected overridden heading text 'JOHN', got '{heading.Text}'");
    }

    [TestMethod]
    public void TestTextAnalysisHelperMethods()
    {
        var headingCandidate = "INT. ROOM - NIGHT";
        Assert(TextAnalysis.LooksLikeSceneHeadingStart(headingCandidate.AsSpan()), "INT. should be recognized as scene heading start");
        
        var actionCandidate = "The room is dark.";
        Assert(!TextAnalysis.LooksLikeSceneHeadingStart(actionCandidate.AsSpan()), "Action text should not look like scene heading start");

        var uppercaseName = "MARY";
        Assert(TextAnalysis.IsUppercaseLike(uppercaseName), "MARY should be uppercase like");

        var mixedcaseName = "Mary";
        Assert(!TextAnalysis.IsUppercaseLike(mixedcaseName), "Mary should not be uppercase like");

        // New tests for slash/dot combinations and spaceless/false positives
        Assert(TextAnalysis.LooksLikeSceneHeadingStart("INT./EXT ROOM - DAY".AsSpan()), "INT./EXT should be recognized");
        Assert(TextAnalysis.LooksLikeSceneHeadingStart("ext/int.room - day".AsSpan()), "ext/int.room should be recognized (spaceless)");
        Assert(TextAnalysis.LooksLikeSceneHeadingStart("int.room".AsSpan()), "int.room should be recognized (spaceless)");
        
        Assert(!TextAnalysis.LooksLikeSceneHeadingStart("integral".AsSpan()), "integral should not be recognized");
        Assert(!TextAnalysis.LooksLikeSceneHeadingStart("extreme close up".AsSpan()), "extreme should not be recognized");
        Assert(!TextAnalysis.LooksLikeSceneHeadingStart("interior design".AsSpan()), "interior should not be recognized");
    }

    [TestMethod]
    public void TestVMInstantiation()
    {
        var vm = new Passage.App.ViewModels.MainWindowViewModel();
        Assert(vm != null, "MainWindowViewModel was not created");
    }

    [TestMethod]
    public void TestVMDragAndDropReordering()
    {
        var text = "# Act 1 [[id:d3b07384-d113-49c3-a55d-222a7f5a7e11]]\n= This is act 1 synopsis.\n\n. Scene 1 [[id:d3b07384-d113-49c3-a55d-222a7f5a7e12]]\n= This is scene 1 synopsis.\n\n. Scene 2 [[id:d3b07384-d113-49c3-a55d-222a7f5a7e13]]\n= This is scene 2 synopsis.\n";
        var vm = new Passage.App.ViewModels.MainWindowViewModel();
        vm.EditorContent = text;

        var method = typeof(Passage.App.ViewModels.MainWindowViewModel)
            .GetMethod("RefreshParsedDocument", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (method == null) throw new Exception("RefreshParsedDocument method not found");
        method.Invoke(vm, null);

        var parsedScreenplay = vm.GetType().GetField("_lastParsed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(vm) as ParsedScreenplay;
        if (parsedScreenplay != null)
        {
            foreach (var el in parsedScreenplay.Elements)
            {
                Console.WriteLine($"Element: '{el.Text}' Type={el.Type} Suppressed={el.IsSuppressed}");
            }
        }
        foreach (var card in vm.BeatBoardCards)
        {
            Console.WriteLine($"Card: '{card.Heading}' Type={card.Type}");
        }

        Assert(vm.BeatBoardCards.Count == 3, $"Expected 3 cards, got {vm.BeatBoardCards.Count}");
        var cardAct1 = vm.BeatBoardCards[0];
        var cardScene1 = vm.BeatBoardCards[1];
        var cardScene2 = vm.BeatBoardCards[2];

        // Move Card 2 (Scene 2) before Card 1 (Scene 1)
        vm.MoveBeatBoardCardText(cardScene2, cardScene1, false);
        method.Invoke(vm, null);

        // Verify the reordered order of cards
        Assert(vm.BeatBoardCards[0].Heading == "Act 1", "Card 0 should remain Act 1");
        Assert(vm.BeatBoardCards[1].Heading == "Scene 2", "Card 1 should now be Scene 2");
        Assert(vm.BeatBoardCards[2].Heading == "Scene 1", "Card 2 should now be Scene 1");

        // Now test Outline Node moving: Move Scene 1 above Scene 2 (which should move it back)
        Assert(vm.OutlineNodes.Count == 3, $"Expected 3 outline nodes, got {vm.OutlineNodes.Count}");
        var nodeScene1 = vm.OutlineNodes.FirstOrDefault(n => n.Title.Equals("Scene 1", StringComparison.OrdinalIgnoreCase));
        var nodeScene2 = vm.OutlineNodes.FirstOrDefault(n => n.Title.Equals("Scene 2", StringComparison.OrdinalIgnoreCase));
        
        if (nodeScene1 == null || nodeScene2 == null) throw new Exception("Outline nodes not found");

        vm.MoveOutlineNodeText(nodeScene1, nodeScene2, Passage.App.ViewModels.WorkspaceDropPosition.Above);
        method.Invoke(vm, null);

        Assert(vm.BeatBoardCards[1].Heading == "Scene 1", "Card 1 should be Scene 1 again after outline move");
        Assert(vm.BeatBoardCards[2].Heading == "Scene 2", "Card 2 should be Scene 2 again after outline move");
    }

    [TestMethod]
    public void TestMarkdownModeLayout()
    {
        var text = "INT. COFFEE SHOP - DAY\n\nJOHN\nWhat are you doing?";
        var parser = new FountainParser();
        var screenplay = parser.Parse(text);

        // Screenplay (default) Mode layout
        var (spTitlePages, spBodyPages) = ScreenplayLayoutBuilder.BuildPages(screenplay, isScreenplayMode: true);
        Assert(spBodyPages.Count > 0, "Expected body pages in Screenplay mode");
        var spLines = spBodyPages[0].Lines;
        
        // Find dialogue line in screenplay layout - it should be indented (DialogueIndent = 72)
        var spDiagLine = spLines.FirstOrDefault(l => l.Text.Equals("What are you doing?", StringComparison.OrdinalIgnoreCase));
        Assert(spDiagLine.X > ScreenplayLayoutBuilder.MarginLeft, "Dialogue should be indented in screenplay mode");

        // Markdown Mode layout
        var (mdTitlePages, mdBodyPages) = ScreenplayLayoutBuilder.BuildPages(screenplay, isScreenplayMode: false);
        Assert(mdBodyPages.Count > 0, "Expected body pages in Markdown mode");
        var mdLines = mdBodyPages[0].Lines;

        // Dialogue line in markdown layout should not be indented (X should equal MarginLeft)
        var mdDiagLine = mdLines.FirstOrDefault(l => l.Text.Equals("What are you doing?", StringComparison.OrdinalIgnoreCase));
        Assert(mdDiagLine.X == ScreenplayLayoutBuilder.MarginLeft, "Dialogue should not be indented in markdown mode");
        
        // Check character line too - in screenplay mode it is offset by CharacterIndent (144)
        var spCharLine = spLines.FirstOrDefault(l => l.Text.Equals("JOHN", StringComparison.OrdinalIgnoreCase));
        Assert(spCharLine.X > ScreenplayLayoutBuilder.MarginLeft, "Character name should be indented/centered in screenplay mode");
        
        var mdCharLine = mdLines.FirstOrDefault(l => l.Text.Equals("JOHN", StringComparison.OrdinalIgnoreCase));
        Assert(mdCharLine.X == ScreenplayLayoutBuilder.MarginLeft, "Character name should not be indented in markdown mode");
    }

    [TestMethod]
    public void TestLiveFormattingUpdates()
    {
        var vm = new Passage.App.ViewModels.MainWindowViewModel();

        // 1. Initial State should be Screenplay Mode
        Assert(vm.IsScreenplayMode, "Expected default mode to be Screenplay");

        // 2. Input Fountain text
        vm.EditorContent = "INT. COFFEE SHOP - DAY\n\nJOHN\n(smiling)\nWhat are you doing?";

        // Manually trigger the throttled refresh via reflection
        var refreshMethod = typeof(Passage.App.ViewModels.MainWindowViewModel)
            .GetMethod("RefreshParsedDocument", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (refreshMethod == null) throw new Exception("RefreshParsedDocument method not found");
        refreshMethod.Invoke(vm, null);

        // 3. Verify page preview lines are formatted as screenplay (X positions should be offset from left margin)
        Assert(vm.PreviewPages.Count > 0, "Expected generated preview pages");
        var screenplayPage = vm.PreviewPages[0];
        
        var spHeading = screenplayPage.Lines.FirstOrDefault(l => l.Text.Equals("INT. COFFEE SHOP - DAY", StringComparison.OrdinalIgnoreCase));
        var spChar = screenplayPage.Lines.FirstOrDefault(l => l.Text.Equals("JOHN", StringComparison.OrdinalIgnoreCase));
        var spParen = screenplayPage.Lines.FirstOrDefault(l => l.Text.Equals("(smiling)", StringComparison.OrdinalIgnoreCase));
        var spDiag = screenplayPage.Lines.FirstOrDefault(l => l.Text.Equals("What are you doing?", StringComparison.OrdinalIgnoreCase));

        Assert(spHeading != null, "Scene Heading not found in preview");
        Assert(spChar != null, "Character not found in preview");
        Assert(spParen != null, "Parenthetical not found in preview");
        Assert(spDiag != null, "Dialogue not found in preview");

        Assert(spHeading!.X == ScreenplayLayoutBuilder.MarginLeft, "Scene Heading should start at Left Margin");
        Assert(spChar!.X > ScreenplayLayoutBuilder.MarginLeft, "Character should be indented from Left Margin");
        Assert(spParen!.X > ScreenplayLayoutBuilder.MarginLeft, "Parenthetical should be indented from Left Margin");
        Assert(spDiag!.X > ScreenplayLayoutBuilder.MarginLeft, "Dialogue should be indented from Left Margin");

        // 4. Toggle Write Mode to Markdown
        vm.ToggleWriteModeCommand.Execute(null);
        Assert(!vm.IsScreenplayMode, "Expected mode to toggle to Markdown");

        // Refresh again to update the preview pages list in test environment
        refreshMethod.Invoke(vm, null);

        // 5. Verify all preview elements are now left-aligned in Markdown Mode (X == Left Margin)
        var markdownPage = vm.PreviewPages[0];
        var mdHeading = markdownPage.Lines.FirstOrDefault(l => l.Text.Equals("INT. COFFEE SHOP - DAY", StringComparison.OrdinalIgnoreCase));
        var mdChar = markdownPage.Lines.FirstOrDefault(l => l.Text.Equals("JOHN", StringComparison.OrdinalIgnoreCase));
        var mdParen = markdownPage.Lines.FirstOrDefault(l => l.Text.Equals("smiling", StringComparison.OrdinalIgnoreCase));
        var mdDiag = markdownPage.Lines.FirstOrDefault(l => l.Text.Equals("What are you doing?", StringComparison.OrdinalIgnoreCase));

        Assert(mdHeading != null, "Scene Heading not found in markdown preview");
        Assert(mdChar != null, "Character not found in markdown preview");
        Assert(mdParen != null, "Parenthetical not found in markdown preview");
        Assert(mdDiag != null, "Dialogue not found in markdown preview");

        Assert(mdHeading!.X == ScreenplayLayoutBuilder.MarginLeft, "Scene Heading should start at Left Margin in Markdown");
        Assert(mdChar!.X == ScreenplayLayoutBuilder.MarginLeft, "Character should start at Left Margin in Markdown");
        Assert(mdParen!.X == ScreenplayLayoutBuilder.MarginLeft, "Parenthetical should start at Left Margin in Markdown");
        Assert(mdDiag!.X == ScreenplayLayoutBuilder.MarginLeft, "Dialogue should start at Left Margin in Markdown");

        // 6. Test updating text in Markdown mode
        vm.EditorContent = "INT. COFFEE SHOP - DAY\n\nThis is a standard markdown document paragraph.";
        refreshMethod.Invoke(vm, null);

        var mdPage2 = vm.PreviewPages[0];
        var mdHeading2 = mdPage2.Lines.FirstOrDefault(l => l.Text.Equals("INT. COFFEE SHOP - DAY", StringComparison.OrdinalIgnoreCase));
        var mdPara = mdPage2.Lines.FirstOrDefault(l => l.Text.Equals("This is a standard markdown document paragraph.", StringComparison.OrdinalIgnoreCase));

        Assert(mdHeading2 != null, "Scene Heading not found after update");
        Assert(mdPara != null, "Paragraph not found after update");
        Assert(mdHeading2!.X == ScreenplayLayoutBuilder.MarginLeft, "Heading should be left-aligned");
        Assert(mdPara!.X == ScreenplayLayoutBuilder.MarginLeft, "Paragraph should be left-aligned");

        // 7. Toggle back to Screenplay Mode
        vm.ToggleWriteModeCommand.Execute(null);
        Assert(vm.IsScreenplayMode, "Expected mode to toggle back to Screenplay");
        refreshMethod.Invoke(vm, null);

        var spPage2 = vm.PreviewPages[0];
        var spHeading2 = spPage2.Lines.FirstOrDefault(l => l.Text.Equals("INT. COFFEE SHOP - DAY", StringComparison.OrdinalIgnoreCase));
        var spPara = spPage2.Lines.FirstOrDefault(l => l.Text.Equals("This is a standard markdown document paragraph.", StringComparison.OrdinalIgnoreCase));

        Assert(spHeading2 != null, "Scene Heading not found after toggle back");
        Assert(spPara != null, "Action not found after toggle back");

        Assert(spHeading2!.X == ScreenplayLayoutBuilder.MarginLeft, "Heading should start at Left Margin");
        Assert(spPara!.X == ScreenplayLayoutBuilder.MarginLeft, "Action paragraph should start at Left Margin");
    }
}
