using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;

namespace Bennewitz.Ninja.DiffView;

/// <summary>
/// Draws the caret one text line tall over its line's text band, on
/// <see cref="KnownLayer.Caret"/>, while the text area has keyboard focus; blinks at
/// AvaloniaEdit's cadence unless the presenter turns blinking off. The presenter makes
/// AvaloniaEdit's own <c>CaretBrush</c> transparent, so the caret is never padded-line tall.
/// </summary>
/// <remarks>
/// ⛔ <b>Drawing never reads the caret's visual column.</b> AvaloniaEdit works it out when it is read, against the line
/// as it is built now, and moves a caret that line has no stop for: one at the start of a line a landing model has
/// just padded goes from column 0 to 1, and the caret's event is raised. Raised while a frame is drawn, it has its
/// listeners ask for repaints, which Avalonia refuses during a render pass, and that refusal was this renderer's fault
/// to report: the caret went dark and the view was degraded until the next model. So a frame works the column out from
/// the caret's location, and AvaloniaEdit moves its caret in a job of its own.
/// </remarks>
internal sealed class DiffCaretRenderer : GuardedBackgroundRenderer
{
    /// <summary>Caret width in pixels.</summary>
    public const double Width = 2;

    /// <summary>The blink interval AvaloniaEdit's own caret layer uses.</summary>
    public static readonly TimeSpan BlinkInterval = TimeSpan.FromMilliseconds(500);

    private readonly DispatcherTimer _timer;
    private bool _phaseVisible = true;

    /// <summary>
    /// The caret's visual column at its last move, where it may be past the end of its line, and -1 where its location
    /// says it all. A box selection takes a caret there whatever the options say of virtual space.
    /// </summary>
    private int _virtualColumn = -1;

    public DiffCaretRenderer(DiffPanePresenter owner)
        : base(owner, KnownLayer.Caret, nameof(DiffCaretRenderer))
    {
        _timer = new DispatcherTimer { Interval = BlinkInterval };

        // BNCQ3001 is suppressed here, and only here: OnTick flips a flag and invalidates the text view's
        // measure, on the dispatcher's own thread, and neither throws on any input. DECISIONS.md, *CodeQuality
        // joins the analyzers*.
#pragma warning disable BNCQ3001
        _timer.Tick += OnTick;
#pragma warning restore BNCQ3001
    }

    /// <summary>Whether the caret is drawn right now: focused, and in the visible phase of the blink.</summary>
    public bool IsCaretShown => Owner.TextArea.IsFocused && (_phaseVisible || !Owner.IsCaretBlinkEnabled);

    /// <summary>Focus arrived or left, or blinking was toggled: restart or stop the blink.</summary>
    public void OnFocusChanged()
    {
        _phaseVisible = true;
        if (Owner.TextArea.IsFocused && Owner.IsCaretBlinkEnabled)
        {
            _timer.Stop();
            _timer.Start();
        }
        else
        {
            _timer.Stop();
        }

        Invalidate();
    }

    /// <summary>The caret moved: show it and restart the blink, as editors do.</summary>
    public void OnCaretMoved()
    {
        TextArea area = Owner.TextArea;
        _virtualColumn = area.Selection.EnableVirtualSpace ? area.Caret.VisualColumn : -1;
        _phaseVisible = true;
        if (_timer.IsEnabled)
        {
            _timer.Stop();
            _timer.Start();
        }

        Invalidate();
    }

    /// <summary>
    /// The selection changed. Out of a box selection the caret is back at the end of its line, which no move of it
    /// says, so the column that selection took it to goes with it: the next one begins where the caret is.
    /// </summary>
    public void OnSelectionChanged()
    {
        if (!Owner.TextArea.Selection.EnableVirtualSpace)
        {
            _virtualColumn = -1;
        }
    }

    /// <summary>Stops the blink timer; the presenter left the tree.</summary>
    public void Stop()
    {
        _timer.Stop();
    }

    protected override void DrawCore(TextView textView, DrawingContext drawingContext)
    {
        if (!IsCaretShown)
        {
            return;
        }

        TextArea area = Owner.TextArea;
        TextViewPosition position = new(area.Caret.Location, _virtualColumn);
        if (TextBands.ForCaret(textView, position, area.Selection.EnableVirtualSpace, Width) is { } rect)
        {
            drawingContext.FillRectangle(Owner.Palette[DiffBrush.Caret], rect);
        }
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _phaseVisible = !_phaseVisible;
        Invalidate();
    }

    private void Invalidate()
    {
        Owner.TextArea.TextView.InvalidateLayer(KnownLayer.Caret);
    }
}
