using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Threading;
using Bennewitz.Ninja.DiffView;
using Bennewitz.Ninja.LayeredEditors.Avalonia.Diagnostics;
using Semi.Avalonia;
using Serilog;

namespace Bennewitz.Ninja.AgentBaseline;

/// <summary>
/// The application the review window runs in, configured as the tests' <c>BaselineTestApp</c> is: Semi
/// as the base theme and the DiffView styles on top, so what a test asserts is the window the operator
/// sees.
/// </summary>
/// <remarks>
/// <para>
/// ⚠ Written in code, with no markup of its own, so it adds nothing to what the accessibility and grid
/// gates scan in <c>src</c>. The style include is not trimmed here: only the library's projects run the
/// trim analyser, and this app is neither trimmed nor published. ⛔ <see cref="Run"/> starts a platform
/// lifetime, which no headless test can, so it is the one part of the start-up a by-hand run judges.
/// </para>
/// <para>
/// Plan 00037 step 3: once the framework runs, it installs the diagnostics package's hooks, the F12 live-log window
/// and the logger of binding errors that bypass Avalonia's own, and the two last-chance exception handlers the demo
/// has, each writing what it caught and showing it. Both are adapted from ClaudeForge's <c>App.axaml.cs</c> (MIT), as
/// the demo's are.
/// </para>
/// </remarks>
internal sealed class App(StartupPlan plan) : Application
{
    /// <summary>Opens the review <paramref name="plan"/> describes and runs until its window closes.</summary>
    /// <returns>The lifetime's exit code.</returns>
    internal static int Run(StartupPlan plan) =>
        AppBuilder.Configure(() => new App(plan))
                  .UsePlatformDetect()
                  .StartWithClassicDesktopLifetime([]);

    public override void Initialize()
    {
        Styles.Add(new SemiTheme { Locale = CultureInfo.GetCultureInfo("en-US") });
        Styles.Add(new StyleInclude(new Uri("avares://AgentBaseline/")) { Source = DiffViewResources.ThemeUri });
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // The half of the diagnostics bootstrap that needs a running framework: the F12 live-log window, and the
        // binding errors that bypass Avalonia's own logger.
        AvaloniaDiagnostics.InstallAvaloniaHooks();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Before any window exists, so an exception while the review's window is built is caught too.
            Dispatcher.UIThread.UnhandledException += OnUiThreadUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            desktop.MainWindow = Startup.Open(plan, new ReviewWindow(), this);

            // The F12 window has no owner, so closing the review must end the process.
            desktop.ShutdownMode = ShutdownMode.OnMainWindowClose;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void OnUiThreadUnhandledException(object? sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // Handled, so Avalonia does not end the process before the dialog can show.
        e.Handled = true;

        AggregateException? aggregate = e.Exception as AggregateException;
        if (IsBenignLinuxInfrastructureException(e.Exception)
            || (aggregate is not null && aggregate.Flatten().InnerExceptions.All(IsBenignLinuxInfrastructureException)))
        {
            Log.Debug(e.Exception, "[App.Ignored] origin=UIThread reason=\"DBus or the desktop portal is unavailable\"");
            return;
        }

        Log.Error(e.Exception, "[App.Unhandled] origin=UIThread reason=\"an exception reached the UI thread's handler, and the crash dialog shows it\"");
        ShowCrashDialog(e.Exception);
    }

    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        // Observed, so the runtime does not throw it again on the finalizer thread.
        e.SetObserved();
        AggregateException exception = e.Exception.Flatten();

        // Cancellation is control flow, not a crash.
        if (exception.InnerExceptions.All(inner => inner is OperationCanceledException))
        {
            Log.Verbose(exception, "[App.Ignored] origin=TaskScheduler reason=\"a task was cancelled\"");
            return;
        }

        if (exception.InnerExceptions.All(IsBenignLinuxInfrastructureException))
        {
            Log.Debug(exception, "[App.Ignored] origin=TaskScheduler reason=\"DBus or the desktop portal is unavailable\"");
            return;
        }

        Log.Error(exception, "[App.Unhandled] origin=TaskScheduler reason=\"a task's exception was never observed, and the crash dialog shows it\"");
        Dispatcher.UIThread.Post(() => ShowCrashDialog(exception));
    }

    /// <summary>
    /// True for a known benign Linux infrastructure miss: the desktop portal or the DBus session service is absent,
    /// which is a capability-detection failure and not a defect. The type-name check avoids a reference to Tmds.DBus,
    /// and the message checks are held to Linux so that a like-named exception elsewhere is never downgraded.
    /// </summary>
    private static bool IsBenignLinuxInfrastructureException(Exception exception)
    {
        if (exception.GetType().FullName == "Tmds.DBus.Protocol.DBusException")
        {
            return true;
        }

        if (!OperatingSystem.IsLinux())
        {
            return false;
        }

        return exception.Message.StartsWith("org.freedesktop.DBus.Error.", StringComparison.Ordinal)
               || exception.Message.StartsWith("org.freedesktop.portal.", StringComparison.Ordinal);
    }

    private static void ShowCrashDialog(Exception exception) =>
        AvaloniaDiagnostics.ShowFatalErrorDialog(
            "Agent baseline met an unexpected error.\nThe details below can be copied into a report.",
            exception);
}
