using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Logging;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using Bennewitz.Ninja.DiffView;
using Bennewitz.Ninja.DiffView.Core;
using Bennewitz.Ninja.DiffView.Tests;

namespace Bennewitz.Ninja.AgentBaseline.Tests;

/// <summary>
/// Open item 52, Brian's of 2026-12-14: every verb acts on the section the window names. Take, Leave and Defer act while
/// that is the candidate's, Drop while it is the baseline's, and otherwise the verb does nothing and says which pane to
/// put the caret in.
/// </summary>
/// <remarks>
/// The section the window names is the one it marks, so each test reads the marks beside the line under the panes: a verb
/// is judged by what a person looking at the window could have told it would do. The window is driven as
/// <c>ReviewWindowTests</c> drives it, a button through its peer, which moves no keyboard, a key pressed in a pane, and a
/// caret put where a click in the text would put it.
/// </remarks>
public sealed class NamedSectionTests
{
    /// <summary>The seed: the title at line 1, One at 3 with its body at 5, Three at 7 with its body at 9.</summary>
    private const string Seed = "# Rules\n\n## One\n\nAlpha.\n\n## Three\n\nGamma.\n";

    /// <summary>One reworded, on the seed's lines.</summary>
    private const string OneReworded = "# Rules\n\n## One\n\nAlpha, reworded.\n\n## Three\n\nGamma.\n";

    /// <summary>Two, new, at lines 7 to 10 between One and Three.</summary>
    private const string TwoAdded = "# Rules\n\n## One\n\nAlpha.\n\n## Two\n\nBeta, new here.\n\n## Three\n\nGamma.\n";

    /// <summary>The seed under a line that is in no section: One is at lines 5 to 8, its body at 7.</summary>
    private const string Preamble = "Read this first.\n\n# Rules\n\n## One\n\nAlpha.\n\n## Three\n\nGamma.\n";

    /// <summary>One's mark in the seed and in <see cref="OneReworded"/>: its heading at line 3 to its rule at 5.</summary>
    private static readonly LineRange OneMarked = new(2, 3);

    /// <summary>The mark of a section at lines 7 to 9: Three's in the seed, Two's in <see cref="TwoAdded"/>.</summary>
    private static readonly LineRange AtLineSeven = new(6, 3);

    /// <summary><paramref name="seed"/> and <paramref name="candidates"/>, reviewed in the order given.</summary>
    private static ReviewQueue QueueOf(FixtureTree tree, string seed, params string[] candidates)
    {
        List<CorpusEntry> entries = [Entry(tree.Write("Seed/AGENTS.md", seed), "seed")];
        for (int i = 0; i < candidates.Length; i++)
        {
            entries.Add(Entry(tree.Write($"Machine{i + 1}/AGENTS.md", candidates[i]), $"machine {i + 1}"));
        }

        Corpus corpus = Corpus.Gather(CorpusRequest.Create(entries, seed: "seed", order: CorpusOrder.Listed));
        return corpus.Queue(cancellationToken: TestContext.Current.CancellationToken);
    }

    private static CorpusEntry Entry(string path, string label) =>
        new(path, label, new CandidateTarget(Path.GetFileName(path), null));

    /// <summary>Clicks <paramref name="button"/> through its automation peer, as <c>ReviewWindowTests</c> does.</summary>
    private static void Click(Button button)
    {
        ((IInvokeProvider)ControlAutomationPeer.CreatePeerForElement(button)).Invoke();
        ReviewHost.Layout();
    }

    [AvaloniaFact]
    public async Task A_drop_after_a_take_on_the_right_removes_nothing_and_says_which_pane_to_put_the_caret_in()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        ReviewSession session = await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded)));

        // Brian's pass of 2026-12-11: the left's caret is where it was left, in a section of its own, and the right is
        // walked by the keys and the section reached taken.
        ReviewHost.PutCaret(host.Left, 9);
        host.Press(host.Right, Key.N, RawInputModifiers.Control, PhysicalKey.N);
        Click(window.TakeButton);
        Assert.Equal("Took \"One\" from \"machine 1\" in place of the baseline's version.", window.OutcomeText.Text);
        AssertMarks(host, null, OneMarked, "the take");
        string taken = host.View.LeftDocument.Text;

        Click(window.DropButton);
        Assert.Equal(
            "Nothing to drop: \"One\" is marked in the right pane. Put the caret in the left pane, in the section to drop.",
            window.OutcomeText.Text);
        Assert.Equal(taken, host.View.LeftDocument.Text);
        Assert.Equal([DecisionKind.Taken], session.Durable.Decisions.Select(d => d.Kind));
        AssertMarks(host, null, OneMarked, "a drop that did nothing");

        // The caret put where the line says, the same press acts, on the section the window names now.
        ReviewHost.PutCaret(host.Left, 8);
        AssertMarks(host, AtLineSeven, null, "the left's caret moved");
        Click(window.DropButton);
        Assert.Equal("Dropped \"Three\" from the baseline.", window.OutcomeText.Text);
        Assert.Equal("# Rules\n\n## One\n\nAlpha, reworded.\n", host.View.LeftDocument.Text);

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task Take_leave_and_defer_do_nothing_while_the_baselines_section_is_marked_and_say_where_to_put_the_caret()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        ReviewSession session = await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded)));

        // The right's caret is in One, which differs, and the left's moved last, into Three.
        ReviewHost.PutCaret(host.Right, 5);
        ReviewHost.PutCaret(host.Left, 9);

        foreach ((Button button, string act) in new[] { (window.TakeButton, "take"), (window.LeaveButton, "leave"), (window.DeferButton, "defer") })
        {
            Click(button);
            Assert.Equal(
                $"Nothing to {act}: \"Three\" is marked in the left pane. Put the caret in the right pane, in the section to {act}.",
                window.OutcomeText.Text);
            AssertMarks(host, AtLineSeven, null, $"a {act} that did nothing");
        }

        Assert.Equal(Seed, host.View.LeftDocument.Text);
        Assert.Empty(session.Durable.Decisions);
        Assert.Empty(session.Session.Deferred);

        ReviewHost.PutCaret(host.Right, 4);
        Click(window.DeferButton);
        Assert.Equal("Put \"One\" from \"machine 1\" off for this session.", window.OutcomeText.Text);

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task While_no_section_is_marked_no_verb_does_anything_and_each_says_so()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        ReviewSession session = await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded, TwoAdded)));

        // Each caret stands where showing a document put it, in the title, which nobody pointed at.
        AssertNoVerbActs("the review opened");

        // Showing the next candidate puts the right's caret back at its start, and takes the mark that stood with it.
        ReviewHost.PutCaret(host.Right, 5);
        AssertMarks(host, null, OneMarked, "the right's caret went into One");
        await host.AwaitBuildAsync(() => host.Press(host.Right, Key.F8, RawInputModifiers.None, PhysicalKey.F8));
        AssertNoVerbActs("a move to the next candidate");

        TestLogSink.AssertNoWarnings(LogArea.Binding);

        void AssertNoVerbActs(string after)
        {
            AssertMarks(host, null, null, after);
            foreach ((Button button, string act, string pane) in new[]
            {
                (window.TakeButton, "take", "right"),
                (window.LeaveButton, "leave", "right"),
                (window.DeferButton, "defer", "right"),
                (window.DropButton, "drop", "left"),
            })
            {
                Click(button);
                Assert.Equal(
                    $"Nothing to {act}: no section is marked. Put the caret in the {pane} pane, in the section to {act}.",
                    window.OutcomeText.Text);
            }

            Assert.Equal(Seed, host.View.LeftDocument.Text);
            Assert.Empty(session.Durable.Decisions);
            Assert.Empty(session.Session.Deferred);
        }
    }

    [AvaloniaFact]
    public async Task A_candidate_whose_first_line_is_padded_opens_with_nothing_marked_though_its_pane_has_the_keyboard()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        string first = Preamble.Replace("Alpha.", "Alpha, reworded.", StringComparison.Ordinal);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Preamble, first, OneReworded)));
        ReviewHost.PutCaret(host.Right, 7);
        AssertMarks(host, null, new LineRange(4, 3), "the right's caret went into One");

        // The next candidate has no line above its title, so its first line carries the seed's two as padding, which the
        // caret's column has to pass over: the pane settles it once the build lands, and nobody moved it.
        List<TextLocation> places = PlacesOf(host.Right);
        await host.AwaitBuildOverALayoutAsync(() => host.Press(host.Right, Key.F8, RawInputModifiers.None, PhysicalKey.F8));
        Assert.Equal(2, host.View.Document!.Pane(DiffSide.Right).Lines[0].Row);
        AssertSettled(places);
        AssertMarks(host, null, null, "a move to a candidate whose first line is padded");
        Assert.True(string.IsNullOrEmpty(window.OutcomeText.Text), $"Nobody moved a caret, and the line says: {window.OutcomeText.Text}");

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task A_candidate_that_pads_the_line_of_the_baselines_caret_opens_with_nothing_marked_though_its_pane_has_the_keyboard()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded, Preamble, TwoAdded)));

        // The left's caret is where opening the review put it, and nobody has moved it: the next candidate has two lines
        // above its title, which the seed's first line carries as padding.
        await AssertNothingMarkedAfterF8(line: 1, row: 2, "a move to a candidate that pads the seed's first line");

        // And then on Three's heading, at line 7, where the one after has its Two above it.
        ReviewHost.PutCaret(host.Left, 7);
        AssertMarks(host, AtLineSeven, null, "the left's caret went onto Three's heading");
        await AssertNothingMarkedAfterF8(line: 7, row: 10, "a move to a candidate that pads the line the left's caret went to");

        TestLogSink.AssertNoWarnings(LogArea.Binding);

        async Task AssertNothingMarkedAfterF8(int line, int row, string after)
        {
            List<TextLocation> places = PlacesOf(host.Left);
            await host.AwaitBuildOverALayoutAsync(() => host.Press(host.Left, Key.F8, RawInputModifiers.None, PhysicalKey.F8));
            Assert.Equal(line, host.Left.TextArea.Caret.Line);
            Assert.Equal(row, host.View.Document!.Pane(DiffSide.Left).Lines[line - 1].Row);
            AssertSettled(places);
            AssertMarks(host, null, null, after);
            Assert.True(string.IsNullOrEmpty(window.OutcomeText.Text), $"Nobody moved a caret, and the line says: {window.OutcomeText.Text}");
        }
    }

    [AvaloniaFact]
    public async Task A_take_leaves_its_own_section_marked_though_its_edit_moves_the_left_caret()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, TwoAdded)));

        // Two goes in above the left's caret, in Three, and takes it four lines down: a move nobody made.
        ReviewHost.PutCaret(host.Left, 9);
        ReviewHost.PutCaret(host.Right, 9);
        Click(window.TakeButton);
        Assert.Equal("Took \"Two\" from \"machine 1\", new to the baseline.", window.OutcomeText.Text);
        Assert.Equal(13, host.Left.TextArea.Caret.Line);
        AssertMarks(host, null, AtLineSeven, "the take, whose edit moved the left's caret");

        string taken = host.View.LeftDocument.Text;
        Click(window.DropButton);
        Assert.Equal(
            "Nothing to drop: \"Two\" is marked in the right pane. Put the caret in the left pane, in the section to drop.",
            window.OutcomeText.Text);
        Assert.Equal(taken, host.View.LeftDocument.Text);

        // Two is still the one the window names, whatever the line says since: a second take finds it taken.
        Click(window.TakeButton);
        Assert.Equal("Nothing changed: \"Two\" from \"machine 1\" is already the baseline's version.", window.OutcomeText.Text);

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task A_drop_leaves_nothing_marked_so_a_second_press_removes_nothing()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        ReviewSession session = await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded)));

        // Taking One away leaves the caret in a section beside it, which nobody pointed at.
        ReviewHost.PutCaret(host.Left, 5);
        Click(window.DropButton);
        Assert.Equal("Dropped \"One\" from the baseline.", window.OutcomeText.Text);
        AssertMarks(host, null, null, "the drop, whose edit left the caret beside what it removed");
        string dropped = host.View.LeftDocument.Text;
        Assert.Equal("# Rules\n\n## Three\n\nGamma.\n", dropped);

        Click(window.DropButton);
        Assert.Equal(
            "Nothing to drop: no section is marked. Put the caret in the left pane, in the section to drop.",
            window.OutcomeText.Text);
        Assert.Equal(dropped, host.View.LeftDocument.Text);
        Assert.Equal([DecisionKind.Dropped], session.Durable.Decisions.Select(d => d.Kind));

        // The next move of the left's caret names the section it is in.
        ReviewHost.PutCaret(host.Left, 5);
        Assert.Equal("\"Three\" — in the baseline; Drop removes it.", window.OutcomeText.Text);
        AssertMarks(host, OneMarked, null, "the left's caret moved into Three, where One was");

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task A_heading_edited_under_a_caret_that_stays_is_named_as_it_reads_now()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded)));

        // The Delete key takes the character after the caret, which stays: the heading loses its T.
        Caret caret = host.Left.TextArea.Caret;
        TextLocation inTheHeading = new(7, "## ".Length + 1);
        caret.Location = inTheHeading;
        Assert.Equal("\"Three\" — in the baseline; Drop removes it.", window.OutcomeText.Text);
        List<TextLocation> places = PlacesOf(host.Left);
        host.Press(host.Left, Key.Delete, RawInputModifiers.None, PhysicalKey.Delete);
        Assert.Equal("# Rules\n\n## One\n\nAlpha.\n\n## hree\n\nGamma.\n", host.View.LeftDocument.Text);
        Assert.All(places, place => Assert.Equal(inTheHeading, place));
        Assert.Equal("\"hree\" — in the baseline; Drop removes it.", window.OutcomeText.Text);

        // And what is marked is the section as it reads now: the blank line under the heading goes, and the mark with it.
        TextLocation atTheHeadingsEnd = new(7, "## hree".Length + 1);
        caret.Location = atTheHeadingsEnd;
        AssertMarks(host, AtLineSeven, null, "the left's caret went to the end of the heading");
        places.Clear();
        host.Press(host.Left, Key.Delete, RawInputModifiers.None, PhysicalKey.Delete);
        Assert.Equal("# Rules\n\n## One\n\nAlpha.\n\n## hree\nGamma.\n", host.View.LeftDocument.Text);
        Assert.All(places, place => Assert.Equal(atTheHeadingsEnd, place));
        AssertMarks(host, new LineRange(6, 2), null, "the line under the heading went");

        Click(window.DropButton);
        Assert.Equal("Dropped \"hree\" from the baseline.", window.OutcomeText.Text);
        Assert.Equal("# Rules\n\n## One\n\nAlpha.\n", host.View.LeftDocument.Text);

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task An_edit_to_the_baseline_that_moves_no_caret_leaves_the_candidates_section_named()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded)));

        // The view's own copy writes One's rule into the baseline, below the left's caret in the title, which stays.
        ReviewHost.PutCaret(host.Right, 5);
        List<TextLocation> places = PlacesOf(host.Left);
        Assert.True(host.View.CopyBlock(0, DiffSide.Left), "premise: the block was copied into the baseline");
        ReviewHost.Layout();
        Assert.Equal(OneReworded, host.View.LeftDocument.Text);
        Assert.All(places, place => Assert.Equal(new TextLocation(1, 1), place));
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);
        AssertMarks(host, null, OneMarked, "a block was copied into the baseline, whose caret stayed");

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task The_pane_that_takes_the_keyboard_names_the_section_at_its_caret()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded)));
        ReviewHost.PutCaret(host.Left, 9);
        ReviewHost.PutCaret(host.Right, 5);
        AssertMarks(host, null, OneMarked, "the right's caret moved last");

        // F6 moves the keyboard and no caret.
        host.Press(host.Right, Key.F6, RawInputModifiers.None, PhysicalKey.F6);
        Assert.True(host.Left.TextArea.IsFocused, "premise: F6 gave the left pane the keyboard");
        Assert.Equal("\"Three\" — in the baseline; Drop removes it.", window.OutcomeText.Text);
        AssertMarks(host, AtLineSeven, null, "F6 gave the left pane the keyboard");

        host.Press(host.Left, Key.F6, RawInputModifiers.None, PhysicalKey.F6);
        Assert.True(host.Right.TextArea.IsFocused, "premise: F6 gave the right pane the keyboard back");
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);
        AssertMarks(host, null, OneMarked, "F6 gave the right pane the keyboard back");

        host.Press(host.Right, Key.F6, RawInputModifiers.None, PhysicalKey.F6);
        Click(window.DropButton);
        Assert.Equal("Dropped \"Three\" from the baseline.", window.OutcomeText.Text);

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task A_click_where_the_other_panes_caret_already_is_names_the_section_there()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded)));
        host.ClickText(host.Right, 5);
        AssertMarks(host, null, OneMarked, "a click in the right's One");
        host.ClickText(host.Left, 9);
        AssertMarks(host, AtLineSeven, null, "a click in the left's Three");

        // The same click in One again: the right takes the keyboard back, and its caret is there already.
        int moves = 0;
        host.Right.TextArea.Caret.PositionChanged += (_, _) => moves++;
        host.ClickText(host.Right, 5);
        Assert.Equal(0, moves);
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);
        AssertMarks(host, null, OneMarked, "the same click in the right's One again");

        Click(window.TakeButton);
        Assert.Equal("Took \"One\" from \"machine 1\" in place of the baseline's version.", window.OutcomeText.Text);

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task A_caret_that_leaves_every_section_takes_with_it_the_line_that_named_one()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Preamble, Preamble.Replace("Alpha.", "Alpha, reworded.", StringComparison.Ordinal))));

        // In the pane the line named a section of.
        ReviewHost.PutCaret(host.Right, 7);
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);
        ReviewHost.PutCaret(host.Right, 1);
        AssertMarks(host, null, null, "the right's caret went above the first heading");
        Assert.True(string.IsNullOrEmpty(window.OutcomeText.Text), $"Nothing is marked, and the line still says: {window.OutcomeText.Text}");

        // And in the other.
        ReviewHost.PutCaret(host.Right, 7);
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);
        ReviewHost.PutCaret(host.Left, 2);
        AssertMarks(host, null, null, "the left's caret moved, above the first heading");
        Assert.True(string.IsNullOrEmpty(window.OutcomeText.Text), $"Nothing is marked, and the line still says: {window.OutcomeText.Text}");

        // So does a line that says the walk came round, which names its section too.
        host.Press(host.Right, Key.N, RawInputModifiers.Control, PhysicalKey.N);
        Assert.Equal("\"One\" — not decided yet. Came round to the first section that differs.", window.OutcomeText.Text);
        ReviewHost.PutCaret(host.Right, 1);
        AssertMarks(host, null, null, "the right's caret left the section the walk came round to");
        Assert.True(string.IsNullOrEmpty(window.OutcomeText.Text), $"Nothing is marked, and the line still says: {window.OutcomeText.Text}");

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task A_verb_says_what_is_marked_in_the_other_pane_though_its_own_caret_is_in_no_section()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Preamble, Preamble.Replace("Alpha.", "Alpha, reworded.", StringComparison.Ordinal))));

        // The left's caret is above its first heading, where opening the review put it, and the right's goes into One: what
        // is on screen is One's mark, so that is what a drop speaks of.
        ReviewHost.PutCaret(host.Right, 7);
        Click(window.DropButton);
        Assert.Equal(
            "Nothing to drop: \"One\" is marked in the right pane. Put the caret in the left pane, in the section to drop.",
            window.OutcomeText.Text);

        // And the other way round.
        ReviewHost.PutCaret(host.Right, 1);
        ReviewHost.PutCaret(host.Left, 11);
        Click(window.TakeButton);
        Assert.Equal(
            "Nothing to take: \"Three\" is marked in the left pane. Put the caret in the right pane, in the section to take.",
            window.OutcomeText.Text);

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task One_heading_on_one_line_of_both_panes_is_named_for_the_pane_whose_caret_moved()
    {
        TestLogSink.Instance.Clear();
        using FixtureTree tree = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(QueueOf(tree, Seed, OneReworded)));

        // One is at line 3 on either side, so nothing but the pane tells the two apart.
        ReviewHost.PutCaret(host.Right, 5);
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);

        ReviewHost.PutCaret(host.Left, 5);
        Assert.Equal("\"One\" — in the baseline; Drop removes it.", window.OutcomeText.Text);
        AssertMarks(host, OneMarked, null, "the left's caret went into its One");

        ReviewHost.PutCaret(host.Right, 4);
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);
        AssertMarks(host, null, OneMarked, "the right's caret moved within its One");

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    /// <summary>Where <paramref name="pane"/>'s caret is now, and then where it was at each move it raises.</summary>
    private static List<TextLocation> PlacesOf(DiffPanePresenter pane)
    {
        Caret caret = pane.TextArea.Caret;
        List<TextLocation> places = [caret.Location];
        caret.PositionChanged += (_, _) => places.Add(caret.Location);
        return places;
    }

    /// <summary>
    /// The premise of a test about a caret that stayed: the last move its pane raised left it where it was, which is the
    /// pane settling its column over padding. Without one there is nothing here for the window to have ignored.
    /// </summary>
    private static void AssertSettled(List<TextLocation> places) =>
        Assert.True(places.Count > 1 && places[^1] == places[^2], $"premise: the pane raised a move for a caret that stayed, and it raised {string.Join(", ", places)}");

    /// <summary>The two panes' marks are exactly <paramref name="left"/> and <paramref name="right"/>.</summary>
    private static void AssertMarks(ReviewHost host, LineRange? left, LineRange? right, string after)
    {
        Assert.True(
            host.View.LeftEmphasis == left && host.View.RightEmphasis == right,
            $"after {after}, the left is marked {Describe(host.View.LeftEmphasis)} and the right {Describe(host.View.RightEmphasis)}, "
                + $"where they should be {Describe(left)} and {Describe(right)}");
    }

    private static string Describe(LineRange? range) => range is { } r ? $"lines {r.Start + 1} to {r.End}" : "nothing";
}
