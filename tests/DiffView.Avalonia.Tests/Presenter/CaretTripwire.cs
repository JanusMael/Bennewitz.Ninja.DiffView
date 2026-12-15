using Avalonia.Controls;
using Avalonia.Interactivity;
using AvaloniaEdit.Editing;

namespace Bennewitz.Ninja.DiffView.Tests.Presenter;

/// <summary>
/// Stops a pane's caret that is moved again and again inside one move, so that a regression fails its test
/// instead of overflowing the stack and taking the test host down with every test after it.
/// </summary>
/// <remarks>
/// ⛔ <b>It counts what the text area asks to be brought into view, and that is what lets it stop anything.</b>
/// AvaloniaEdit's own handler of a caret move asks on every one, and it was added in <c>TextArea</c>'s
/// constructor, ahead of the pane's. So this runs before the pane's handler at every level of a recursion that
/// handler makes, and a throw from here unwinds it. Added to the caret's event itself it would run after the
/// pane's handler, which never returns.
/// </remarks>
internal sealed class CaretTripwire : IDisposable
{
    /// <summary>Requests in one test past which the caret is running away: two for each move, and no test here makes ten.</summary>
    private const int Limit = 64;

    private readonly TextArea _area;
    private int _count;

    public CaretTripwire(DiffPanePresenter pane)
    {
        _area = pane.TextArea;
        _area.AddHandler(Control.RequestBringIntoViewEvent, OnRequestBringIntoView);
    }

    public void Dispose()
    {
        _area.RemoveHandler(Control.RequestBringIntoViewEvent, OnRequestBringIntoView);
    }

    private void OnRequestBringIntoView(object? sender, RoutedEventArgs e)
    {
        _count++;
        if (_count > Limit)
        {
            throw new InvalidOperationException(
                $"The caret asked to be brought into view {_count} times: it is being moved back and forth, and would be "
                + "until the stack overflowed.");
        }
    }
}
