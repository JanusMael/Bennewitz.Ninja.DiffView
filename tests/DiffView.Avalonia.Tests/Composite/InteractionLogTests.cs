using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media.TextFormatting;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using Avalonia.VisualTree;
using AvaloniaEdit.Rendering;
using Bennewitz.Ninja.DiffView.Core;
using Bennewitz.Ninja.DiffView.Tests.Inline;
using Microsoft.Extensions.Logging;

namespace Bennewitz.Ninja.DiffView.Tests.Composite;

/// <summary>
/// What the view's user did, written under <see cref="DiffViewLogCategories.Interaction"/> at
/// <c>Debug</c>: plan 00029's two pane seams — where a click landed, the selection a pointer
/// finished, a fold that opened — and since plan 00037 every act on the view's own surfaces, one line
/// an act and none for a pointer's motion or a scroll. A host that logs at <c>Information</c> is told
/// none of it; the demo and AgentBaseline raise the category.
/// </summary>
public sealed class InteractionLogTests
{
    [AvaloniaFact]
    public async Task A_drag_is_logged_once_at_release_as_the_selection_it_made()
    {
        using CompositeHost host = await Loaded();

        // Five moves with the button held: none of them may write a line.
        Drag(host, TextPoint(host, host.Left, line: 3, column: 1), TextPoint(host, host.Left, line: 5, column: 5));

        Assert.False(host.Left.TextArea.Selection.IsEmpty, "the drag selected nothing, so it proves nothing");
        LogRecord line = Assert.Single(Interactions(host.Logs));
        Assert.Equal(LogLevel.Debug, line.Level);

        // "namespace Sample", "{" and the four spaces before "public": 16 + 1 + 1 + 1 + 4.
        Assert.Equal("[Pane.Selection] pane=Left from=3:1 to=5:5 chars=23", line.Message);
    }

    [AvaloniaFact]
    public async Task A_click_says_which_surface_of_the_pane_it_landed_on()
    {
        using CompositeHost host = await Loaded();

        Click(host, TextPoint(host, host.Left, line: 3, column: 4));
        Click(host, MarginPoint(host, host.Left.LineNumberMargin, host.Left, line: 4));
        Click(host, MarginPoint(host, host.Left.ChangeMarkerMargin, host.Left, line: 9));

        // The row above left line 2 is padding: the right side's inserted line sits beside it.
        Assert.Equal(1, host.Left.Metadata.PaddingBefore(2));
        Click(host, PaddingPoint(host, host.Left, line: 2));

        Assert.Equal(
            [
                "[Pane.Click] pane=Left button=Left region=Text at=3:4",
                "[Pane.Click] pane=Left button=Left region=LineNumberMargin at=4",
                "[Pane.Click] pane=Left button=Left region=ChangeMarkerMargin at=9",
                "[Pane.Click] pane=Left button=Left region=Padding at=2",
            ],
            Interactions(host.Logs).Select(r => r.Message));

        // At Debug, every one: a host at Information must be told none of it, which the level decides.
        Assert.All(Interactions(host.Logs), r => Assert.Equal(LogLevel.Debug, r.Level));
    }

    [AvaloniaFact]
    public async Task The_unified_pane_names_the_file_each_end_of_a_selection_belongs_to()
    {
        (string left, string right) = CompositeHost.SmallFixture();
        using InlineHost host = new(width: 900, height: 900);
        host.Show();
        await host.LoadAsync(left, right);
        InlineHost.Layout();
        DiffPanePresenter pane = host.Pane;

        // The constructor's modified pair: its removal from the left file, then its addition from the right.
        int removed = UnifiedLineOf(pane, DiffSide.Left, 9);
        int added = UnifiedLineOf(pane, DiffSide.Right, 11);
        Assert.Equal(removed + 1, added);

        Point from = TextPoint(host.Window, pane, removed, column: 1);
        Point to = TextPoint(host.Window, pane, added, column: 5);
        Drag(host.Window, from, to);

        int characters = pane.Document.GetOffset(added, 5) - pane.Document.GetOffset(removed, 1);
        LogRecord line = Assert.Single(host.Logs.Records, r => r.Category == DiffViewLogCategories.Interaction);
        Assert.Equal($"[Pane.Selection] pane=Unified fromFile=Left from=9:1 toFile=Right to=11:5 chars={characters}", line.Message);
        Assert.Equal(LogLevel.Debug, line.Level);
    }

    [AvaloniaFact]
    public async Task Opening_a_fold_is_logged_with_the_rows_it_gives_back()
    {
        using CompositeHost host = new();
        host.Show();
        (string left, string right) = FoldingFixture.Pair();
        await host.LoadAsync(new PaneSource(left), new PaneSource(right));
        host.View.UnchangedContextRows = 0;
        CompositeHost.Layout();

        SideBySideDocument document = host.View.Document ?? throw new InvalidOperationException("No model.");
        FoldedRun run = host.View.ApplyFolds(0).FoldAt(0);
        (int First, int Last) lines = FoldPlan.LinesOf(document, run, DiffSide.Left)
                                      ?? throw new InvalidOperationException("A taken fold hides nothing.");
        host.Left.TextArea.Caret.Line = lines.First - 1;
        host.View.CommandFor(DiffCommand.ExpandFold).Execute(null);
        CompositeHost.Layout();

        LogRecord line = Assert.Single(Interactions(host.Logs), r => r.Message.StartsWith("[Fold.Opened]", StringComparison.Ordinal));
        Assert.Equal($"[Fold.Opened] firstRow={run.FirstRow + 1} lastRow={run.FirstRow + run.RowCount}", line.Message);
        Assert.Equal(LogLevel.Debug, line.Level);
    }

    [AvaloniaFact]
    public async Task A_host_logging_at_Information_is_told_nothing()
    {
        CapturingLoggerFactory quiet = new(LogLevel.Information);
        using CompositeHost host = await Loaded(quiet);

        Drag(host, TextPoint(host, host.Left, line: 3, column: 1), TextPoint(host, host.Left, line: 5, column: 5));
        Assert.False(host.Left.TextArea.Selection.IsEmpty, "the drag selected nothing, so it proves nothing");
        Click(host, TextPoint(host, host.Left, line: 3, column: 4));
        Click(host, PaddingPoint(host, host.Left, line: 2));

        // And every act plan 00037 added, each seen to have been done: a key's command and its landing,
        // a menu's choice, a copy arrow, an edit left to rest, the find bar, the connector.
        host.View.LeftReadOnly = false;
        host.View.RightReadOnly = false;
        host.View.LiveReDiff = false;
        host.Left.TextArea.Focus();
        Press(host, Key.F7, PhysicalKey.F7);
        Pick(host, host.Left, "NextChange");
        Assert.Equal(1, host.View.CurrentChangeIndex);
        host.Capture().Dispose();
        (Rect zone, _, _) = Assert.Single(host.Left.LineNumberMargin.LastCopyArrows, a => a.BlockIndex == 0);
        string right = host.Right.Document.Text;
        Click(host, ToWindow(host, host.Left.LineNumberMargin, zone.Center));
        Assert.NotEqual(right, host.Right.Document.Text);
        Type(host, host.Left, line: 3, "abc");
        host.Time.Advance(SideBySideDiffView.ActRest);
        CompositeHost.Layout();
        Press(host, Key.F, PhysicalKey.F, RawInputModifiers.Control);
        Assert.True(host.View.FindBar!.QueryBox!.Focus(), "the query box took no focus, so the typing would land elsewhere");
        host.Window.KeyTextInput("name");
        await RestAsync(host, SideBySideDiffView.ActRest);
        Press(host, Key.Enter, PhysicalKey.Enter);
        Assert.Equal(0, host.View.CurrentFindMatchIndex);
        host.Capture().Dispose();
        ChangeBlock tallest = host.View.Document!.Blocks.MaxBy(b => b.RowCount)!;
        Click(host, ToWindow(host, host.View.Gutter!, Inside(host.View.Gutter!, tallest)));
        Assert.Equal(tallest.Index, host.View.CurrentChangeIndex);

        Assert.Empty(Interactions(quiet));

        // Not a deaf host: the same session's builds reached it.
        Assert.Contains(quiet.Records, r => r.Category == DiffViewLogCategories.Build);
    }

    [AvaloniaFact]
    public async Task No_interaction_line_carries_document_text()
    {
        const string sentinel = "SENTINEL_7f3a9c";
        (string left, string right) = CompositeHost.SmallFixture();
        using CompositeHost host = new(width: 900, height: 700);
        host.Show();
        await host.LoadAsync(
            left.Replace("Greeter", sentinel, StringComparison.Ordinal),
            right.Replace("Greeter", sentinel + "2", StringComparison.Ordinal));
        CompositeHost.Layout();

        // Line 5 is "    public sealed class " and the sentinel: select all of it, then click inside it.
        Drag(host, TextPoint(host, host.Left, line: 5, column: 1), TextPoint(host, host.Left, line: 5, column: 40));
        Click(host, TextPoint(host, host.Left, line: 5, column: 30));

        // Plan 00037's acts, each over the sentinel: its line copied across by a menu, then sought by the
        // find bar — the query Ctrl+F takes from the selection holding it, and the sentinel typed after
        // that — and typed into a pane, every line left to rest.
        host.View.LeftReadOnly = false;
        host.View.RightReadOnly = false;
        host.Left.TextArea.Focus();
        Drag(host, TextPoint(host, host.Left, line: 5, column: 1), TextPoint(host, host.Left, line: 5, column: 40));
        Pick(host, host.Left, "CopyToRight");
        Press(host, Key.F, PhysicalKey.F, RawInputModifiers.Control);
        Assert.Contains(sentinel, host.View.FindQuery, StringComparison.Ordinal);
        Assert.True(host.View.FindBar!.QueryBox!.Focus(), "the query box took no focus, so the typing would land elsewhere");
        host.Window.KeyTextInput(sentinel);
        await RestAsync(host, SideBySideDiffView.ActRest);
        Press(host, Key.Enter, PhysicalKey.Enter);
        Type(host, host.Left, line: 1, sentinel);
        host.Time.Advance(SideBySideDiffView.ActRest);
        CompositeHost.Layout();
        Assert.Contains(Interactions(host.Logs), r => r.Message.StartsWith("[Find.Query] ", StringComparison.Ordinal));
        Assert.Contains(Interactions(host.Logs), r => r.Message.StartsWith("[Pane.Edit] pane=Left ", StringComparison.Ordinal));

        Assert.NotEmpty(Interactions(host.Logs));
        Assert.DoesNotContain(host.Logs.Records, r => r.Everything.Contains(sentinel, StringComparison.Ordinal));
    }

    /// <summary>
    /// Found by the by-hand pass: a click that finds a selection and leaves it — on a copy arrow, which
    /// takes the press — was written as the selection all over again, and the click not at all.
    /// </summary>
    [AvaloniaFact]
    public async Task A_click_that_leaves_a_selection_as_it_was_is_written_as_the_click()
    {
        using CompositeHost host = await Loaded();
        host.View.RightReadOnly = false;
        CompositeHost.Layout();
        Drag(host, TextPoint(host, host.Left, line: 3, column: 1), TextPoint(host, host.Left, line: 5, column: 5));
        host.Capture().Dispose();

        // The first block is the right side's inserted line, so the left pane's arrow for it sits in
        // the padding above left line 2.
        (Rect zone, _, _) = Assert.Single(host.Left.LineNumberMargin.LastCopyArrows, a => a.BlockIndex == 0);
        Click(host, host.Left.LineNumberMargin.TranslatePoint(zone.Center, host.Window)
                    ?? throw new InvalidOperationException("The margin is not in the window."));

        // The copy the arrow asked for is an act of its own, written at the press the arrow takes, ahead
        // of the click's own line at the release.
        Assert.False(host.Left.TextArea.Selection.IsEmpty, "the arrow cleared the selection, so the click proves nothing");
        Assert.Equal(
            [
                "[Pane.Selection] pane=Left from=3:1 to=5:5 chars=23",
                "[Pane.Copy] pane=Left to=Right block=1 source=pointer",
                "[Pane.Click] pane=Left button=Left region=LineNumberMargin at=2",
            ],
            Interactions(host.Logs).Select(r => r.Message));
    }

    /// <summary>A right-click leaves the caret where it was, so the caret cannot say where the click landed.</summary>
    [AvaloniaFact]
    public async Task A_right_click_is_written_where_the_pointer_was_because_it_leaves_the_caret()
    {
        using CompositeHost host = await Loaded();
        Assert.Equal(1, host.Left.TextArea.Caret.Line);

        Point at = TextPoint(host, host.Left, line: 9, column: 5);
        host.Window.MouseDown(at, MouseButton.Right);
        host.Window.MouseUp(at, MouseButton.Right);
        CompositeHost.Layout();

        Assert.Equal(1, host.Left.TextArea.Caret.Line);
        Assert.Equal(["[Pane.Click] pane=Left button=Right region=Text at=9"], Interactions(host.Logs).Select(r => r.Message));
    }

    /// <summary>
    /// Found by the by-hand pass: a fold's placeholder takes the press, so the caret stays where it was
    /// and was written as though the click had landed there. The press opens the fold, so its line
    /// comes first.
    /// </summary>
    [AvaloniaFact]
    public async Task A_click_on_a_fold_placeholder_is_written_at_its_line_after_the_fold_it_opened()
    {
        using CompositeHost host = new();
        host.Show();
        (string left, string right) = FoldingFixture.Pair();
        await host.LoadAsync(new PaneSource(left), new PaneSource(right));
        SideBySideDocument document = host.View.Document ?? throw new InvalidOperationException("No model.");
        FoldedRun run = host.View.ApplyFolds(contextRows: 0).FoldAt(0);
        CompositeHost.Layout();
        (int First, int Last) lines = FoldPlan.LinesOf(document, run, DiffSide.Left)
                                      ?? throw new InvalidOperationException("A taken fold hides nothing.");
        int header = lines.First - 1;

        // Below the fold, so a caret left where it was cannot pass for the click.
        host.Left.TextArea.Caret.Line = lines.Last + 1;
        CompositeHost.Layout();
        Assert.NotEqual(header, host.Left.TextArea.Caret.Line);

        Click(host, PlaceholderPoint(host, header));

        Assert.Equal(
            [$"[Fold.Opened] firstRow={run.FirstRow + 1} lastRow={run.FirstRow + run.RowCount}", $"[Pane.Click] pane=Left button=Left region=Text at={header}"],
            Interactions(host.Logs).Select(r => r.Message));
    }

    // ── Plan 00037 step 4: every act on the view's own surfaces ───────────────────────────

    [AvaloniaFact]
    public async Task A_key_map_command_is_written_by_its_name_and_a_navigation_by_where_it_landed()
    {
        using CompositeHost host = await Loaded();
        int count = host.View.ChangeCount;
        Assert.True(count >= 2, $"the pair has {count} changes, so walking two of them proves nothing");
        host.Left.TextArea.Focus();
        CompositeHost.Layout();

        Press(host, Key.F7, PhysicalKey.F7);
        Press(host, Key.F7, PhysicalKey.F7);
        Assert.Equal(1, host.View.CurrentChangeIndex);

        // Next at the last change moves nothing, and says where it is all the same: a line written only
        // when the index moved would say nothing here, which reads as a command that never ran.
        host.View.CurrentChangeIndex = count - 1;
        CompositeHost.Layout();
        Press(host, Key.F7, PhysicalKey.F7);
        Assert.Equal(count - 1, host.View.CurrentChangeIndex);

        // A chord whose command cannot run runs nothing, so it writes nothing: Escape with no find bar open.
        Assert.False(host.View.IsFindBarOpen);
        Press(host, Key.Escape, PhysicalKey.Escape);

        Assert.Equal(
            [
                "[Diff.Command] command=NextChange source=keyboard",
                $"[Diff.Landed] change=1 count={count}",
                "[Diff.Command] command=NextChange source=keyboard",
                $"[Diff.Landed] change=2 count={count}",
                "[Diff.Command] command=NextChange source=keyboard",
                $"[Diff.Landed] change={count} count={count}",
            ],
            Interactions(host.Logs).Select(r => r.Message));
        Assert.All(Interactions(host.Logs), r => Assert.Equal(LogLevel.Debug, r.Level));
    }

    [AvaloniaFact]
    public async Task A_copy_from_the_keyboard_says_the_lines_it_sends_or_else_the_block()
    {
        using CompositeHost host = await Loaded();
        host.View.RightReadOnly = false;
        host.Left.TextArea.Focus();
        SelectLines(host.Left, 9, 11);
        Press(host, Key.Right, PhysicalKey.ArrowRight, RawInputModifiers.Alt);
        await host.WaitForReDiffAsync();

        // With nothing selected the chord copies the current change, and the line names it.
        host.Left.TextArea.Focus();
        host.Left.TextArea.ClearSelection();
        host.View.CurrentChangeIndex = 0;
        CompositeHost.Layout();
        Press(host, Key.Right, PhysicalKey.ArrowRight, RawInputModifiers.Alt);

        Assert.Equal(
            [
                "[Diff.Command] command=CopyToRight source=keyboard pane=Left firstLine=9 lastLine=11",
                "[Diff.Command] command=CopyToRight source=keyboard block=1",
            ],
            Lines(host.Logs, "[Diff.Command]"));
    }

    [AvaloniaFact]
    public async Task A_choice_from_a_menu_is_written_by_its_verb_or_its_header_and_by_the_menu_it_was_made_in()
    {
        using CompositeHost host = await Loaded();
        host.View.RightReadOnly = false;
        host.View.LiveReDiff = false;
        host.View.PaneContextMenuOpening += (_, e) =>
            e.Items.Add(new DiffMenuItem { Header = "A host's entry", Command = new DelegateCommand(static () => { }) });
        int count = host.View.ChangeCount;

        // Asked for from the keyboard, so the selection stays: the copy names the lines it sends.
        host.Left.TextArea.Focus();
        SelectLines(host.Left, 9, 11);
        Pick(host, host.Left, "CopyToRight");
        Pick(host, host.Left, "NextChange");
        Pick(host, host.Left, header: "A host's entry");

        // The connector's menu is about the block under the pointer, which the current change is not.
        host.Capture().Dispose();
        ChangeConnectorGutter gutter = host.View.Gutter!;
        ChangeBlock block = host.View.Document!.Blocks.MaxBy(b => b.RowCount)!;
        Assert.NotEqual(host.View.CurrentChangeIndex, block.Index);
        Click(host, ToWindow(host, gutter, Inside(gutter, block)), MouseButton.Right);
        Choose(host.View.LastMenu, "GoToChange");

        Assert.Equal(
            [
                "[Diff.Command] command=CopyToRight source=menu menu=\"left pane\" pane=Left firstLine=9 lastLine=11",
                "[Diff.Command] command=NextChange source=menu menu=\"left pane\"",
                $"[Diff.Landed] change=1 count={count}",
                "[Diff.Command] header=\"A host's entry\" source=menu menu=\"left pane\"",
                $"[Diff.Command] command=GoToChange source=menu menu=\"connector\" block={block.Index + 1}",
                $"[Diff.Landed] change={block.Index + 1} count={count}",
            ],
            Lines(host.Logs, "[Diff."));
    }

    [Fact]
    public void A_menu_is_named_by_the_surface_it_opened_on_and_the_side_it_belongs_to()
    {
        static DiffPaneContext On(DiffPaneRegion region, DiffSide? side, bool unified = false) =>
            new(region, side, LineNumber: 1, SourceSide: side, SourceLine: 1, Row: 0, Block: null, DiffLineKind.Unchanged,
                SelectedLines: null, IsUnified: unified, IsReadOnly: true);

        Assert.Equal(
            [
                "left pane", "right number margin", "left change markers", "connector", "right overview map",
                "overview map", "unified pane", "unified number margin", "right header",
            ],
            [
                DiffViewLog.MenuName(On(DiffPaneRegion.Text, DiffSide.Left)),
                DiffViewLog.MenuName(On(DiffPaneRegion.LineNumberMargin, DiffSide.Right)),
                DiffViewLog.MenuName(On(DiffPaneRegion.ChangeMarkerMargin, DiffSide.Left)),
                DiffViewLog.MenuName(On(DiffPaneRegion.ConnectorGutter, side: null)),
                DiffViewLog.MenuName(On(DiffPaneRegion.OverviewMap, DiffSide.Right)),

                // The map's marker column, between its two lanes, belongs to neither side.
                DiffViewLog.MenuName(On(DiffPaneRegion.OverviewMap, side: null)),
                DiffViewLog.MenuName(On(DiffPaneRegion.Text, side: null, unified: true)),
                DiffViewLog.MenuName(On(DiffPaneRegion.LineNumberMargin, side: null, unified: true)),
                DiffViewLog.MenuName(new DiffHeaderContext(DiffSide.Right, "right.txt", Detail: null, IsDirty: false, IsReadOnly: true)),
            ]);
    }

    [AvaloniaFact]
    public async Task A_save_chosen_from_a_header_menu_says_what_came_of_it_after_the_edit_it_saved()
    {
        string directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"diffview-log-{Guid.NewGuid():N}")).FullName;
        try
        {
            string path = Path.Combine(directory, "left.txt");
            File.WriteAllText(path, "one\ntwo\n");
            using CompositeHost host = new(width: 900, height: 700);
            host.Show();
            await host.LoadAsync(PaneSource.FromFile(path), new PaneSource("one\nTWO\n"));
            host.View.LeftReadOnly = false;
            host.View.LiveReDiff = false;
            CompositeHost.Layout();

            // Typed and saved before the typing rested: the edit's line comes first all the same.
            Type(host, host.Left, line: 1, "x");
            Pick(host, host.View.LeftHeader!, "Save");

            // Someone else writes the file while the pane holds newer edits, so the save writes nothing and says so.
            Type(host, host.Left, line: 1, "y");
            File.WriteAllText(path, "theirs\n");
            Pick(host, host.View.LeftHeader!, "Save");

            // A revert puts the source's text back, which the side's line says once it rests.
            Pick(host, host.View.LeftHeader!, "Revert");
            await host.WaitForBuildAsync();
            host.Time.Advance(SideBySideDiffView.ActRest);
            CompositeHost.Layout();

            Assert.Equal(
                [
                    "[Pane.Edit] pane=Left firstLine=1 lastLine=1 linesAdded=0 linesRemoved=0",
                    "[Diff.Command] command=Save source=menu menu=\"left header\"",
                    "[Pane.Save] pane=Left outcome=Saved",
                    "[Pane.Edit] pane=Left firstLine=1 lastLine=1 linesAdded=0 linesRemoved=0",
                    "[Diff.Command] command=Save source=menu menu=\"left header\"",
                    "[Pane.Save] pane=Left outcome=ChangedOnDisk",
                    "[Diff.Command] command=Revert source=menu menu=\"left header\"",
                    "[Pane.Edit] pane=Left firstLine=1 lastLine=3 linesAdded=2 linesRemoved=2",
                ],
                Interactions(host.Logs).Select(r => r.Message));
        }
        finally
        {
            try
            {
                Directory.Delete(directory, recursive: true);
            }
            catch (IOException)
            {
                // A leaked temp directory is not worth failing a test over.
            }
        }
    }

    [AvaloniaFact]
    public async Task An_edit_is_written_once_it_rests_and_ahead_of_a_command_made_before_it_rested()
    {
        using CompositeHost host = await Loaded();
        host.View.LeftReadOnly = false;
        host.View.LiveReDiff = false;
        CompositeHost.Layout();

        // Three keystrokes are one edit, and it waits for the whole rest.
        Type(host, host.Left, line: 3, "a");
        Type(host, host.Left, line: 3, "b");
        Type(host, host.Left, line: 3, "c");
        host.Time.Advance(SideBySideDiffView.ActRest - Tick);
        CompositeHost.Layout();
        Assert.Empty(Interactions(host.Logs));
        host.Time.Advance(Tick);
        CompositeHost.Layout();

        // Typed, and F7 pressed inside the rest: the edit is written first, as it was made.
        Type(host, host.Left, line: 5, "x");
        Press(host, Key.F7, PhysicalKey.F7);

        // And an edit written ahead of its rest is not written again when the rest comes due.
        host.Time.Advance(SideBySideDiffView.ActRest);
        CompositeHost.Layout();

        Assert.Equal(
            [
                "[Pane.Edit] pane=Left firstLine=3 lastLine=3 linesAdded=0 linesRemoved=0",
                "[Pane.Edit] pane=Left firstLine=5 lastLine=5 linesAdded=0 linesRemoved=0",
                "[Diff.Command] command=NextChange source=keyboard",
                $"[Diff.Landed] change=1 count={host.View.ChangeCount}",
            ],
            Interactions(host.Logs).Select(r => r.Message));
    }

    [AvaloniaFact]
    public void A_rest_that_came_due_as_a_newer_line_was_armed_writes_nothing_of_its_own()
    {
        FakeTimeProvider time = new();
        RestingLine line = new();
        List<string> written = [];

        // The first rest comes due and posts its write; a newer line is armed before the post runs.
        line.Arm(time, SideBySideDiffView.ActRest, () => written.Add("first"));
        time.Advance(SideBySideDiffView.ActRest);
        line.Arm(time, SideBySideDiffView.ActRest, () => written.Add("second"));
        CompositeHost.Layout();
        Assert.Empty(written);
        Assert.True(line.IsPending);

        time.Advance(SideBySideDiffView.ActRest);
        CompositeHost.Layout();
        Assert.Equal(["second"], written);
    }

    [AvaloniaFact]
    public async Task An_edit_the_host_makes_is_written_as_its_own_and_never_one_line_with_the_readers()
    {
        using CompositeHost host = await Loaded();
        host.View.LeftReadOnly = false;
        host.View.LiveReDiff = false;
        CompositeHost.Layout();
        TextDocument left = host.View.LeftDocument;

        // The reader types, and the host edits inside the rest: the reader's line is written as the scope opens.
        Type(host, host.Left, line: 2, "a");
        using (host.View.BeginHostEdit())
        {
            left.Insert(left.GetLineByNumber(3).Offset, "b");
        }

        // The reader types inside the host's rest: the host's line is written first, never joined to the typing.
        Type(host, host.Left, line: 4, "c");

        // Two scopes one after the other are two lines, each scope's edits its own.
        using (host.View.BeginHostEdit())
        {
            left.Insert(left.GetLineByNumber(5).Offset, "d");
        }

        using (host.View.BeginHostEdit())
        {
            left.Insert(left.GetLineByNumber(6).Offset, "e");

            // A scope opened inside another is the outer one's, so its edit joins the outer scope's line.
            using (host.View.BeginHostEdit())
            {
                left.Insert(left.GetLineByNumber(7).Offset, "f");
            }
        }

        host.Time.Advance(SideBySideDiffView.ActRest);
        CompositeHost.Layout();

        Assert.Equal(
            [
                "[Pane.Edit] pane=Left firstLine=2 lastLine=2 linesAdded=0 linesRemoved=0",
                "[Pane.Edit] pane=Left firstLine=3 lastLine=3 linesAdded=0 linesRemoved=0 source=host",
                "[Pane.Edit] pane=Left firstLine=4 lastLine=4 linesAdded=0 linesRemoved=0",
                "[Pane.Edit] pane=Left firstLine=5 lastLine=5 linesAdded=0 linesRemoved=0 source=host",
                "[Pane.Edit] pane=Left firstLine=6 lastLine=7 linesAdded=0 linesRemoved=0 source=host",
            ],
            Interactions(host.Logs).Select(r => r.Message));
    }

    [AvaloniaFact]
    public async Task A_copy_arrow_is_written_as_what_it_asked_to_send()
    {
        using CompositeHost host = await Loaded();
        host.View.RightReadOnly = false;
        CompositeHost.Layout();
        host.Capture().Dispose();

        // The first block is the right side's inserted line, so the left pane's arrow for it is drawn in its padding.
        (Rect zone, _, _) = Assert.Single(host.Left.LineNumberMargin.LastCopyArrows, a => a.BlockIndex == 0);
        Click(host, host.Left.LineNumberMargin.TranslatePoint(zone.Center, host.Window) ?? throw new InvalidOperationException("The margin is not in the window."));
        await host.WaitForReDiffAsync();

        // A selection's arrow takes the number cell of its first line.
        host.Left.TextArea.Focus();
        SelectLines(host.Left, 9, 11);
        host.Capture().Dispose();
        (Rect bounds, _) = host.Left.LineNumberMargin.LastSelectionArrow ?? throw new InvalidOperationException("No selection arrow was drawn.");
        Click(host, host.Left.LineNumberMargin.TranslatePoint(bounds.Center, host.Window) ?? throw new InvalidOperationException("The margin is not in the window."));

        Assert.Equal(
            [
                "[Pane.Copy] pane=Left to=Right block=1 source=pointer",
                "[Pane.Copy] pane=Left to=Right firstLine=9 lastLine=11 source=pointer",
            ],
            Lines(host.Logs, "[Pane.Copy]"));
    }

    [AvaloniaFact]
    public async Task The_find_bars_acts_are_written_and_its_query_only_as_its_length()
    {
        // Wide enough for the whole bar in every culture CI runs: its one row runs past 900 px in German under Linux's
        // default font, its Close button starting at 933 px, and a click aimed there lands on nothing.
        using CompositeHost host = await Loaded(width: 1280);
        host.Left.TextArea.Focus();
        CompositeHost.Layout();
        Press(host, Key.F, PhysicalKey.F, RawInputModifiers.Control);
        DiffFindBar bar = host.View.FindBar ?? throw new InvalidOperationException("no find bar");
        Assert.True(bar.QueryBox!.Focus(), "the query box took no focus, so the typing would land elsewhere");
        CompositeHost.Layout();

        // Typed, and written once the typing rests: its length, never the query.
        host.Window.KeyTextInput("nam");
        await RestAsync(host, SideBySideDiffView.ActRest);
        host.Capture().Dispose();

        // A toggle, as the options it left.
        ClickPart(host, bar, DiffFindBar.MatchCasePart);
        await host.WaitForFindAsync();
        int matches = host.View.FindResult?.Matches.Count ?? 0;
        Assert.True(matches >= 3, $"\"nam\" matched {matches} times, so three steps through them prove nothing");

        // One more letter and Enter at once: the query's line comes first, as it was typed.
        bar.QueryBox.Focus();
        CompositeHost.Layout();
        host.Window.KeyTextInput("e");
        Press(host, Key.Enter, PhysicalKey.Enter);

        // The Next button, then F3 from the pane the match was revealed in, then the Close button.
        host.Capture().Dispose();
        ClickPart(host, bar, DiffFindBar.NextPart);
        Press(host, Key.F3, PhysicalKey.F3);
        host.Capture().Dispose();
        ClickPart(host, bar, DiffFindBar.ClosePart);
        Assert.False(host.View.IsFindBarOpen);

        Assert.Equal(
            [
                "[Diff.Command] command=OpenFind source=keyboard",
                "[Find.Query] queryLength=3",
                "[Find.Options] matchCase=true wholeWord=false regex=false changedRowsOnly=false scope=Both source=button",
                "[Find.Query] queryLength=4",
                "[Diff.Command] command=FindNext source=keyboard",
                $"[Find.Landed] match=1 count={matches}",
                "[Diff.Command] command=FindNext source=button",
                $"[Find.Landed] match=2 count={matches}",
                "[Diff.Command] command=FindNext source=keyboard",
                $"[Find.Landed] match=3 count={matches}",
                "[Diff.Command] command=CloseFind source=button",
            ],
            Interactions(host.Logs).Where(r => !r.Message.StartsWith("[Pane.", StringComparison.Ordinal)).Select(r => r.Message));
    }

    [AvaloniaFact]
    public async Task The_connector_writes_a_click_on_a_change_and_a_drag_of_the_splitter_once_where_it_ended()
    {
        using CompositeHost host = await Loaded();
        host.Capture().Dispose();
        ChangeConnectorGutter gutter = host.View.Gutter!;
        SideBySideDocument document = host.View.Document!;
        ChangeBlock tallest = document.Blocks.MaxBy(b => b.RowCount)!;
        Click(host, ToWindow(host, gutter, Inside(gutter, tallest)));

        // A drag on empty space, three moves and one line, at the release.
        Point empty = new(gutter.Bounds.Width / 2, gutter.TopOfRow(0) + (gutter.RowHeight / 2));
        Assert.Null(gutter.PolygonAt(empty));
        Point start = ToWindow(host, gutter, empty);
        host.Window.MouseDown(start, MouseButton.Left);
        foreach (double x in (double[])[20, 40, 60])
        {
            host.Window.MouseMove(start + new Point(x, 0), RawInputModifiers.LeftMouseButton);
        }

        host.Window.MouseUp(start + new Point(60, 0), MouseButton.Left);
        CompositeHost.Layout();
        string split = host.View.SplitRatio.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);

        // A press and a release with nothing between them moved no splitter, so they are no act.
        Point after = ToWindow(host, gutter, empty);
        host.Window.MouseDown(after, MouseButton.Left);
        host.Window.MouseUp(after, MouseButton.Left);
        CompositeHost.Layout();

        Assert.Equal(
            [
                $"[Connector.Click] block={tallest.Index + 1}",
                $"[Diff.Landed] change={tallest.Index + 1} count={document.Blocks.Count}",
                $"[Connector.Drag] split={split}",
            ],
            Interactions(host.Logs).Select(r => r.Message));
    }

    [AvaloniaFact]
    public async Task The_map_writes_a_click_where_it_jumped_and_a_drag_once_where_it_ended_and_nothing_for_the_wheel()
    {
        using CompositeHost host = new(width: 900, height: 400);
        host.Show();
        await host.LoadAsync(Repeated("a", 200) + Repeated("gone", 40) + Repeated("b", 200), Repeated("a", 200) + Repeated("b", 200));
        CompositeHost.Layout();
        host.Capture().Dispose();
        DiffMinimap map = host.View.Minimap!;
        List<int> jumps = [];
        map.JumpRequested += (_, row) => jumps.Add(row);
        Rect viewport = map.ViewportBounds ?? throw new InvalidOperationException("The map has no viewport box.");

        double outside = Math.Min(map.Bounds.Height - 1, viewport.Bottom + 40);
        Click(host, ToWindow(host, map, new Point(6, outside)));
        int clicked = Assert.Single(jumps);

        // The click scrolled the panes, so the box is read again before the drag starts inside it.
        jumps.Clear();
        CompositeHost.Layout();
        Point inside = new(6, (map.ViewportBounds ?? throw new InvalidOperationException("The map has no viewport box.")).Center.Y);
        host.Window.MouseDown(ToWindow(host, map, inside), MouseButton.Left);
        host.Window.MouseMove(ToWindow(host, map, inside + new Point(0, 20)), RawInputModifiers.LeftMouseButton);
        host.Window.MouseMove(ToWindow(host, map, inside + new Point(0, 40)), RawInputModifiers.LeftMouseButton);
        host.Window.MouseUp(ToWindow(host, map, inside + new Point(0, 40)), MouseButton.Left);
        CompositeHost.Layout();
        Assert.Equal(3, jumps.Count);
        int dragged = jumps[^1];

        // A notch of the wheel scrolls, and scrolling is no act.
        host.Window.MouseWheel(ToWindow(host, map, new Point(6, map.Bounds.Height / 2)), new Vector(0, -3));
        CompositeHost.Layout();
        Assert.Equal(4, jumps.Count);

        Assert.Equal([$"[Map.Click] row={clicked + 1}", $"[Map.Drag] row={dragged + 1}"], Interactions(host.Logs).Select(r => r.Message));
    }

    [AvaloniaFact]
    public async Task The_banners_and_the_strips_buttons_are_written_as_the_commands_they_ran()
    {
        (string left, string right) = CompositeHost.SmallFixture();
        using CompositeHost host = new(width: 900, height: 700);
        host.View.Builder = CompositeHost.FailingBuilder;
        host.Show();
        await host.LoadAsync(left, right);
        Assert.Equal(DiffViewState.Failed, host.View.State);

        host.View.Builder = CompositeHost.ZeroTimeBuilder;
        Invoke(host.View.BannerAction ?? throw new InvalidOperationException("The template has no banner action."));
        await host.WaitForBuildAsync();
        Assert.Equal(DiffViewState.Ready, host.View.State);

        host.View.Status.SetFailure("something failed");
        CompositeHost.Layout();
        (host.View.StatusStrip ?? throw new InvalidOperationException("The template has no strip.")).DismissCommand.Execute(null);
        CompositeHost.Layout();

        // Too different to align: the banner's action forces the alignment, and is written as it.
        (string unrelatedLeft, string unrelatedRight) = TooDifferent();
        host.View.LeftSource = unrelatedLeft;
        host.View.RightSource = unrelatedRight;
        await host.WaitForBuildAsync();
        Assert.Equal(DiffBannerKind.TooDifferentToAlign, host.View.BannerKind);
        Invoke(host.View.BannerAction ?? throw new InvalidOperationException("The template has no banner action."));
        await host.WaitForBuildAsync();
        Assert.True(host.View.ForceAlignment, "the banner's action forced nothing, so its line proves nothing");

        Assert.Equal(
            [
                "[Diff.Command] command=Retry source=button",
                "[Diff.Command] command=Dismiss source=button",
                "[Diff.Command] command=ForceAlign source=button",
            ],
            Interactions(host.Logs).Select(r => r.Message));
    }

    [AvaloniaFact]
    public async Task The_unified_view_writes_its_keys_its_menu_and_its_find_bar_as_the_side_by_side_view_does()
    {
        (string left, string right) = CompositeHost.SmallFixture();
        using InlineHost host = new(width: 900, height: 900);
        host.Show();
        await host.LoadAsync(left, right);
        InlineHost.Layout();
        int count = host.View.ChangeCount;
        host.Pane.TextArea.Focus();
        InlineHost.Layout();

        Press(host.Window, Key.F7, PhysicalKey.F7);
        host.Pane.RaiseEvent(new ContextRequestedEventArgs { RoutedEvent = Avalonia.Controls.Control.ContextRequestedEvent });
        InlineHost.Layout();
        Choose(host.View.LastMenu, "NextChange");
        Press(host.Window, Key.F, PhysicalKey.F, RawInputModifiers.Control);
        Press(host.Window, Key.Escape, PhysicalKey.Escape);

        Assert.Equal(
            [
                "[Diff.Command] command=NextChange source=keyboard",
                $"[Diff.Landed] change=1 count={count}",
                "[Diff.Command] command=NextChange source=menu menu=\"unified pane\"",
                $"[Diff.Landed] change=2 count={count}",
                "[Diff.Command] command=OpenFind source=keyboard",
                "[Diff.Command] command=CloseFind source=keyboard",
            ],
            host.Logs.Records.Where(r => r.Category == DiffViewLogCategories.Interaction).Select(r => r.Message));
    }

    [AvaloniaFact]
    public async Task The_unified_views_find_bar_writes_its_acts_as_the_side_by_side_views_does()
    {
        (string left, string right) = CompositeHost.SmallFixture();
        using InlineHost host = new(width: 900, height: 900);
        host.Show();
        await host.LoadAsync(left, right);
        InlineHost.Layout();
        host.Pane.TextArea.Focus();
        InlineHost.Layout();
        Press(host.Window, Key.F, PhysicalKey.F, RawInputModifiers.Control);
        DiffFindBar bar = host.View.FindBar ?? throw new InvalidOperationException("no find bar");
        Assert.True(bar.QueryBox!.Focus(), "the query box took no focus, so the typing would land elsewhere");
        InlineHost.Layout();

        // Typed, and written once the typing rests: its length, never the query.
        host.Window.KeyTextInput("nam");
        await RestAsync(host, SideBySideDiffView.ActRest);
        host.Capture().Dispose();

        // A toggle, as the options it left; this view's scope is always both.
        ClickPart(host.Window, bar, DiffFindBar.MatchCasePart);
        await host.WaitForFindAsync();
        int matches = host.View.FindResult?.Matches.Count ?? 0;
        Assert.True(matches >= 2, $"\"nam\" matched {matches} times, so a step there and back proves nothing");

        // One more letter and Enter at once: the query's line comes first, as it was typed.
        bar.QueryBox.Focus();
        InlineHost.Layout();
        host.Window.KeyTextInput("e");
        Press(host.Window, Key.Enter, PhysicalKey.Enter);

        // The Next button, the Previous button, then the Close button.
        host.Capture().Dispose();
        ClickPart(host.Window, bar, DiffFindBar.NextPart);
        host.Capture().Dispose();
        ClickPart(host.Window, bar, DiffFindBar.PreviousPart);
        host.Capture().Dispose();
        ClickPart(host.Window, bar, DiffFindBar.ClosePart);
        Assert.False(host.View.IsFindBarOpen);

        Assert.Equal(
            [
                "[Diff.Command] command=OpenFind source=keyboard",
                "[Find.Query] queryLength=3",
                "[Find.Options] matchCase=true wholeWord=false regex=false changedRowsOnly=false scope=Both source=button",
                "[Find.Query] queryLength=4",
                "[Diff.Command] command=FindNext source=keyboard",
                $"[Find.Landed] match=1 count={matches}",
                "[Diff.Command] command=FindNext source=button",
                $"[Find.Landed] match=2 count={matches}",
                "[Diff.Command] command=FindPrevious source=button",
                $"[Find.Landed] match=1 count={matches}",
                "[Diff.Command] command=CloseFind source=button",
            ],
            Interactions(host.Logs).Where(r => !r.Message.StartsWith("[Pane.", StringComparison.Ordinal)).Select(r => r.Message));
    }

    [AvaloniaFact]
    public async Task The_unified_views_banner_and_strip_are_written_as_the_side_by_side_views_are()
    {
        (string left, string right) = CompositeHost.SmallFixture();
        using InlineHost host = new(width: 900, height: 900);
        host.View.Builder = CompositeHost.FailingBuilder;
        host.Show();
        await host.LoadAsync(left, right);
        Assert.Equal(DiffViewState.Failed, host.View.State);

        host.View.Builder = CompositeHost.ZeroTimeBuilder;
        Invoke(host.View.BannerAction ?? throw new InvalidOperationException("The template has no banner action."));
        await host.WaitForBuildAsync();
        Assert.Equal(DiffViewState.Ready, host.View.State);

        host.View.Status.SetFailure("something failed");
        InlineHost.Layout();
        (host.View.StatusStrip ?? throw new InvalidOperationException("The template has no strip.")).DismissCommand.Execute(null);
        InlineHost.Layout();

        (string unrelatedLeft, string unrelatedRight) = TooDifferent();
        host.View.LeftSource = unrelatedLeft;
        host.View.RightSource = unrelatedRight;
        await host.WaitForBuildAsync();
        Assert.Equal(DiffBannerKind.TooDifferentToAlign, host.View.BannerKind);
        Invoke(host.View.BannerAction ?? throw new InvalidOperationException("The template has no banner action."));
        await host.WaitForBuildAsync();
        Assert.True(host.View.ForceAlignment, "the banner's action forced nothing, so its line proves nothing");

        Assert.Equal(
            [
                "[Diff.Command] command=Retry source=button",
                "[Diff.Command] command=Dismiss source=button",
                "[Diff.Command] command=ForceAlign source=button",
            ],
            Interactions(host.Logs).Select(r => r.Message));
    }

    private static async Task<CompositeHost> Loaded(CapturingLoggerFactory? logs = null, double width = 900)
    {
        (string left, string right) = CompositeHost.SmallFixture();
        CompositeHost host = new(width: width, height: 700, logs: logs);
        host.Show();
        await host.LoadAsync(left, right);
        CompositeHost.Layout();
        return host;
    }

    private static IReadOnlyList<LogRecord> Interactions(CapturingLoggerFactory logs) =>
        [.. logs.Records.Where(r => r.Category == DiffViewLogCategories.Interaction)];

    private static void Click(CompositeHost host, Point at, MouseButton button = MouseButton.Left)
    {
        host.Window.MouseDown(at, button);
        host.Window.MouseUp(at, button);
        CompositeHost.Layout();
    }

    private static void Drag(CompositeHost host, Point from, Point to) => Drag(host.Window, from, to);

    private static void Drag(Avalonia.Controls.Window window, Point from, Point to)
    {
        window.MouseDown(from, MouseButton.Left);
        foreach (double share in (double[])[0.2, 0.4, 0.6, 0.8, 1.0])
        {
            window.MouseMove(from + ((to - from) * share), RawInputModifiers.LeftMouseButton);
        }

        window.MouseUp(to, MouseButton.Left);
        CompositeHost.Layout();
    }

    private static Point TextPoint(CompositeHost host, DiffPanePresenter pane, int line, int column) =>
        TextPoint(host.Window, pane, line, column);

    /// <summary>Just inside the left edge of a character, on its line's text band, in window coordinates.</summary>
    private static Point TextPoint(Avalonia.Controls.Window window, DiffPanePresenter pane, int line, int column)
    {
        TextView view = pane.TextArea.TextView;
        VisualLine visual = view.GetOrConstructVisualLine(pane.Document.GetLineByNumber(line));
        TextLine text = visual.TextLines[0];
        double y = visual.GetTextLineVisualYPosition(text, VisualYPosition.TextMiddle) - view.VerticalOffset;
        double x = visual.GetTextLineVisualXPosition(text, visual.GetVisualColumn(column - 1)) - view.HorizontalOffset;
        return view.TranslatePoint(new Point(x + 1, y), window) ?? throw new InvalidOperationException("The text view is not in the window.");
    }

    /// <summary>The middle of a margin, beside a line's text.</summary>
    private static Point MarginPoint(CompositeHost host, Avalonia.Controls.Control margin, DiffPanePresenter pane, int line)
    {
        Point beside = TextPoint(host, pane, line, column: 1);
        Point inMargin = host.Window.TranslatePoint(beside, margin) ?? throw new InvalidOperationException("The margin is not in the window.");
        return margin.TranslatePoint(new Point(margin.Bounds.Width / 2, inMargin.Y), host.Window)
               ?? throw new InvalidOperationException("The margin is not in the window.");
    }

    /// <summary>Halfway down the padding above a line's text, a little way into the text area.</summary>
    private static Point PaddingPoint(CompositeHost host, DiffPanePresenter pane, int line)
    {
        TextView view = pane.TextArea.TextView;
        VisualLine visual = view.GetOrConstructVisualLine(pane.Document.GetLineByNumber(line));
        double textTop = visual.GetTextLineVisualYPosition(visual.TextLines[0], VisualYPosition.TextTop);
        double y = ((visual.VisualTop + textTop) / 2) - view.VerticalOffset;
        return view.TranslatePoint(new Point(20, y), host.Window) ?? throw new InvalidOperationException("The text view is not in the window.");
    }

    /// <summary>A little way into the fold placeholder at the end of <paramref name="headerLine"/>, in window coordinates.</summary>
    private static Point PlaceholderPoint(CompositeHost host, int headerLine)
    {
        TextView view = host.Left.TextArea.TextView;
        VisualLine visual = view.GetOrConstructVisualLine(host.Left.Document.GetLineByNumber(headerLine));
        FoldPlaceholderElement element = visual.Elements.OfType<FoldPlaceholderElement>().Single();
        Point inText = visual.GetVisualPosition(element.VisualColumn, VisualYPosition.TextMiddle) - view.ScrollOffset;
        return view.TranslatePoint(inText + new Vector(4, 0), host.Window)
               ?? throw new InvalidOperationException("The text view is not in the window.");
    }

    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(1);

    /// <summary>The interaction lines that start with <paramref name="prefix"/>, as written.</summary>
    private static IReadOnlyList<string> Lines(CapturingLoggerFactory logs, string prefix) =>
        [.. Interactions(logs).Select(r => r.Message).Where(m => m.StartsWith(prefix, StringComparison.Ordinal))];

    private static void Press(CompositeHost host, Key key, PhysicalKey physical, RawInputModifiers modifiers = RawInputModifiers.None) =>
        Press(host.Window, key, physical, modifiers);

    private static void Press(Avalonia.Controls.Window window, Key key, PhysicalKey physical, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        window.KeyPress(key, modifiers, physical, null);
        window.KeyRelease(key, modifiers, physical, null);
        CompositeHost.Layout();
    }

    /// <summary>Whole lines <paramref name="first"/> to <paramref name="last"/>, through the end of the last one's text.</summary>
    private static void SelectLines(DiffPanePresenter pane, int first, int last)
    {
        int start = pane.Document.GetLineByNumber(first).Offset;
        pane.Select(start, pane.Document.GetLineByNumber(last).EndOffset - start);
        CompositeHost.Layout();
    }

    /// <summary>Puts the caret at the start of <paramref name="line"/> and types <paramref name="text"/> there.</summary>
    private static void Type(CompositeHost host, DiffPanePresenter pane, int line, string text)
    {
        pane.TextArea.Focus();
        pane.TextArea.Caret.Offset = pane.Document.GetLineByNumber(line).Offset;
        CompositeHost.Layout();
        host.Window.KeyTextInput(text);
        CompositeHost.Layout();
    }

    /// <summary>Lets <paramref name="span"/> pass on the view's clock, then waits for any search it started.</summary>
    private static async Task RestAsync(CompositeHost host, TimeSpan span)
    {
        host.Time.Advance(span);
        CompositeHost.Layout();
        if (host.View.CurrentFind is { } find)
        {
            await find;
        }

        CompositeHost.Layout();
    }

    /// <summary>Lets <paramref name="span"/> pass on the unified view's clock, then waits for any search it started.</summary>
    private static async Task RestAsync(InlineHost host, TimeSpan span)
    {
        host.Time.Advance(span);
        InlineHost.Layout();
        if (host.View.CurrentFind is { } find)
        {
            await find;
        }

        InlineHost.Layout();
    }

    /// <summary>
    /// Asks <paramref name="owner"/> for its menu as the keyboard would, so a selection stays, and picks an
    /// entry from it: see <see cref="Choose"/>.
    /// </summary>
    private static void Pick(CompositeHost host, Avalonia.Controls.Control owner, string? id = null, string? header = null)
    {
        owner.RaiseEvent(new ContextRequestedEventArgs { RoutedEvent = Avalonia.Controls.Control.ContextRequestedEvent });
        CompositeHost.Layout();
        Choose(host.View.LastMenu, id, header);
    }

    /// <summary>
    /// Picks the entry of <paramref name="menu"/> whose id is <paramref name="id"/>, or for a host's entry,
    /// which has none, the one headed <paramref name="header"/> — through the built item's own command,
    /// which is what a pick runs and where the library writes it — and closes the menu.
    /// </summary>
    private static void Choose(Avalonia.Controls.ContextMenu? menu, string? id = null, string? header = null)
    {
        Assert.NotNull(menu);
        Avalonia.Controls.MenuItem item = Assert.Single(
            menu.Items.OfType<Avalonia.Controls.MenuItem>(),
            i => id is not null
                ? Avalonia.Automation.AutomationProperties.GetAutomationId(i) == id
                : (i.Header as Avalonia.Controls.TextBlock)?.Text == header);
        Assert.True(item.IsEnabled, $"the entry {id ?? header} is disabled, so picking it proves nothing");
        (item.Command ?? throw new InvalidOperationException($"The entry {id ?? header} has no command.")).Execute(item.CommandParameter);
        menu.Close();
        CompositeHost.Layout();
    }

    /// <summary>Clicks the part of <paramref name="owner"/>'s template named <paramref name="part"/>, at its centre, as a pointer does.</summary>
    private static void ClickPart(CompositeHost host, Avalonia.Controls.Control owner, string part) => ClickPart(host.Window, owner, part);

    /// <summary>Clicks the part of <paramref name="owner"/>'s template named <paramref name="part"/>, in whichever view's window holds it.</summary>
    private static void ClickPart(Avalonia.Controls.Window window, Avalonia.Controls.Control owner, string part)
    {
        Avalonia.Controls.Control control = Assert.Single(
            owner.GetVisualDescendants().OfType<Avalonia.Controls.Control>(), c => c.Name == part);
        Point at = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)
            ?? throw new InvalidOperationException("The control is not in the window.");
        Assert.True(
            new Rect(window.Bounds.Size).Contains(at),
            $"{part} is centred at {at}, outside the {window.Bounds.Size} window, so a click there lands on nothing.");
        window.MouseDown(at, MouseButton.Left);
        window.MouseUp(at, MouseButton.Left);
        CompositeHost.Layout();
    }

    /// <summary>A button pressed through its automation peer, which raises its click as a press does.</summary>
    private static void Invoke(Avalonia.Controls.Button button)
    {
        ((Avalonia.Automation.Provider.IInvokeProvider)Avalonia.Automation.Peers.ControlAutomationPeer.CreatePeerForElement(button)).Invoke();
        CompositeHost.Layout();
    }

    private static Point ToWindow(CompositeHost host, Avalonia.Visual visual, Point point) =>
        visual.TranslatePoint(point, host.Window) ?? throw new InvalidOperationException("The control is not in the window.");

    /// <summary>A point inside the polygon the connector draws for <paramref name="block"/>, halfway down its taller side.</summary>
    private static Point Inside(ChangeConnectorGutter gutter, ChangeBlock block)
    {
        ConnectorPolygon polygon = gutter.LastPolygons[block.Index];
        Point inside = new(gutter.Bounds.Width / 2, (polygon.LeftTop.Y + Math.Max(polygon.LeftBottom.Y, polygon.RightBottom.Y)) / 2);
        Assert.True(polygon.Contains(inside), "the point is outside the block's polygon, so a click there proves nothing");
        return inside;
    }

    private static string Repeated(string line, int count) => string.Concat(Enumerable.Repeat(line + "\n", count));

    /// <summary>Two sides unrelated and large, which the builder declines to align until it is told to force it.</summary>
    private static (string Left, string Right) TooDifferent() =>
        (string.Join("\n", Enumerable.Range(0, 6000).Select(i => $"L{i} {(i * 7919) % 1000}")),
            string.Join("\n", Enumerable.Range(0, 6000).Select(i => $"R{i} {(i * 104729) % 1000}")));

    /// <summary>The unified document's line that shows <paramref name="sourceLine"/> of one side's file.</summary>
    private static int UnifiedLineOf(DiffPanePresenter pane, DiffSide side, int sourceLine)
    {
        for (int line = 1; line <= pane.Document.LineCount; line++)
        {
            DiffPaneContext context = pane.ContextAt(line);
            if (context.SourceSide == side && context.SourceLine == sourceLine)
            {
                return line;
            }
        }

        throw new InvalidOperationException($"No unified line shows {side} line {sourceLine}.");
    }
}
