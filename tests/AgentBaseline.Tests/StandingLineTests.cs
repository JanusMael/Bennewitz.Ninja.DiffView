using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Bennewitz.Ninja.DiffView.Core;

namespace Bennewitz.Ninja.AgentBaseline.Tests;

/// <summary>
/// The line under the panes says what the durable store knows about the section at the right pane's caret
/// — Brian's choice of 2026-10-29, beside the start-up that brings a decision file to the window — and, since
/// his of 2026-11-10, names the baseline's section at the left pane's caret, the one Drop acts on: whichever
/// caret moved last, in a band of its own.
/// </summary>
/// <remarks>
/// Every caret is put where a click in the text would put it and every verb is clicked through its peer,
/// as <c>ReviewWindowTests</c> drives the window: the line is the window's, so the window is what is driven.
/// </remarks>
public sealed class StandingLineTests
{
    /// <summary>The seed: the title at line 1, One at 3 with its body at 5, Three at 7 with its body at 9.</summary>
    private const string Seed = "# Rules\n\n## One\n\nAlpha.\n\n## Three\n\nGamma.\n";

    /// <summary>One reworded.</summary>
    private const string OneReworded = "# Rules\n\n## One\n\nAlpha, reworded.\n\n## Three\n\nGamma.\n";

    /// <summary>Three reworded.</summary>
    private const string ThreeReworded = "# Rules\n\n## One\n\nAlpha.\n\n## Three\n\nGamma, reworded.\n";

    /// <summary>The seed under a line that is in no section: One's body is at line 7, Three's at 11.</summary>
    private const string Preamble = "Read this first.\n\n# Rules\n\n## One\n\nAlpha.\n\n## Three\n\nGamma.\n";

    /// <summary>One's mark in the seed and in <see cref="OneReworded"/>: its heading at line 3 to its rule at 5.</summary>
    private static readonly LineRange OneMarked = new(2, 3);

    /// <summary>Three's mark in the seed: its heading at line 7 to its rule at 9.</summary>
    private static readonly LineRange ThreeMarked = new(6, 3);

    /// <summary>The seed and <paramref name="candidates"/>, reviewed in the order given.</summary>
    private static ReviewQueue QueueOf(FixtureTree tree, params string[] candidates)
    {
        List<CorpusEntry> entries = [Entry(tree.Write("Seed/AGENTS.md", Seed), "seed")];
        for (int i = 0; i < candidates.Length; i++)
        {
            entries.Add(Entry(tree.Write($"Machine{i + 1}/AGENTS.md", candidates[i]), $"machine {i + 1}"));
        }

        Corpus corpus = Corpus.Gather(CorpusRequest.Create(entries, seed: "seed", order: CorpusOrder.Listed));
        return corpus.Queue(cancellationToken: TestContext.Current.CancellationToken);
    }

    private static CorpusEntry Entry(string path, string label) =>
        new(path, label, new CandidateTarget(Path.GetFileName(path), null));

    private static void Click(Button button)
    {
        ((IInvokeProvider)ControlAutomationPeer.CreatePeerForElement(button)).Invoke();
        ReviewHost.Layout();
    }

    [AvaloniaFact]
    public async Task The_line_says_what_the_store_knows_of_the_section_the_right_pane_caret_enters()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded);
        MarkdownSection one = queue.Items[0].Candidate.Document.Outline.Sections.Single(s => s.HeadingPath == "One");
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue, [new SectionDecision(DecisionKind.Rejected, SectionIdentity.Of(one), "machine 1", null)]));

        // An earlier run left this very version out: the store says so as the caret enters it.
        ReviewHost.PutCaret(host.Right, 5);
        Assert.Equal("\"One\" — already left, from \"machine 1\".", window.OutcomeText.Text);

        ReviewHost.PutCaret(host.Right, 9);
        Assert.Equal("\"Three\" — not decided yet.", window.OutcomeText.Text);

        // ⭐ The left pane's caret names the baseline's own section, the one Drop acts on — Brian, 2026-11-10.
        ReviewHost.PutCaret(host.Left, 5);
        Assert.Equal("\"One\" — in the baseline; Drop removes it.", window.OutcomeText.Text);
    }

    [AvaloniaFact]
    public async Task A_verbs_outcome_stays_while_the_caret_moves_within_its_section_and_goes_when_it_leaves()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Right, 5);
        Click(window.TakeButton);
        ReviewHost.PutCaret(host.Right, 4);
        Assert.Equal("Took \"One\" from \"machine 1\" in place of the baseline's version.", window.OutcomeText.Text);

        ReviewHost.PutCaret(host.Right, 9);
        Assert.Equal("\"Three\" — not decided yet.", window.OutcomeText.Text);

        // Back in One, the store knows what this run did with it.
        ReviewHost.PutCaret(host.Right, 5);
        Assert.Equal("\"One\" — already taken, from \"machine 1\".", window.OutcomeText.Text);
    }

    [AvaloniaFact]
    public async Task A_caret_in_no_section_says_nothing_and_the_section_it_returns_to_is_said_again()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, Preamble);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Right, 7);
        Click(window.DeferButton);
        Assert.Equal("Put \"One\" from \"machine 1\" off for this session.", window.OutcomeText.Text);

        // Above the first heading the caret is in no section: nothing to say, so the outcome stays.
        ReviewHost.PutCaret(host.Right, 1);
        Assert.Equal("Put \"One\" from \"machine 1\" off for this session.", window.OutcomeText.Text);

        // Put off is the session's, never the store's: One is still not decided.
        ReviewHost.PutCaret(host.Right, 7);
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);
    }

    [AvaloniaFact]
    public async Task Coming_back_to_a_candidate_says_the_section_the_caret_enters_there_again()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded, ThreeReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Right, 5);
        ReviewHost.PutCaret(host.Right, 1);
        Assert.Equal("the title — not decided yet.", window.OutcomeText.Text);

        // Each move clears the line, the next candidate and the way back alike.
        await host.AwaitBuildAsync(() => host.Press(host.Right, Key.F8, RawInputModifiers.None, PhysicalKey.F8));
        Assert.Equal(string.Empty, window.OutcomeText.Text);
        await host.AwaitBuildAsync(() => host.Press(host.Right, Key.F8, RawInputModifiers.Shift, PhysicalKey.F8));
        Assert.Equal(string.Empty, window.OutcomeText.Text);

        // ⭐ The title is the section the line last said before the moves, and it is said again.
        ReviewHost.PutCaret(host.Right, 2);
        Assert.Equal("the title — not decided yet.", window.OutcomeText.Text);
    }

    [AvaloniaFact]
    public async Task Whichever_pane_s_caret_moved_last_is_the_one_the_line_names()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Right, 5);
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);

        ReviewHost.PutCaret(host.Left, 9);
        Assert.Equal("\"Three\" — in the baseline; Drop removes it.", window.OutcomeText.Text);

        // Still in One, but the left spoke last, so the right's move speaks again.
        ReviewHost.PutCaret(host.Right, 4);
        Assert.Equal("\"One\" — not decided yet.", window.OutcomeText.Text);

        // And the other way round: still in Three, the left speaks again.
        ReviewHost.PutCaret(host.Left, 8);
        Assert.Equal("\"Three\" — in the baseline; Drop removes it.", window.OutcomeText.Text);
    }

    [AvaloniaFact]
    public async Task A_refused_drops_outcome_stands_while_the_left_caret_moves_within_its_section_and_goes_as_it_enters_another()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        // A second One typed under the seed's last section, its heading at line 11 and its body at 13: a drop cannot
        // tell which of the two to remove, and is refused.
        host.Type(host.Left, host.Left.Document.TextLength, "\n## One\n\nAgain.\n");
        ReviewHost.PutCaret(host.Left, 5);
        Click(window.DropButton);
        const string refused = "Not done: the accumulator holds 2 sections at \"One\", so a drop cannot tell which of them to remove — make their headings differ by hand first";
        Assert.Equal(refused, window.OutcomeText.Text);

        // Within the section the outcome stands, as a verb's does on the right, and it goes when the caret leaves: for
        // the other One too, which shares this one's heading path and is another section.
        ReviewHost.PutCaret(host.Left, 4);
        Assert.Equal(refused, window.OutcomeText.Text);
        ReviewHost.PutCaret(host.Left, 13);
        Assert.Equal("\"One\" — in the baseline; Drop removes it.", window.OutcomeText.Text);
    }

    [AvaloniaFact]
    public async Task After_a_move_the_left_caret_names_its_section_again()
    {
        using FixtureTree tree = new();

        // The second candidate opens on a line in no section, so the right caret says nothing as it arrives, and
        // only the move itself can forget the section the left last said. F8 is pressed in the left, because the
        // right would name its own section as it took the keyboard.
        ReviewQueue queue = QueueOf(tree, OneReworded, Preamble);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Left, 9);
        Assert.Equal("\"Three\" — in the baseline; Drop removes it.", window.OutcomeText.Text);

        await host.AwaitBuildAsync(() => host.Press(host.Left, Key.F8, RawInputModifiers.None, PhysicalKey.F8));
        Assert.Equal(string.Empty, window.OutcomeText.Text);

        // Still in Three, but the move cleared the line: the left's next move says it again.
        ReviewHost.PutCaret(host.Left, 8);
        Assert.Equal("\"Three\" — in the baseline; Drop removes it.", window.OutcomeText.Text);
    }

    [AvaloniaFact]
    public async Task The_line_stands_in_a_band_shown_only_while_it_has_something_to_say()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded, ThreeReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        Assert.False(window.OutcomeBand.IsVisible, "An empty band was shown before anything was said.");

        ReviewHost.PutCaret(host.Right, 5);
        Assert.True(window.OutcomeBand.IsVisible, "The band stayed hidden while the line said something.");

        // The status strip's active pair, whose contrast DiffView's tokens already hold.
        Assert.Same(window.FindResource("DiffView.StatusActiveBackgroundBrush"), window.OutcomeBand.Background);
        Assert.Same(window.FindResource("DiffView.StatusActiveForegroundBrush"), window.OutcomeText.Foreground);

        await host.AwaitBuildAsync(() => host.Press(host.Right, Key.F8, RawInputModifiers.None, PhysicalKey.F8));
        Assert.False(window.OutcomeBand.IsVisible, "The band stayed on screen after a move cleared the line.");
    }

    [AvaloniaFact]
    public async Task The_mark_follows_the_caret_that_moved_last_and_leaves_the_other_pane_unmarked()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Right, 5);
        AssertMarks(host, null, OneMarked, "the right caret went into One");

        ReviewHost.PutCaret(host.Left, 9);
        AssertMarks(host, ThreeMarked, null, "the left caret went into Three");

        // Still in One on the right, which the line says again, and the mark goes back with it.
        ReviewHost.PutCaret(host.Right, 4);
        AssertMarks(host, null, OneMarked, "the right caret moved within One");
    }

    [AvaloniaFact]
    public async Task A_mark_runs_from_its_sections_heading_to_its_last_line_of_text()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        // One governs lines 3 to 6: its heading, a blank line, its rule, and the blank line before Three, which
        // carries no rule. The mark is the heading to the rule, from wherever in the section the caret is.
        ReviewHost.PutCaret(host.Right, 6);
        AssertMarks(host, null, OneMarked, "the right caret went to One's last line, a blank one");
    }

    [AvaloniaFact]
    public async Task A_caret_in_no_section_marks_nothing_in_either_pane()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, Preamble);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        // One is lines 5 to 7 under the preamble.
        ReviewHost.PutCaret(host.Right, 7);
        AssertMarks(host, null, new LineRange(4, 3), "the right caret went into One");

        ReviewHost.PutCaret(host.Right, 1);
        AssertMarks(host, null, null, "the right caret went above the first heading");
    }

    [AvaloniaFact]
    public async Task A_move_to_another_candidate_clears_the_mark_on_either_side()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded, ThreeReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Right, 5);
        AssertMarks(host, null, OneMarked, "the right caret went into One");
        await host.AwaitBuildAsync(() => host.Press(host.Right, Key.F8, RawInputModifiers.None, PhysicalKey.F8));
        AssertMarks(host, null, null, "a move to the next candidate");

        ReviewHost.PutCaret(host.Left, 9);
        AssertMarks(host, ThreeMarked, null, "the left caret went into Three");
        await host.AwaitBuildAsync(() => host.Press(host.Right, Key.F8, RawInputModifiers.Shift, PhysicalKey.F8));
        AssertMarks(host, null, null, "a move back to the first candidate");
    }

    [AvaloniaFact]
    public async Task Typing_that_moves_a_sections_end_under_its_heading_moves_the_mark_with_it()
    {
        using FixtureTree tree = new();
        ReviewQueue queue = QueueOf(tree, OneReworded);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Left, 5);
        AssertMarks(host, OneMarked, null, "the left caret went into One");

        // A rule typed under One's own: the heading is One's still, which the line does not say again, and the mark
        // reaches the new rule.
        host.Type(host.Left, host.Left.Document.GetLineByNumber(5).EndOffset, "\nBeta.");
        AssertMarks(host, new LineRange(2, 4), null, "a rule was typed under One's");
    }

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
