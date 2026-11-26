using Avalonia.Threading;

namespace Bennewitz.Ninja.DiffView;

/// <summary>
/// A line written once what it describes has rested — a side's edits, a query typed into the find bar —
/// or sooner, when the view writes another act's line first. Plan 00037's decision 1: typing is one act
/// once it stops, never a line a keystroke.
/// </summary>
/// <remarks>
/// ⛔ The flush before another act's line is what keeps the log in the order things were done. Written at
/// the rest alone, three keystrokes and an F7 pressed inside it would read F7 first and the edit after
/// it, which is an edit made to a change the reader had already left.
/// <para>
/// The rest runs on the view's <see cref="TimeProvider"/>, so a test advances it by hand. Its timer comes
/// due on the pool and posts the write to the UI thread, and a write a flush already made is not made
/// again: a timer that came due as a newer line was armed carries an older generation, and writes nothing.
/// </para>
/// </remarks>
internal sealed class RestingLine
{
    private ITimer? _timer;
    private Action? _write;
    private int _generation;

    /// <summary>Whether a line is waiting to be written.</summary>
    public bool IsPending => _write is not null;

    /// <summary>
    /// Waits <paramref name="rest"/> on <paramref name="clock"/> from now, then writes; the wait starts over
    /// at each call, so the line written is the last one armed.
    /// </summary>
    public void Arm(TimeProvider clock, TimeSpan rest, Action write)
    {
        _timer?.Dispose();
        _write = write;
        int generation = ++_generation;
        _timer = clock.CreateTimer(
            _ => Dispatcher.UIThread.Post(() =>
            {
                if (generation == _generation)
                {
                    Flush();
                }
            }),
            state: null,
            rest,
            Timeout.InfiniteTimeSpan);
    }

    /// <summary>Writes the waiting line now, if there is one, and stops its wait.</summary>
    public void Flush()
    {
        _timer?.Dispose();
        _timer = null;
        Action? write = _write;
        _write = null;
        write?.Invoke();
    }
}
