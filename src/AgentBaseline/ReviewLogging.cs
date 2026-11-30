using Bennewitz.Ninja.DiffView;
using Bennewitz.Ninja.LayeredEditors.Avalonia.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog.Events;
using Serilog.Extensions.Logging;

namespace Bennewitz.Ninja.AgentBaseline;

/// <summary>
/// Where AgentBaseline writes its log and the loggers it writes through — plan 00037 decision 5: the demo's
/// pipeline, under this tool's own name and directory. Logs nothing until <see cref="Initialize()"/>.
/// </summary>
/// <remarks>
/// <para>
/// The review's own lines go to <see cref="Review"/>, under <see cref="Category"/> (decision 8). The view is handed
/// <see cref="Factory"/>, which writes the library's <see cref="DiffViewLogCategories.Interaction"/> lines at
/// <c>Information</c>, the level the log keeps, rather than at the <c>Debug</c> they are written at: the diagnostics
/// package owns the Serilog configuration and offers no per-source minimum to lower, so this is how a pane's clicks,
/// selections and folds land in the same file as the moves and verbs around them.
/// </para>
/// <para>
/// ⚠ A copy of the demo's <c>DemoLogging</c> and <c>LogPaths</c>, not a reference to them: the two apps share no
/// project, and plan 00032 moves both onto <c>Bennewitz.Ninja.AppServices.Avalonia</c>, which replaces both copies
/// at once.
/// </para>
/// </remarks>
internal static class ReviewLogging
{
    /// <summary>The category the review's own lines are written under.</summary>
    internal const string Category = "AgentBaseline.Review";

    /// <summary>The factory the view is handed, the library's interaction lines raised to <c>Information</c>.</summary>
    internal static ILoggerFactory Factory { get; private set; } = NullLoggerFactory.Instance;

    /// <summary>The logger the review's own lines go to.</summary>
    internal static ILogger Review { get; private set; } = NullLogger.Instance;

    /// <summary>
    /// Where the log is written: the per-user place each platform keeps logs in, as the demo's is. A property, so
    /// nothing about the host is captured at type initialisation.
    /// </summary>
    internal static string LogsDirectory
    {
        get
        {
            if (OperatingSystem.IsWindows())
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AgentBaseline", "logs");
            }

            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (OperatingSystem.IsMacOS())
            {
                return Path.Combine(home, "Library", "Logs", "AgentBaseline");
            }

            string? xdgState = Environment.GetEnvironmentVariable("XDG_STATE_HOME");
            string state = string.IsNullOrEmpty(xdgState) ? Path.Combine(home, ".local", "state") : xdgState;
            return Path.Combine(state, "AgentBaseline", "logs");
        }
    }

    /// <summary>
    /// What the start-up hands the diagnostics package: the demo's pipeline under this tool's own name, directory and
    /// file name, keeping <c>Information</c>, the level <see cref="Factory"/> raises the library's interaction lines to.
    /// </summary>
    /// <param name="logsDirectory">Where the log goes: <see cref="LogsDirectory"/>, outside the tests.</param>
    /// <returns>The options <see cref="AvaloniaDiagnostics.ConfigureLogging"/> is handed.</returns>
    /// <remarks>
    /// The package names a log file by its prefix and the bucket's stamp after a <c>-</c>,
    /// <c>agentbaseline-20261130-00.txt</c>, and reads the stamp back out of the name, so it refuses a prefix holding a
    /// <c>-</c> of its own, and refuses it at start-up, before any window opens: <c>agent-baseline</c> did, on the first
    /// run of plan 00037 step 6's build.
    /// </remarks>
    internal static AvaloniaDiagnosticsOptions Options(string logsDirectory) => new()
    {
        AppName = "Agent baseline",
        LogsDirectory = logsDirectory,
        MinimumLevel = LogEventLevel.Information,
        FileNamePrefix = "agentbaseline",
    };

    /// <summary>Writes through the process's Serilog logger, which the diagnostics package configures.</summary>
    internal static void Initialize() => Initialize(Serilog.Log.Logger);

    /// <summary>Writes through <paramref name="logger"/>: the process's own, or a test's.</summary>
    internal static void Initialize(Serilog.ILogger logger)
    {
        Factory = new InteractionAtInformation(new SerilogLoggerFactory(logger));
        Review = Factory.CreateLogger(Category);
    }

    /// <summary>Back to logging nothing. Test cleanup hook.</summary>
    internal static void ResetForTesting()
    {
        Factory = NullLoggerFactory.Instance;
        Review = NullLogger.Instance;
    }

    /// <summary>Every category as it comes, except the library's interaction lines, raised from Debug to Information.</summary>
    private sealed class InteractionAtInformation(ILoggerFactory inner) : ILoggerFactory
    {
        public ILogger CreateLogger(string categoryName)
        {
            ILogger logger = inner.CreateLogger(categoryName);
            return categoryName == DiffViewLogCategories.Interaction ? new Raised(logger) : logger;
        }

        public void AddProvider(ILoggerProvider provider) => inner.AddProvider(provider);

        public void Dispose() => inner.Dispose();

        private sealed class Raised(ILogger inner) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state)
                where TState : notnull => inner.BeginScope(state);

            public bool IsEnabled(LogLevel logLevel) => inner.IsEnabled(Raise(logLevel));

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                inner.Log(Raise(logLevel), eventId, state, exception, formatter);

            private static LogLevel Raise(LogLevel level) => level == LogLevel.Debug ? LogLevel.Information : level;
        }
    }
}
