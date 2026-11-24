using System.Diagnostics;
using Avalonia;
using Bennewitz.Ninja.DiffView;
using Bennewitz.Ninja.LayeredEditors.Avalonia.Diagnostics;
using Serilog;

namespace Bennewitz.Ninja.DiffView.Demo;

// This demo is a HARNESS for driving the controls by hand, not a sample to copy wholesale: its own
// chrome stays English on purpose, and its flags exist for testing. Someone putting the control into
// their own application wants docs/hosting-diffview.md instead.
//
// Bootstrap order follows ClaudeForge's Program.cs (MIT): flags → crash handler → logging →
// deferred flag warnings → boot inside a try that shows both dialogs and flushes the log.
internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        // 0. The run's clock, for the exit line.
        long started = Stopwatch.GetTimestamp();

        // 1. Flags — parse only. Nothing can be logged yet.
        DebugFlags.Parse(args);

        // 2. AppDomain crash handler — catches fatal exceptions on non-Avalonia threads and during
        //    CLR initialization. The Avalonia runtime is likely dead by then, so the native OS
        //    dialog is the surface. Log.Fatal is a no-op until the pipeline exists.
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            Exception? exception = e.ExceptionObject as Exception;
            Log.Fatal(exception, "[App.Unhandled] origin=AppDomain terminating={Terminating} reason=\"an exception no handler caught\"", e.IsTerminating);
            AvaloniaDiagnostics.ShowNativeFatalError(exception?.ToString() ?? "Unknown fatal error.");
        };

        // 3. Logging pipeline: bucketed rolling file (8 h buckets, 3 d retention), Trace, the F12
        //    live-log window, and Avalonia's internal logger bridged with the noisy areas muted.
        string logsDirectory = LogPaths.LogsDirectory;
        AvaloniaDiagnostics.ConfigureLogging(new AvaloniaDiagnosticsOptions
        {
            AppName = "DiffView Demo",
            LogsDirectory = logsDirectory,
            MinimumLevel = DebugFlags.MinimumLevel,
            FileNamePrefix = "diffview",
        });
        DemoLogging.Initialize();

        // 4. Deferred flag warnings and the active-flags summary.
        DebugFlags.LogSummary();

        // 4a. The machine, beside the flags: a report says where it ran without anyone asking.
        ActionLog.LogMachine();

        // 4b. --culture drives the library's own text, not the operating system's. It is set here
        //     rather than wired per control because DiffViewStrings resolves at the moment a string
        //     is used, so one assignment before the first window covers everything the library
        //     draws. The demo's own menus stay English on purpose: the surface under judgement in a
        //     by-hand pass is the library's.
        if (DebugFlags.Culture is { } culture)
        {
            DiffViewStrings.Localization = new DiffViewLocalization { Culture = culture };
        }

        // 5. Boot. The start and exit lines bracket a run, in the form AppServices' entry point will
        //    write them, so a post-mortem can tell a crash (a start with no exit) from a clean quit.
        int code = 1;
        bool unhandled = false;
        try
        {
            Log.Information(
                "[App.Start] app={App} version={Version} pid={Pid}",
                typeof(Program).Assembly.GetName().Name ?? "DiffView.Demo",
                typeof(Program).Assembly.GetName().Version?.ToString() ?? "unknown",
                Environment.ProcessId);
            Console.Error.WriteLine($"[DiffView] log directory: {logsDirectory}");
            Log.Information("[App.LogDirectory] path=\"{Path}\"", logsDirectory);
            if (OperatingSystem.IsLinux())
            {
                Log.Information("[App.Session] kind={Kind}", SessionKind());
            }

            code = BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex)
        {
            // Last resort during bootstrap: both dialogs, because either runtime may be the one
            // that is still alive.
            unhandled = true;
            Log.Fatal(ex, "[App.Unhandled] origin=Main reason=\"a fatal error during Avalonia's bootstrap\"");
            AvaloniaDiagnostics.ShowFatalErrorDialog("DiffView Demo encountered a fatal error during startup.", ex);
            AvaloniaDiagnostics.ShowNativeFatalError(ex.ToString());
        }
        finally
        {
            // An exit after an unhandled exception says so, as AppKit's plan 00009 has the entry point write it.
            long elapsed = (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            if (unhandled)
            {
                Log.Information("[App.Exit] code={Code} elapsedMs={ElapsedMs} reason=unhandledException", code, elapsed);
            }
            else
            {
                Log.Information("[App.Exit] code={Code} elapsedMs={ElapsedMs}", code, elapsed);
            }

            Log.CloseAndFlush();
        }

        return code;
    }

    // LogToTrace() is deliberately absent: Avalonia's events reach Trace through the Serilog
    // bridge, and adding it here would double-emit them.
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>()
                         .UsePlatformDetect()
                         .WithInterFont();
    }

    /// <summary>
    /// Which kind of desktop session a Linux run is in, as one of five words. A log line carries no
    /// environment variable's value, so <c>XDG_SESSION_TYPE</c> is read and only the kind it names is
    /// written, never what it holds.
    /// </summary>
    private static string SessionKind() => Environment.GetEnvironmentVariable("XDG_SESSION_TYPE")?.ToLowerInvariant() switch
    {
        null or "" => "unset",
        "wayland" => "wayland",
        "x11" => "x11",
        "tty" => "tty",
        _ => "other",
    };
}
