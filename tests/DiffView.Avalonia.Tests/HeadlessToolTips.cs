using Avalonia.Controls;
using Avalonia.Styling;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// What every headless test application adds to its styles, so that no window of a test opens a tooltip.
/// </summary>
/// <remarks>
/// A tooltip waits on the real clock, never on a view's hand-advanced one: <c>ToolTipService</c> arms a
/// <c>DispatcherTimer</c> of <c>ToolTip.ShowDelay</c>, 400 ms, when the pointer comes to rest on a control that has a
/// tip, a repaint under a pointer that has not moved included, and the dispatcher promotes a due timer after every job
/// it runs, so a test's own <c>RunJobs()</c> opens it once that much wall time has passed. The headless platform draws
/// popups in the window's overlay, so the open tip lies over the window 20 px below the pointer and takes a press
/// meant for whatever it covers. After a click on the find bar's Match case toggle it covered the Next button, and the
/// click on Next was lost on a slow box and on no other: open item 77. Every button and input control here carries a
/// tip, so every click a test makes is open to it. <c>ToolTip.ServiceEnabled</c> is inherited, so one setter on the
/// window reaches every control in it, the overlay's included.
/// </remarks>
internal static class HeadlessToolTips
{
    /// <summary>A style that turns the tooltip service off in every window; a new one each call, one for each application.</summary>
    public static Style Off() => new(static x => x.Is<Window>())
    {
        Setters = { new Setter(ToolTip.ServiceEnabledProperty, false) },
    };
}
