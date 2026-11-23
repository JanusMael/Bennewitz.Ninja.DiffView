using System.Globalization;
using Avalonia.Input;
using Bennewitz.Ninja.DiffView.Core;
using Microsoft.Extensions.Logging;
using TextInfo = Bennewitz.Ninja.DiffView.Core.TextInfo;

namespace Bennewitz.Ninja.DiffView;

/// <summary>
/// The one place the library formats log lines, so the rule is enforced in one place: a line
/// carries counts, line numbers, lengths, paths, codes and timings — never document text, not a
/// line, not a match, not a piece, because the content under comparison may be a secret. Every
/// state transition is <c>Information</c>, every warning <c>Warning</c>, every fault
/// <c>Error</c> with the exception attached, cancellation and supersession <c>Debug</c>.
/// </summary>
/// <remarks>
/// A line is in the family's form, plan 00037's decision 2: a tag, <c>[Area.Kind]</c>, then
/// <c>key=value</c> pairs and nothing else. Free text is quoted by the template itself,
/// <c>path="{Path}"</c>, and no hole carries <c>:l</c>. Every value handed to a hole is a string or a
/// number, because a sink decides how anything else reads: an enum goes in by its name and a flag as
/// <c>true</c> or <c>false</c>. The line a family sink writes, rendering <c>{Message:lj}</c>, is then
/// the line <c>Microsoft.Extensions.Logging</c> writes, where the enum itself would read
/// <c>side="Left"</c> in the first and the flag itself <c>aligned=True</c> in the second.
/// </remarks>
internal static class DiffViewLog
{
    public static void StateChanged(ILogger? logger, DiffViewState from, DiffViewState to, string? reason)
    {
        if (reason is null)
        {
            logger?.LogInformation("[Diff.State] from={From} to={To}", from.ToString(), to.ToString());
        }
        else
        {
            logger?.LogInformation("[Diff.State] from={From} to={To} reason=\"{Reason}\"", from.ToString(), to.ToString(), reason);
        }
    }

    public static void SourceAssigned(ILogger? logger, DiffSide side, PaneSource? source)
    {
        if (source is null)
        {
            logger?.LogInformation("[Diff.SourceCleared] side={Side}", side.ToString());
            return;
        }

        TextInfo info = TextProbe.Probe(source);
        logger?.LogInformation(
            "[Diff.Source] side={Side} lines={Lines} chars={Chars} encoding={Encoding} lineEnding={LineEnding} binary={Binary} path=\"{Path}\"",
            side.ToString(), info.LineCount, info.Length, info.Encoding?.WebName ?? "text", info.LineEnding.ToString(), Flag(info.IsBinary), source.Path ?? string.Empty);
    }

    public static void BuildStarted(ILogger? logger, int generation, DiffOptions options)
    {
        logger?.LogDebug(
            "[Build.Started] generation={Generation} ignoreWhitespace={IgnoreWhitespace} ignoreCase={IgnoreCase} wordDiff={WordDiff} forceAlignment={ForceAlignment}",
            generation, Flag(options.IgnoreWhitespace), Flag(options.IgnoreCase), options.WordDiff.ToString(), Flag(options.ForceAlignment));
    }

    public static void BuildCompleted(ILogger? logger, int generation, DiffDiagnostics diagnostics, int warningCount)
    {
        logger?.LogInformation(
            "[Build.Completed] generation={Generation} elapsedMs={ElapsedMs} rows={Rows} blocks={Blocks} inserted={Inserted} deleted={Deleted} modified={Modified} similarity={Similarity} aligned={Aligned} warnings={Warnings}",
            generation,
            diagnostics.BuildTime.TotalMilliseconds.ToString("F1", CultureInfo.InvariantCulture),
            diagnostics.RowCount, diagnostics.BlockCount, diagnostics.Inserted, diagnostics.Deleted, diagnostics.Modified,
            diagnostics.Similarity.ToString("F3", CultureInfo.InvariantCulture), Flag(diagnostics.Aligned), warningCount);
    }

    public static void BuildWarning(ILogger? logger, DiffWarning warning)
    {
        // The warning messages are the builder's own sentences over counts and codes.
        logger?.LogWarning("[Build.Warning] code={Code} reason=\"{Reason}\"", warning.Code.ToString(), warning.Message);
    }

    public static void BuildFailed(ILogger? logger, int generation, DiffBuildException exception)
    {
        // The reason is the message the error banner shows, which the exception attached carries too.
        logger?.LogError(exception, "[Build.Failed] generation={Generation} code={Code} reason=\"{Reason}\"", generation, exception.Code.ToString(), exception.Message);
    }

    public static void BuildCancelled(ILogger? logger, int generation)
    {
        logger?.LogDebug("[Build.Cancelled] generation={Generation}", generation);
    }

    public static void BuildSuperseded(ILogger? logger, int generation, int by)
    {
        logger?.LogDebug("[Build.Superseded] generation={Generation} by={By}", generation, by);
    }

    public static void FindStarted(ILogger? logger, int generation, int queryLength, FindOptions options)
    {
        // The query is not logged, only its length: Ctrl+F pre-fills it from the pane's selection,
        // so it may be a piece of the document under comparison.
        logger?.LogDebug(
            "[Find.Started] generation={Generation} queryLength={QueryLength} scope={Scope} matchCase={MatchCase} wholeWord={WholeWord} regex={Regex} changedRowsOnly={ChangedRowsOnly}",
            generation, queryLength, options.Scope.ToString(), Flag(options.MatchCase), Flag(options.WholeWord), Flag(options.UseRegex), Flag(options.ChangedRowsOnly));
    }

    public static void FindCompleted(ILogger? logger, int generation, FindResult result, TimeSpan elapsed)
    {
        logger?.LogInformation(
            "[Find.Completed] generation={Generation} elapsedMs={ElapsedMs} matches={Matches} left={Left} right={Right} truncated={Truncated}",
            generation,
            elapsed.TotalMilliseconds.ToString("F1", CultureInfo.InvariantCulture),
            result.Matches.Count, result.LeftCount, result.RightCount, Flag(result.Truncated));
    }

    public static void FindFailed(ILogger? logger, int generation, Exception? exception)
    {
        // The engine's own message quotes the pattern, which is why only the fact is logged.
        if (exception is null)
        {
            logger?.LogWarning("[Find.Failed] generation={Generation} reason=\"the query is not a valid pattern, or matching timed out\"", generation);
        }
        else
        {
            // The type, not the exception: a message from the matcher can quote the pattern.
            logger?.LogError(
                "[Find.Failed] generation={Generation} exception={Exception} reason=\"the matcher threw, and the find was abandoned\"",
                generation, exception.GetType().FullName);
        }
    }

    public static void FindCancelled(ILogger? logger, int generation)
    {
        logger?.LogDebug("[Find.Cancelled] generation={Generation}", generation);
    }

    public static void FindSuperseded(ILogger? logger, int generation, int by)
    {
        logger?.LogDebug("[Find.Superseded] generation={Generation} by={By}", generation, by);
    }

    public static void SyntaxInstalled(ILogger? logger, DiffSide? side, string languageId)
    {
        // The language, never the file's text; the path is already in the source line above.
        logger?.LogInformation("[Syntax.Installed] pane={Pane} language={Language}", PaneName(side), languageId);
    }

    public static void SyntaxUnavailable(ILogger? logger, DiffSide? side, string extension)
    {
        logger?.LogDebug("[Syntax.Unavailable] pane={Pane} extension=\"{Extension}\"", PaneName(side), extension);
    }

    /// <summary>
    /// Two commands share one gesture. Avalonia decides which fires; saying so is better than
    /// refusing a binding the host asked for or dropping one without a word. Command names and a
    /// gesture, never document text.
    /// </summary>
    public static void KeyGestureConflict(ILogger? logger, string gesture, string first, string second)
    {
        logger?.LogWarning(
            "[Keys.Conflict] gesture={Gesture} first={First} second={Second} reason=\"both commands are bound to the gesture, and which one fires is Avalonia's choice\"",
            gesture, first, second);
    }

    /// <summary>
    /// A gesture was given to a command the view has no meaning for — the unified view and the
    /// two-sided verbs. The binding is skipped, because binding the key to nothing would leave it
    /// dead with no explanation. A command name and a gesture, never document text.
    /// </summary>
    public static void KeyCommandUnsupported(ILogger? logger, string command, string gesture)
    {
        logger?.LogWarning(
            "[Keys.Skipped] command={Command} gesture={Gesture} reason=\"the command has no meaning in the unified view\"",
            command, gesture);
    }

    public static void RenderFault(ILogger? logger, DiffSide? side, RenderFaultEventArgs fault)
    {
        // The subject is a grammar's language, never document text; a decorator that failed over a
        // line reports the line instead, and one that failed over neither reports "-" for both.
        logger?.LogError(
            fault.Exception,
            "[Render.Fault] decorator={Decorator} pane={Pane} line={Line} subject={Subject} reason=\"the decorator threw and was disabled\"",
            fault.Source, PaneName(side), fault.LineNumber?.ToString(CultureInfo.InvariantCulture) ?? "-", fault.Subject ?? "-");
    }

    /// <summary>
    /// A host set word wrap on a pane. Wrapped lines cannot stay row-aligned, so the pane turns it off
    /// again and says so.
    /// </summary>
    public static void WordWrapRefused(ILogger? logger, DiffSide? side)
    {
        logger?.LogWarning("[Pane.WordWrapRefused] pane={Pane} reason=\"wrapped lines cannot stay row-aligned, so word wrap is turned off\"", PaneName(side));
    }

    /// <summary>
    /// A click in a pane, logged at release: which button, which surface it landed on — the text, the
    /// padding above a line, or one of the two margins — and the position it left the caret at, or, in a
    /// margin, on padding, or where it moved no caret, the line it was beside. Positions only, never text.
    /// </summary>
    public static void PaneClick(ILogger? logger, DiffSide? side, MouseButton button, DiffPaneRegion region, bool onPadding, LogPosition at)
    {
        string surface = onPadding && region is not (DiffPaneRegion.LineNumberMargin or DiffPaneRegion.ChangeMarkerMargin)
            ? "Padding"
            : region.ToString();
        if (at.File is { } file)
        {
            logger?.LogDebug(
                "[Pane.Click] pane={Pane} button={Button} region={Region} file={File} at={At}",
                PaneName(side), button.ToString(), surface, file.ToString(), At(at));
        }
        else
        {
            logger?.LogDebug("[Pane.Click] pane={Pane} button={Button} region={Region} at={At}", PaneName(side), button.ToString(), surface, At(at));
        }
    }

    /// <summary>
    /// A selection, once, when the pointer that made it is released: its two ends and its length in
    /// characters — never its text, which may be a secret under comparison.
    /// </summary>
    public static void PaneSelection(ILogger? logger, DiffSide? side, LogPosition from, LogPosition to, int characters)
    {
        if (from.File is not null || to.File is not null)
        {
            logger?.LogDebug(
                "[Pane.Selection] pane={Pane} fromFile={FromFile} from={From} toFile={ToFile} to={To} chars={Chars}",
                PaneName(side), FileName(from.File), At(from), FileName(to.File), At(to), characters);
        }
        else
        {
            logger?.LogDebug("[Pane.Selection] pane={Pane} from={From} to={To} chars={Chars}", PaneName(side), At(from), At(to), characters);
        }
    }

    /// <summary>A fold gave its run back: the rows it restored, 1-based as a reader counts them.</summary>
    public static void FoldOpened(ILogger? logger, int firstRow, int rowCount)
    {
        logger?.LogDebug("[Fold.Opened] firstRow={FirstRow} lastRow={LastRow}", firstRow + 1, firstRow + rowCount);
    }

    /// <summary>
    /// A position in a pane as the interaction lines write it: <c>12:9</c>, or <c>12</c> with no
    /// column. <paramref name="File"/> is set only in the unified view, whose lines each belong to one
    /// of the two files, and is written as a key of its own: <c>file=Left at=12:9</c>.
    /// </summary>
    internal readonly record struct LogPosition(DiffSide? File, int Line, int? Column);

    private static string At(LogPosition position) =>
        position.Column is { } column
            ? string.Create(CultureInfo.InvariantCulture, $"{position.Line}:{column}")
            : position.Line.ToString(CultureInfo.InvariantCulture);

    /// <summary>The file an end of a unified selection belongs to, or <c>-</c> where it belongs to neither.</summary>
    private static string FileName(DiffSide? file) => file?.ToString() ?? "-";

    /// <summary>What a pane is called in a log line: its side, or <c>Unified</c> for the inline view's one pane, which is neither.</summary>
    private static string PaneName(DiffSide? side) => side?.ToString() ?? "Unified";

    /// <summary>A flag as the family's sinks write one, whichever sink writes it.</summary>
    private static string Flag(bool value) => value ? "true" : "false";
}
