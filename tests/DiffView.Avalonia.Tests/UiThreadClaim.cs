using Avalonia;
using Avalonia.Threading;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// Has the headless session's thread take the UI thread as the first step of every test's setup, ahead of anything slow.
/// </summary>
/// <remarks>
/// Under <c>PerTest</c> the session lets go of the UI thread as each test starts, and takes it again only as the
/// compositor is built, near the end of that setup. A thread that reads <see cref="Dispatcher.UIThread"/> or makes an
/// Avalonia object in between owns it, and the test that is starting is lost. The claim leaves under a microsecond of
/// that moment and not none, so a thread that still gets there first is named: it is what says whose work was left
/// running. AvaloniaUI/Avalonia#22021 is the race; once Avalonia takes the thread as it lets go of it, this goes.
/// </remarks>
internal static class UiThreadClaim
{
    /// <summary>The dispatcher the newest setup claimed, which is the one its test runs on.</summary>
    public static Dispatcher? Last { get; private set; }

    public static AppBuilder ClaimingTheUiThreadFirst(this AppBuilder builder)
    {
        Action runtime = builder.RuntimePlatformServicesInitializer
            ?? throw new InvalidOperationException("The builder has no runtime platform to set up.");
        return builder.UseRuntimePlatformSubsystem(
            () =>
            {
                Last = Dispatcher.UIThread;
                if (!Last.CheckAccess())
                {
                    Thread owner = Last.Thread;
                    throw new InvalidOperationException(
                        $"Thread {owner.ManagedThreadId} ('{owner.Name}') took the UI thread as this test was being set up.");
                }

                runtime();
            },
            builder.RuntimePlatformServicesName ?? string.Empty);
    }
}
