using System.Diagnostics;
using System.Runtime.InteropServices;
using Bennewitz.Ninja.LayeredEditors.Avalonia.Diagnostics;
using Serilog;
using Serilog.Events;

namespace Bennewitz.Ninja.AgentBaseline;

/// <summary>
/// Entry point for the baseline consolidation tool: many machines' <c>CLAUDE.md</c> and
/// <c>AGENTS.md</c> reviewed into one new baseline.
/// </summary>
/// <remarks>
/// <para>
/// Plan 00034 step 1 put the project in the solution and deliberately nothing else in it. The parse
/// arrived at step 2, ingest normalisation at step 3, the corpus at step 4, the review at steps 5 and 6,
/// the window at step 7 and the decision file at step 8. <see cref="Startup"/> is what joins them: the
/// command line names a corpus, a seed and the decision file an earlier save wrote, and the window opens
/// on them.
/// </para>
/// <para>
/// Plan 00037 step 3 gave it a log: the demo's pipeline under this tool's own name and directory, which the start-up
/// names before anything else it says; a start line and an exit line around every run the process controls, as
/// AppServices' entry point will write them, so a start with no exit is a death; and the demo's fatal-error hooks.
/// The bootstrap order is the demo's, after ClaudeForge's <c>Program.cs</c> (MIT): crash handler, logging, then the
/// run inside a try that shows both dialogs and flushes the log.
/// </para>
/// </remarks>
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        // The run's clock, for the exit line.
        long started = Stopwatch.GetTimestamp();

        // Fatal exceptions off the UI thread and during the runtime's own start: the window is likely gone by then,
        // so the native dialog is the surface. Log.Fatal writes nothing until the pipeline exists.
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            Exception? exception = e.ExceptionObject as Exception;
            Log.Fatal(exception, "[App.Unhandled] origin=AppDomain terminating={Terminating} reason=\"an exception no handler caught\"", e.IsTerminating);
            AvaloniaDiagnostics.ShowNativeFatalError(exception?.ToString() ?? "Unknown fatal error.");
        };

        // The demo's pipeline, plan 00037 decision 5, under this tool's own name and directory: a rolling file, Trace,
        // the F12 live-log window, and Avalonia's own logger bridged. A line reaches the file as it is written, step 1
        // measured, so a process that dies outright leaves every line written before its death.
        string logsDirectory = ReviewLogging.LogsDirectory;
        AvaloniaDiagnostics.ConfigureLogging(new AvaloniaDiagnosticsOptions
        {
            AppName = "Agent baseline",
            LogsDirectory = logsDirectory,
            MinimumLevel = LogEventLevel.Information,
            FileNamePrefix = "agent-baseline",
        });
        ReviewLogging.Initialize();

        // The start and exit lines bracket a run, in the form AppServices' entry point will write them, so a
        // post-mortem tells a death, a start with no exit, from a quit.
        int code = 1;
        bool unhandled = false;
        try
        {
            Log.Information(
                "[App.Start] app={App} version={Version} pid={Pid}",
                typeof(Program).Assembly.GetName().Name ?? "AgentBaseline",
                typeof(Program).Assembly.GetName().Version?.ToString() ?? "unknown",
                Environment.ProcessId);
            Log.Information("[App.LogDirectory] path=\"{Path}\"", logsDirectory);
            Log.Information(
                "[App.Host] machine=\"{Machine}\" os=\"{Os}\" runtime=\"{Runtime}\"",
                Environment.MachineName,
                RuntimeInformation.OSDescription,
                RuntimeInformation.FrameworkDescription);
            if (OperatingSystem.IsLinux())
            {
                Log.Information("[App.Session] kind={Kind}", SessionKind());
            }

            Console.Out.WriteLine($"The log is in {logsDirectory}.");
            code = Run(args, Environment.CurrentDirectory, Console.Out, Console.Error, App.Run);
        }
        catch (Exception ex)
        {
            // Last resort: both dialogs, because either runtime may be the one still alive.
            unhandled = true;
            Log.Fatal(ex, "[App.Unhandled] origin=Main reason=\"an exception the review did not handle\"");
            AvaloniaDiagnostics.ShowFatalErrorDialog("Agent baseline met an error it could not recover from.", ex);
            AvaloniaDiagnostics.ShowNativeFatalError(ex.ToString());
        }
        finally
        {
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

    /// <summary>
    /// Reads the command line and opens the review it names, saying first everything the corpus left out.
    /// </summary>
    /// <param name="args">The command line.</param>
    /// <param name="workingDirectory">What a relative path on it is taken against.</param>
    /// <param name="output">Where the start-up says what it is about to review.</param>
    /// <param name="errors">Where a refusal is said.</param>
    /// <param name="review">Runs the review; <see cref="App.Run"/> outside the tests.</param>
    /// <returns>
    /// The review's own exit code, or 2 when the start-up refused — a tool that cannot start and reports
    /// success is the shape of defect this repository keeps finding.
    /// </returns>
    /// <remarks>
    /// What it says on the console it writes to the review's log as well, plan 00037 decision 8: the command line's
    /// shape, the corpus, the seed, the decision file and everything left out, or the refusal.
    /// </remarks>
    internal static int Run(
        IReadOnlyList<string> args,
        string workingDirectory,
        TextWriter output,
        TextWriter errors,
        Func<StartupPlan, int> review)
    {
        StartupRequest request;
        try
        {
            request = Startup.Parse(args, workingDirectory);
        }
        catch (StartupRefusedException refused)
        {
            ReviewLog.StartupRefused(ReviewLogging.Review, refused.Message);
            errors.WriteLine($"agent-baseline: {refused.Message}");
            errors.WriteLine(Startup.Usage);
            return 2;
        }

        ReviewLog.CommandLine(ReviewLogging.Review, request);

        StartupPlan plan;
        try
        {
            plan = Startup.Prepare(request);
        }
        catch (Exception ex) when (ex is StartupRefusedException or CorpusRefusedException)
        {
            ReviewLog.StartupRefused(ReviewLogging.Review, ex.Message);
            errors.WriteLine($"agent-baseline: {ex.Message}");
            return 2;
        }

        ReviewLog.Started(ReviewLogging.Review, request, plan);
        foreach (string line in Startup.Describe(plan))
        {
            output.WriteLine(line);
        }

        return review(plan);
    }

    /// <summary>
    /// Which kind of desktop session a Linux run is in, as one of five words. No line carries an environment
    /// variable's value, so <c>XDG_SESSION_TYPE</c> is read and only the kind it names is written, as the demo does.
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
