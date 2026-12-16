using Bennewitz.Ninja.DiffView.Core;

namespace Bennewitz.Ninja.DiffView;

/// <summary>
/// The builds a view is asked for, taken up one at a time: what a host asks for while the view is telling it of a
/// build waits until the view has finished saying it, and the last asked for is the one that runs.
/// </summary>
/// <remarks>
/// A view raises a property change for each part of what it says, as a build starts and as one lands, and a host may
/// assign a source or set an option from a handler of any of them. Taken up there, the host's build would begin inside
/// a change half made, and the rest of that change would be written over it: the view would say it is ready while that
/// build ran, or go on with a token the newer build had disposed. Both views hold one of these, because a second copy
/// of the order is where the two would part.
/// </remarks>
/// <param name="takeSource">Puts the source a side was assigned in place of the one before.</param>
/// <param name="announce">
/// Says that a build starts, over the sources and the options as they are, with the model on screen kept until it lands
/// or not. Returns what runs it, or null where there is nothing to compare.
/// </param>
/// <param name="inFlight">Told of a build that is still running once its start has returned.</param>
internal sealed class BuildRequests(Action<DiffSide> takeSource, Func<bool, Func<Task>?> announce, Action<Task> inFlight)
{
    private bool _announcing;

    private bool _left;

    private bool _right;

    private bool _build;

    private bool Waiting => _left || _right || _build;

    /// <summary>A side was assigned a source: it is put in place and compared.</summary>
    public void SourceAssigned(DiffSide side)
    {
        if (side == DiffSide.Left)
        {
            _left = true;
        }
        else
        {
            _right = true;
        }

        TakeUp();
    }

    /// <summary>The sides as they are want comparing again: an option changed, or one of them was edited.</summary>
    public void Rebuild()
    {
        _build = true;
        TakeUp();
    }

    /// <summary>
    /// Says what a build came to, then takes up what the host asked for meanwhile. False when it asked for another
    /// build: what was just said is then not the last word, and that build says its own.
    /// </summary>
    public bool Land(Action landing)
    {
        Announce(landing);
        if (!Waiting)
        {
            return true;
        }

        TakeUp();
        return false;
    }

    private void TakeUp()
    {
        if (_announcing)
        {
            return;
        }

        // A loop and not a recursion: a host may answer what is said of one build by asking for another, and only the
        // one nobody answered runs.
        Func<Task>? run = null;
        while (Waiting)
        {
            (bool left, bool right) = (_left, _right);
            _left = _right = _build = false;
            Announce(() =>
            {
                if (left)
                {
                    takeSource(DiffSide.Left);
                }

                if (right)
                {
                    takeSource(DiffSide.Right);
                }

                // The model on screen describes the text it was built from, so it goes when a source does.
                run = announce(!left && !right);
            });
        }

        // A build can land inside this call, its worker done before it was awaited. Landing has by then said what is in
        // flight: nothing, or the build a host began in answer to this one.
        if (run?.Invoke() is { IsCompleted: false } build)
        {
            inFlight(build);
        }
    }

    private void Announce(Action announcement)
    {
        // A handler that runs the dispatcher can land an older build inside an announcement, which is then still going on.
        bool within = _announcing;
        _announcing = true;
        try
        {
            announcement();
        }
        finally
        {
            _announcing = within;
        }
    }
}
