using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Threading;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// The setup every headless test stands on, asked by tests that fail where it does. xunit 3.2.2 drops the error of a test
/// that never started, so under <c>dotnet test</c> a headless test whose setup throws is missing from a run that passes.
/// </summary>
public sealed class HeadlessSetupTests
{
    /// <summary>
    /// The test application is set up from an ordinary test, whose error is kept: with one letter left out of the
    /// theme's address every headless test went missing, and this one says why.
    /// </summary>
    [Fact]
    public async Task The_test_application_can_be_set_up() => await SetUpOnce();

    [AvaloniaFact]
    public void The_setup_of_a_headless_test_claims_the_UI_thread()
        => Assert.Same(Dispatcher.UIThread, UiThreadClaim.Last);

    /// <summary>A probe stands where the platform's first step does, and asks from another thread whose the UI thread is.</summary>
    [Fact]
    public async Task The_claim_comes_before_the_first_step_of_the_setup()
    {
        // A dispatch ends by letting go of the UI thread, so nobody holds it as the claim is made, nor afterwards.
        await SetUpOnce();
        try
        {
            Thread? owner = null;
            AppBuilder builder = AppBuilder.Configure<Application>()
                                           .UseRuntimePlatformSubsystem(() => owner = OwnerAsAnotherThreadFindsIt(), "a probe")
                                           .ClaimingTheUiThreadFirst();

            Assert.NotNull(builder.RuntimePlatformServicesInitializer);
            builder.RuntimePlatformServicesInitializer();

            Assert.Same(Thread.CurrentThread, owner);
        }
        finally
        {
            await SetUpOnce();
        }
    }

    /// <summary>The other thread asks first here, with nobody holding the UI thread, so it is the one that takes it.</summary>
    [Fact]
    public async Task A_setup_that_finds_the_UI_thread_taken_names_the_thread_that_took_it()
    {
        await SetUpOnce();
        try
        {
            Thread other = OwnerAsAnotherThreadFindsIt();
            AppBuilder builder = AppBuilder.Configure<Application>()
                                           .UseRuntimePlatformSubsystem(static () => { }, "a probe")
                                           .ClaimingTheUiThreadFirst();

            Assert.NotNull(builder.RuntimePlatformServicesInitializer);
            InvalidOperationException refused = Assert.Throws<InvalidOperationException>(builder.RuntimePlatformServicesInitializer);

            Assert.Contains($"Thread {other.ManagedThreadId} (", refused.Message, StringComparison.Ordinal);
        }
        finally
        {
            await SetUpOnce();
        }
    }

    /// <summary>
    /// A pointer resting on a control opens no tooltip in a test's window, however long it rests: see
    /// <see cref="HeadlessToolTips"/>. The delay is zero here, which stands for a rest longer than any delay, the clock a
    /// tooltip waits on being the real one, which no test advances.
    /// </summary>
    [AvaloniaFact]
    public void A_pointer_resting_on_a_control_opens_no_tooltip_in_a_test_window()
    {
        TestLogSink.Instance.Clear();
        Button button = new()
        {
            Content = "a button",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
        };
        ToolTip.SetTip(button, "a tip");
        ToolTip.SetShowDelay(button, 0);
        Window window = new() { Width = 240, Height = 120, Content = button };
        window.Show();
        try
        {
            window.MouseMove(new Point(120, 60));

            Assert.True(button.IsPointerOver, "the pointer is not over the button, so no tooltip was asked for");
            Assert.False(
                ToolTip.GetIsOpen(button),
                "a tooltip opened in a test window, where it lies over the window and takes a click meant for what it covers");
        }
        finally
        {
            window.Close();
        }

        TestLogSink.AssertNoWarnings();
    }

    // A dispatch's task completes on the session's thread, and what awaits it goes on there. The yield leaves that
    // thread before the test ends, a test that fails included: the next headless test would block it waiting for itself.
    private static async Task SetUpOnce()
    {
        try
        {
            await HeadlessUnitTestSession.GetOrStartForAssembly(typeof(HeadlessSetupTests).Assembly)
                                         .Dispatch(static () => { }, TestContext.Current.CancellationToken);
        }
        finally
        {
            await Task.Yield();
        }
    }

    // A thread of its own, because a pool task can run on the thread that waits for it.
    private static Thread OwnerAsAnotherThreadFindsIt()
        => Task.Factory.StartNew(
                   static () => Dispatcher.UIThread.Thread,
                   CancellationToken.None,
                   TaskCreationOptions.LongRunning,
                   TaskScheduler.Default)
               .GetAwaiter()
               .GetResult();
}
