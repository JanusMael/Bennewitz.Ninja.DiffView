using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media.Imaging;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;
using Bennewitz.Ninja.DiffView.Core;
using Bennewitz.Ninja.DiffView.Tests.Composite;

namespace Bennewitz.Ninja.DiffView.Tests.Presenter;

/// <summary>
/// The caret's visual column as it lands on a line the model pads, the first column of the text as that line was
/// built, 1 behind the padding element and 0 where there is none; and as it is drawn, which must not read it.
/// </summary>
/// <remarks>
/// <para>
/// The model and the line on screen disagree between an edit and its re-diff, the lines an edit moved keeping what
/// they were built with, and for good once the padding generator has faulted. The pane once set column 1 on any line
/// the model pads; on one built without padding AvaloniaEdit put it back to 0 at the next read, and the pane set it
/// again, until the stack overflowed. One take in AgentBaseline's review window, or one copy, could do it: an edit
/// above the caret is enough.
/// </para>
/// <para>
/// Drawing the caret was once such a read. Over a line the re-diff had just padded it moved the caret from 0 to 1 while
/// the frame was drawn, which Avalonia refuses, and the caret went dark. A frame works the column out instead, from
/// the caret's location and, in a box selection, which can take it past the end of its line, from its last move.
/// </para>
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

    [AvaloniaFact]
    public void A_model_that_pads_the_carets_line_in_the_frame_its_blink_falls_in_leaves_the_caret_drawn()
    {
        // The right side against itself pads nothing; against the left, it pads the line the caret is on.
        using PresenterHost host = new(RightText, RightText);
        host.Show();
        DiffPanePresenter pane = host.Right;
        Caret caret = pane.TextArea.Caret;
        pane.TextArea.Focus();
        caret.Location = new TextLocation(PaddedLine, 1);
        host.Capture().Dispose();
        Assert.Equal(0, caret.VisualColumn);

        pane.DiffDocument = DiffDocumentBuilder.Build(LeftText, RightText, CancellationToken.None).Document;
        DrawTheCaretInTheNextFrame(pane);
        using WriteableBitmap frame = host.Capture();

        Assert.True(
            pane.Faults.Count == 0,
            $"Drawing the caret over a line just padded was a fault: {string.Join("; ", pane.Faults.Select(f => $"{f.Source}: {f.Exception.Message}"))}");
        Assert.Equal(2, DiffLineBackgroundRenderer.PaddingOf(BuiltLine(pane)).Above);
        Assert.Equal(new TextLocation(PaddedLine, 1), caret.Location);
        Assert.Equal(1, caret.VisualColumn);
        AssertCaretIsDrawnAtItsColumn(host, pane, frame);
    }

    [AvaloniaFact]
    public void A_caret_a_box_selection_takes_past_the_end_of_its_line_is_drawn_at_the_selections_corner()
    {
        using PresenterHost host = new(LeftText, RightText);
        host.Show();
        DiffPanePresenter pane = host.Right;
        Caret caret = pane.TextArea.Caret;
        pane.TextArea.Focus();
        caret.Location = new TextLocation(1, "one".Length + 1);

        for (int i = 0; i < 4; i++)
        {
            RectangleSelection.BoxSelectRightByCharacter.Execute(null, pane.TextArea);
        }

        // Its location is still the end of the line: only the visual column says it is four characters further on.
        Assert.Equal(new TextLocation(1, "one".Length + 1), caret.Location);
        Assert.Equal("one".Length + 4, caret.VisualColumn);
        using WriteableBitmap frame = host.Capture();
        AssertCaretIsDrawnAtItsColumn(host, pane, frame);
    }

    [AvaloniaFact]
    public void A_box_selection_begun_where_an_earlier_one_was_cleared_draws_the_caret_where_it_is_now()
    {
        using PresenterHost host = new(LeftText, RightText);
        host.Show();
        DiffPanePresenter pane = host.Right;
        Caret caret = pane.TextArea.Caret;
        pane.TextArea.Focus();
        caret.Location = new TextLocation(1, "one".Length + 1);
        for (int i = 0; i < 4; i++)
        {
            RectangleSelection.BoxSelectRightByCharacter.Execute(null, pane.TextArea);
        }

        // Out of the box selection the caret is at the end of its line. Neither the clearing moves it, nor going up from
        // the first line, which begins another.
        pane.TextArea.ClearSelection();
        host.Capture().Dispose();
        Assert.Equal("one".Length, caret.VisualColumn);
        RectangleSelection.BoxSelectUpByLine.Execute(null, pane.TextArea);
        using WriteableBitmap frame = host.Capture();

        Assert.IsType<RectangleSelection>(pane.TextArea.Selection);
        Assert.Equal("one".Length, caret.VisualColumn);
        AssertCaretIsDrawnAtItsColumn(host, pane, frame);
    }

    /// <summary>
    /// Has the caret drawn in the same frame as the next layout, as its blink does when it comes due just then. The caret
    /// is on a layer of its own, which a landing model does not ask to be drawn again.
    /// </summary>
    private static void DrawTheCaretInTheNextFrame(DiffPanePresenter pane)
    {
        // Avalonia holds a frame back while the one before it is still on its way to the screen, and a headless one is
        // on its way until the render timer's next tick.
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        foreach (Control layer in pane.TextArea.TextView.Layers)
        {
            layer.InvalidateVisual();
        }
    }

    /// <summary>
    /// The caret is drawn at its visual column, over its line's text band and not the line's padding. It is read as
    /// coverage over a band a pixel wider than the caret, which holds all of it wherever its edge falls. ⛔ <b>One dark
    /// pixel there says nothing</b>: the caret stands against its line's next letter, whose own ink reaches the band, and
    /// only the caret inks all of its rows.
    /// </summary>
    private static void AssertCaretIsDrawnAtItsColumn(PresenterHost host, DiffPanePresenter pane, WriteableBitmap frame)
    {
        Caret caret = pane.TextArea.Caret;
        VisualLine line = pane.TextArea.TextView.GetVisualLine(caret.Line)
                          ?? throw new InvalidOperationException($"The caret's line, {caret.Line}, is not built.");
        double left = line.GetTextLineVisualXPosition(line.TextLines[0], caret.VisualColumn);
        double top = line.GetTextLineVisualYPosition(line.TextLines[0], VisualYPosition.TextTop);
        double bottom = line.GetTextLineVisualYPosition(line.TextLines[0], VisualYPosition.TextBottom);
        Point origin = host.ToWindow(pane, new Point(left, top));
        PixelRect band = new((int)origin.X, (int)Math.Ceiling(origin.Y) + 1, (int)DiffCaretRenderer.Width + 1, (int)(bottom - top) - 2);
        double ink = PixelProbe.Coverage(
            frame, band, PresenterHost.Token("DiffView.PaneBackgroundBrush"), PresenterHost.Token("DiffView.CaretBrush")).Mass;
        double whole = DiffCaretRenderer.Width * band.Height;
        Assert.True(
            ink > 0.75 * whole,
            FormattableString.Invariant(
                $"No caret is drawn at visual column {caret.VisualColumn} of line {caret.Line}, where the caret is: {ink:0.0} px of ink there, where a caret is {whole:0}."));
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
