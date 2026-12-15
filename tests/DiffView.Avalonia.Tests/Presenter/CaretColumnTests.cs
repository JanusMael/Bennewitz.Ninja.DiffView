using Avalonia.Headless.XUnit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;
using Bennewitz.Ninja.DiffView.Core;
using Bennewitz.Ninja.DiffView.Tests.Composite;

namespace Bennewitz.Ninja.DiffView.Tests.Presenter;

/// <summary>
/// The caret's visual column as it lands on a line the model pads: the first column of the text as that line was
/// built, 1 behind the padding element and 0 where there is none.
/// </summary>
/// <remarks>
/// The model and the line on screen disagree between an edit and its re-diff, the lines an edit moved keeping what
/// they were built with, and for good once the padding generator has faulted. The pane once set column 1 on any line
/// the model pads; on one built without padding AvaloniaEdit put it back to 0 at the next read, and the pane set it
/// again, until the stack overflowed. One take in AgentBaseline's review window, or one copy, could do it: an edit
/// above the caret is enough.
/// </remarks>
public sealed class CaretColumnTests
{
    /// <summary>The right side's line that carries two rows of padding, for the two lines only the left has.</summary>
    private const int PaddedLine = 3;

    private const string LeftText = "one\ntwo\ngone 1\ngone 2\nthree\nfour\nfive\nsix\n";

    private const string RightText = "one\ntwo\nthree\nfour\nfive\nsix\n";

    [AvaloniaFact]
    public void An_edit_above_the_caret_that_moves_its_line_to_a_number_the_model_pads_leaves_the_column_alone()
    {
        using PresenterHost host = new(LeftText, RightText);
        host.Show();
        DiffPanePresenter pane = host.Right;
        Caret caret = pane.TextArea.Caret;
        caret.Location = new TextLocation(PaddedLine + 1, 1);
        PresenterHost.Layout();
        using CaretTripwire tripwire = new(pane);

        RemoveLine(pane, 1);

        Assert.Empty(pane.Faults);
        Assert.Equal(new TextLocation(PaddedLine, 1), caret.Location);
        AssertBuiltWithoutThePaddingTheModelGivesIt(pane);
        Assert.Equal(0, caret.VisualColumn);
    }

    [AvaloniaFact]
    public async Task A_block_copied_above_the_caret_leaves_it_at_the_first_column_of_the_line_it_was_on()
    {
        using CompositeHost host = new();
        host.Show();
        await host.LoadAsync("one\ngone 1\ngone 2\ntwo\nthree\nfour\n", "extra\none\ntwo\nthree\nfour\n");
        host.View.RightReadOnly = false;
        DiffPanePresenter pane = host.Right;
        Caret caret = pane.TextArea.Caret;
        caret.Location = new TextLocation(PaddedLine + 1, 1);
        CompositeHost.Layout();
        using CaretTripwire tripwire = new(pane);

        // The line only the right has goes, as the left has nothing there, and every line below it moves up by one.
        Assert.True(host.View.CopyBlock(0, DiffSide.Right));

        Assert.Empty(pane.Faults);
        Assert.Equal("one\ntwo\nthree\nfour\n", pane.Document.Text);
        Assert.Equal(new TextLocation(PaddedLine, 1), caret.Location);
        AssertBuiltWithoutThePaddingTheModelGivesIt(pane);
        Assert.Equal(0, caret.VisualColumn);
    }

    [AvaloniaFact]
    public void A_caret_put_on_a_line_an_edit_moved_to_a_number_the_model_pads_stays_at_its_first_column()
    {
        using PresenterHost host = new(LeftText, RightText);
        host.Show();
        DiffPanePresenter pane = host.Right;
        Caret caret = pane.TextArea.Caret;
        RemoveLine(pane, 1);
        PresenterHost.Layout();
        using CaretTripwire tripwire = new(pane);

        caret.Location = new TextLocation(PaddedLine, 1);

        Assert.Empty(pane.Faults);
        Assert.Equal(new TextLocation(PaddedLine, 1), caret.Location);
        AssertBuiltWithoutThePaddingTheModelGivesIt(pane);
        Assert.Equal(0, caret.VisualColumn);
    }

    [AvaloniaFact]
    public void A_caret_put_on_a_line_the_model_pads_stays_at_its_first_column_once_the_padding_generator_has_faulted()
    {
        using PresenterHost host = new(LeftText, RightText);
        host.Show();
        DiffPanePresenter pane = host.Right;
        Caret caret = pane.TextArea.Caret;

        // The generator's fault is its own: it is asked first and disabled, and the pane is answered after that.
        bool faulted = false;
        pane.PaddingSourceForTesting = line =>
        {
            if (!faulted)
            {
                faulted = true;
                throw new InvalidOperationException("deliberate padding fault");
            }

            return pane.Metadata.PaddingFor(line, pane.Document.LineCount);
        };
        pane.TextArea.TextView.Redraw();
        PresenterHost.Layout();
        Assert.True(pane.PaddingGenerator.IsDisabled);
        using CaretTripwire tripwire = new(pane);

        caret.Location = new TextLocation(PaddedLine, 1);

        Assert.Equal(nameof(PaddingElementGenerator), Assert.Single(pane.Faults).Source);
        Assert.Equal(new TextLocation(PaddedLine, 1), caret.Location);
        AssertBuiltWithoutThePaddingTheModelGivesIt(pane);
        Assert.Equal(0, caret.VisualColumn);
    }

    [AvaloniaFact]
    public void A_caret_an_edit_leaves_on_a_padded_line_is_at_the_first_column_of_its_text_before_the_edit_returns()
    {
        using PresenterHost host = new(LeftText, RightText);
        host.Show();
        DiffPanePresenter pane = host.Right;
        Caret caret = pane.TextArea.Caret;
        pane.TextArea.Focus();
        caret.Location = new TextLocation(PaddedLine + 1, 1);
        PresenterHost.Layout();
        Assert.Equal(0, caret.VisualColumn);
        int moves = 0;
        caret.PositionChanged += (_, _) => moves++;

        // The padded line goes, so the caret's line takes its number and is built again, with the padding this time.
        RemoveLine(pane, PaddedLine);
        int before = moves;
        PresenterHost.Layout();

        Assert.Equal(new TextLocation(PaddedLine, 1), caret.Location);
        Assert.Equal(2, DiffLineBackgroundRenderer.PaddingOf(BuiltLine(pane)).Above);
        Assert.Equal(1, caret.VisualColumn);
        Assert.True(
            moves == before,
            $"The caret moved {moves - before} more time(s) once the edit was over, where a host that follows the caret takes it for a move of its own.");
        Assert.Empty(pane.Faults);
    }

    private static void RemoveLine(DiffPanePresenter pane, int lineNumber)
    {
        DocumentLine line = pane.Document.GetLineByNumber(lineNumber);
        pane.Document.Remove(line.Offset, line.TotalLength);
    }

    private static VisualLine BuiltLine(DiffPanePresenter pane) =>
        pane.TextArea.TextView.GetVisualLine(PaddedLine)
        ?? throw new InvalidOperationException($"Line {PaddedLine} is not built.");

    private static void AssertBuiltWithoutThePaddingTheModelGivesIt(DiffPanePresenter pane)
    {
        Assert.Equal(2, pane.Metadata.PaddingFor(PaddedLine, pane.Document.LineCount).Above);
        Assert.True(DiffLineBackgroundRenderer.PaddingOf(BuiltLine(pane)).IsEmpty);
    }
}
