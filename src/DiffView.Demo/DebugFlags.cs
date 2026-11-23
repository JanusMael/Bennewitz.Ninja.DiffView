using System.Globalization;
using Serilog;
using Serilog.Events;

namespace Bennewitz.Ninja.DiffView.Demo;

internal enum DemoTheme
{
    Semi,
    Fluent,
    Simple,
}

/// <summary>Which of the library's three controls the demo puts on screen.</summary>
internal enum DemoView
{
    /// <summary><see cref="SideBySideDiffView"/>, the editor.</summary>
    SideBySide,

    /// <summary><see cref="InlineDiffView"/>, the unified view.</summary>
    Unified,

    /// <summary><see cref="DiffViewer"/>, the read-only viewer.</summary>
    Viewer,
}

/// <summary>
/// Command-line flags for the demo. Two-phase, in ClaudeForge's order: <see cref="Parse"/> runs
/// before the logging pipeline exists and emits nothing; <see cref="LogSummary"/> runs after it
/// and flushes the deferred warnings plus one summary line.
/// </summary>
internal static class DebugFlags
{
    private static readonly List<string> Deferred = [];

    /// <summary>Base theme: Semi (default), Fluent or Simple. <c>--theme &lt;name&gt;</c>.</summary>
    public static DemoTheme Theme { get; private set; } = DemoTheme.Semi;

    /// <summary>Requested variant: <c>light</c>, <c>dark</c>, or <c>default</c> (follow the OS). <c>--variant &lt;name&gt;</c>.</summary>
    public static string Variant { get; private set; } = "default";

    /// <summary>File to open in the left pane. <c>--left &lt;path&gt;</c>.</summary>
    public static string? LeftPath { get; private set; }

    /// <summary>File to open in the right pane. <c>--right &lt;path&gt;</c>.</summary>
    public static string? RightPath { get; private set; }

    /// <summary>
    /// The view the demo starts in: side by side by default, the unified view with <c>--unified</c>,
    /// the read-only viewer with <c>--viewer</c>. One choice, as the View menu's Control submenu is;
    /// given both flags, the last one wins and a warning says so.
    /// </summary>
    public static DemoView View { get; private set; } = DemoView.SideBySide;

    /// <summary>
    /// Which sides start editable: <c>left</c>, <c>right</c> or <c>both</c>.
    /// <c>--edit &lt;side&gt;</c>. Nothing by default, as the View menu's two switches are.
    /// </summary>
    /// <remarks>
    /// `AGENTS.md` §9 has wanted this since plan 00004. Without it the copy arrows and in-pane
    /// editing can only be switched on by clicking through the View menu, which is the slowest
    /// part of every by-hand pass and the one most likely to be got wrong — the menu keeps its
    /// scroll offset between openings, so a coordinate that worked a minute ago lands elsewhere.
    /// </remarks>
    public static bool EditLeft { get; private set; }

    /// <inheritdoc cref="EditLeft"/>
    public static bool EditRight { get; private set; }

    /// <summary>
    /// Whether to start on the colour-blind-safe palette: <c>--palette colour-blind</c>
    /// (<c>color-blind</c> too), against <c>--palette default</c>.
    /// </summary>
    /// <remarks>
    /// The capture half of a by-hand pass takes a window's pixels without the foreground and drives
    /// nothing, so before this flag it could not reach the colour-blind palette at all — the one
    /// palette whose whole purpose is that some readers cannot use the other was reachable only by
    /// clicking through the View menu. Found by open item 9's Windows run. Like <c>--edit</c>, this
    /// is applied by setting the menu item the View menu sets, never the toggle underneath it, so
    /// the flag and the menu cannot disagree about what is on.
    /// </remarks>
    public static bool ColourBlindPalette { get; private set; }

    /// <summary>
    /// The UI culture to resolve the library's text in: <c>--culture &lt;name&gt;</c>, e.g.
    /// <c>pt-BR</c>. Null follows the machine's.
    /// </summary>
    /// <remarks>
    /// This drives <see cref="DiffViewLocalization.Culture"/>, not the operating system — the point
    /// is to see a locale at real size without logging in as someone else. The demo's own chrome
    /// stays English; only the library's strings move, which is exactly the surface a by-hand pass
    /// is judging.
    /// </remarks>
    public static CultureInfo? Culture { get; private set; }

    /// <summary>
    /// What <c>--edit</c> resolved to, for the summary line. A flag the summary does not name is
    /// a flag a by-hand pass cannot confirm took effect, which is how this one was found.
    /// </summary>
    public static string EditSummary => (EditLeft, EditRight) switch
    {
        (true, true) => "both",
        (true, false) => "left",
        (false, true) => "right",
        _ => "none",
    };

    /// <summary>What <c>--palette</c> resolved to, for the summary line. <inheritdoc cref="EditSummary"/></summary>
    public static string PaletteSummary => ColourBlindPalette ? "colour-blind" : "default";

    /// <summary>Minimum Serilog level. <c>--log-level &lt;verbose|debug|information|warning|error|fatal&gt;</c>.</summary>
    public static LogEventLevel MinimumLevel { get; private set; } = LogEventLevel.Information;

    /// <summary>Parses <paramref name="args"/>. Emits no log lines; problems are deferred to <see cref="LogSummary"/>.</summary>
    public static void Parse(string[] args)
    {
        DemoView? chosenView = null;

        // Index-based loop: two-token flags consume their value by advancing i.
        for (int i = 0; i < args.Length; i++)
        {
            string flag = args[i].ToLowerInvariant();
            switch (flag)
            {
                case "--theme":
                    if (TryTakeValue(args, ref i, flag, out string? theme))
                    {
                        if (Enum.TryParse(theme, ignoreCase: true, out DemoTheme parsed))
                        {
                            Theme = parsed;
                        }
                        else
                        {
                            Deferred.Add($"Unknown theme '{theme}'; expected semi, fluent or simple. Using {Theme}.");
                        }
                    }

                    break;
                case "--variant":
                    if (TryTakeValue(args, ref i, flag, out string? variant))
                    {
                        string normalized = variant.ToLowerInvariant();
                        if (normalized is "light" or "dark" or "default")
                        {
                            Variant = normalized;
                        }
                        else
                        {
                            Deferred.Add($"Unknown variant '{variant}'; expected light, dark or default. Using {Variant}.");
                        }
                    }

                    break;
                case "--left":
                    if (TryTakeValue(args, ref i, flag, out string? left))
                    {
                        LeftPath = left;
                    }

                    break;
                case "--right":
                    if (TryTakeValue(args, ref i, flag, out string? right))
                    {
                        RightPath = right;
                    }

                    break;
                case "--unified":
                    ChooseView(ref chosenView, DemoView.Unified);
                    break;
                case "--viewer":
                    ChooseView(ref chosenView, DemoView.Viewer);
                    break;
                case "--edit":
                    if (TryTakeValue(args, ref i, flag, out string? sides))
                    {
                        switch (sides.ToLowerInvariant())
                        {
                            case "left":
                                EditLeft = true;
                                break;
                            case "right":
                                EditRight = true;
                                break;
                            case "both":
                                EditLeft = true;
                                EditRight = true;
                                break;
                            default:
                                Deferred.Add($"Unknown side '{sides}'; expected left, right or both. Neither side is editable.");
                                break;
                        }
                    }

                    break;
                case "--palette":
                    if (TryTakeValue(args, ref i, flag, out string? palette))
                    {
                        // Both spellings, because the demo's own menu says "Colour-blind" and half
                        // the estate types the other one.
                        switch (palette.ToLowerInvariant())
                        {
                            case "colour-blind":
                            case "color-blind":
                                ColourBlindPalette = true;
                                break;
                            case "default":
                                ColourBlindPalette = false;
                                break;
                            default:
                                Deferred.Add($"Unknown palette '{palette}'; expected colour-blind or default. The default palette is used.");
                                break;
                        }
                    }

                    break;
                case "--culture":
                    if (TryTakeValue(args, ref i, flag, out string? culture))
                    {
                        try
                        {
                            Culture = CultureInfo.GetCultureInfo(culture);
                        }
                        catch (CultureNotFoundException)
                        {
                            Deferred.Add($"Unknown culture '{culture}'. Using the machine's.");
                        }
                    }

                    break;
                case "--log-level":
                    if (TryTakeValue(args, ref i, flag, out string? level))
                    {
                        if (Enum.TryParse(level, ignoreCase: true, out LogEventLevel parsedLevel))
                        {
                            MinimumLevel = parsedLevel;
                        }
                        else
                        {
                            Deferred.Add($"Unknown log level '{level}'. Using {MinimumLevel}.");
                        }
                    }

                    break;
                default:
                    Deferred.Add($"Unknown flag '{args[i]}' ignored.");
                    break;
            }
        }
    }

    /// <summary>Logs the deferred warnings and the active-flags summary. Call once the pipeline is configured.</summary>
    public static void LogSummary()
    {
        foreach (string warning in Deferred)
        {
            Log.Warning("[App.FlagWarning] reason=\"{Reason}\"", warning);
        }

        Deferred.Clear();

        // Enums by their names, as strings: the sinks render {Message:lj}, which would quote an enum.
        string culture = Culture is null ? "machine" : Culture.Name.Length == 0 ? "invariant" : Culture.Name;
        Log.Information(
            "[App.Flags] theme={Theme} variant={Variant} left=\"{Left}\" right=\"{Right}\" view={View} edit={Edit} palette={Palette} culture={Culture} level={Level}",
            Theme.ToString(), Variant, LeftPath ?? string.Empty, RightPath ?? string.Empty, View.ToString(), EditSummary, PaletteSummary, culture, MinimumLevel.ToString());
    }

    /// <summary>Restores every flag to its default. Test cleanup hook.</summary>
    internal static void ResetForTesting()
    {
        Theme = DemoTheme.Semi;
        Variant = "default";
        LeftPath = null;
        RightPath = null;
        View = DemoView.SideBySide;
        EditLeft = false;
        EditRight = false;
        ColourBlindPalette = false;
        Culture = null;
        MinimumLevel = LogEventLevel.Information;
        Deferred.Clear();
    }

    /// <summary>
    /// Records a view flag. The two view flags are one choice, so a second replaces the first rather
    /// than combining with it, and the deferred warning names the view the demo starts in.
    /// </summary>
    private static void ChooseView(ref DemoView? chosen, DemoView view)
    {
        if (chosen is { } earlier && earlier != view)
        {
            Deferred.Add($"Both --unified and --viewer given; the last one wins, so the demo starts in the {view} view.");
        }

        chosen = view;
        View = view;
    }

    private static bool TryTakeValue(string[] args, ref int index, string flag, out string value)
    {
        if (index + 1 >= args.Length || args[index + 1].StartsWith("--", StringComparison.Ordinal))
        {
            Deferred.Add($"Flag '{flag}' needs a value; ignored.");
            value = string.Empty;
            return false;
        }

        value = args[++index];
        return true;
    }
}
