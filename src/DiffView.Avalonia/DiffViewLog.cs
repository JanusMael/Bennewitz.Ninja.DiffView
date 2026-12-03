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
/// <c>Error</c> with the exception attached, cancellation and supersession <c>Debug</c>, and every act
/// of the control's user <c>Debug</c> under <see cref="DiffViewLogCategories.Interaction"/>.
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
    /// A command run from one of the library's own surfaces, written as it is about to run: by its name,
    /// where it came from — <c>keyboard</c>, through the key map or the find bar's Enter, or
    /// <c>button</c>, the view's own chrome — and what it acts on, where that is a selection or a block,
    /// so a copy says which lines it sent. Never a key: a name survives a rebind and a German keyboard,
    /// and a key is how typing would leak.
    /// </summary>
    public static void Command(ILogger? logger, string command, string source, CommandSubject subject)
    {
        if (subject is { Pane: { } pane, Lines: { } lines })
        {
            logger?.LogDebug(
                "[Diff.Command] command={Command} source={Source} pane={Pane} firstLine={FirstLine} lastLine={LastLine}",
                command, source, pane.ToString(), FirstLine(lines), LastLine(lines));
        }
        else if (subject.Block is { } block)
        {
            logger?.LogDebug("[Diff.Command] command={Command} source={Source} block={Block}", command, source, block + 1);
        }
        else
        {
            logger?.LogDebug("[Diff.Command] command={Command} source={Source}", command, source);
        }
    }

    /// <summary>
    /// A choice from one of the library's menus, written as it is about to run: by its verb, or the id an
    /// entry with no verb carries, and failing both — a host's own entry — by its header; the menu it was
    /// made in, <see cref="MenuName(DiffPaneContext)"/>; and what it acts on, as a command does.
    /// </summary>
    /// <remarks>
    /// A host's entry is named by its header only when it gave the entry no id, so a host whose header
    /// carries text it would not have logged gives the entry an id.
    /// </remarks>
    public static void MenuChoice(ILogger? logger, string? command, string? header, string menu, CommandSubject subject)
    {
        if (command is null)
        {
            logger?.LogDebug("[Diff.Command] header=\"{Header}\" source=menu menu=\"{Menu}\"", header ?? string.Empty, menu);
        }
        else if (subject is { Pane: { } pane, Lines: { } lines })
        {
            logger?.LogDebug(
                "[Diff.Command] command={Command} source=menu menu=\"{Menu}\" pane={Pane} firstLine={FirstLine} lastLine={LastLine}",
                command, menu, pane.ToString(), FirstLine(lines), LastLine(lines));
        }
        else if (subject.Block is { } block)
        {
            logger?.LogDebug("[Diff.Command] command={Command} source=menu menu=\"{Menu}\" block={Block}", command, menu, block + 1);
        }
        else
        {
            logger?.LogDebug("[Diff.Command] command={Command} source=menu menu=\"{Menu}\"", command, menu);
        }
    }

    /// <summary>
    /// Where a navigation left the view, after the line of the act that made it, and written whether or
    /// not the change moved: Next at the last change moves nothing, and a line written only when the
    /// index changed would say nothing there, which reads as a command that never ran. The number is the
    /// one the status strip shows, counted from one.
    /// </summary>
    public static void Landed(ILogger? logger, int index, int count)
    {
        if (index < 0)
        {
            logger?.LogDebug("[Diff.Landed] change=none count={Count}", count);
        }
        else
        {
            logger?.LogDebug("[Diff.Landed] change={Change} count={Count}", index + 1, count);
        }
    }

    /// <summary>
    /// What a command came to, after it ran from a key or a menu: where a navigation landed and which
    /// match a step through the find's matches left current; nothing for a command whose outcome another
    /// line already says or that has none to say. The one place that decides which commands land, so the
    /// two views that run them cannot come to disagree.
    /// </summary>
    public static void CommandRan(ILogger? logger, DiffCommand command, int changeIndex, int changeCount, int matchIndex, int matchCount)
    {
        if (command is DiffCommand.NextChange or DiffCommand.PreviousChange or DiffCommand.GoToChange)
        {
            Landed(logger, changeIndex, changeCount);
        }
        else if (command is DiffCommand.FindNext or DiffCommand.FindPrevious)
        {
            FindLanded(logger, matchIndex, matchCount);
        }
    }

    /// <summary>The match a step through the find's matches left current, as <see cref="Landed"/> is for a change, counted from one.</summary>
    public static void FindLanded(ILogger? logger, int index, int count)
    {
        if (index < 0)
        {
            logger?.LogDebug("[Find.Landed] match=none count={Count}", count);
        }
        else
        {
            logger?.LogDebug("[Find.Landed] match={Match} count={Count}", index + 1, count);
        }
    }

    /// <summary>
    /// A query typed into the find bar, once the typing has rested: its length and never its text, which
    /// may be a piece of the document under comparison.
    /// </summary>
    public static void FindQueryRested(ILogger? logger, int queryLength)
    {
        logger?.LogDebug("[Find.Query] queryLength={QueryLength}", queryLength);
    }

    /// <summary>A toggle of the find bar's, as the options it left: one line for each one the reader switched.</summary>
    public static void FindOptionsChosen(ILogger? logger, FindOptions options)
    {
        logger?.LogDebug(
            "[Find.Options] matchCase={MatchCase} wholeWord={WholeWord} regex={Regex} changedRowsOnly={ChangedRowsOnly} scope={Scope} source=button",
            Flag(options.MatchCase), Flag(options.WholeWord), Flag(options.UseRegex), Flag(options.ChangedRowsOnly), options.Scope.ToString());
    }

    /// <summary>
    /// A copy a pane's copy arrow asked for, as it asked: the block an arrow beside a block sends, or the
    /// lines the selection's arrow sends, read as the request is raised.
    /// </summary>
    public static void PaneCopy(ILogger? logger, DiffSide from, CommandSubject subject)
    {
        string to = (from == DiffSide.Left ? DiffSide.Right : DiffSide.Left).ToString();
        if (subject.Block is { } block)
        {
            logger?.LogDebug("[Pane.Copy] pane={Pane} to={To} block={Block} source=pointer", from.ToString(), to, block + 1);
        }
        else if (subject.Lines is { } lines)
        {
            logger?.LogDebug(
                "[Pane.Copy] pane={Pane} to={To} firstLine={FirstLine} lastLine={LastLine} source=pointer",
                from.ToString(), to, FirstLine(lines), LastLine(lines));
        }
        else
        {
            logger?.LogDebug("[Pane.Copy] pane={Pane} to={To} lines=none source=pointer", from.ToString(), to);
        }
    }

    /// <summary>
    /// A side's edits since its last line, once they rest: the lines they touched and how many line
    /// breaks they added and took away, counted and never kept. A keystroke, a paste, a copy from the
    /// other side and a revert are each a change to the document, so each is written; one the host made
    /// inside <see cref="SideBySideDiffView.BeginHostEdit"/> says so, <c>source=host</c>.
    /// </summary>
    public static void PaneEdited(ILogger? logger, DiffSide side, int firstLine, int lastLine, int linesAdded, int linesRemoved, bool byHost)
    {
        if (byHost)
        {
            logger?.LogDebug(
                "[Pane.Edit] pane={Pane} firstLine={FirstLine} lastLine={LastLine} linesAdded={LinesAdded} linesRemoved={LinesRemoved} source={Source}",
                side.ToString(), firstLine, lastLine, linesAdded, linesRemoved, Host);
            return;
        }

        logger?.LogDebug(
            "[Pane.Edit] pane={Pane} firstLine={FirstLine} lastLine={LastLine} linesAdded={LinesAdded} linesRemoved={LinesRemoved}",
            side.ToString(), firstLine, lastLine, linesAdded, linesRemoved);
    }

    /// <summary>What a save chosen from a menu came to, after the line of the choice.</summary>
    public static void PaneSaved(ILogger? logger, DiffSide side, SaveOutcome outcome)
    {
        logger?.LogDebug("[Pane.Save] pane={Pane} outcome={Outcome}", side.ToString(), outcome.ToString());
    }

    /// <summary>A click on one of the connector's polygons: the block it draws, counted from one.</summary>
    public static void ConnectorClick(ILogger? logger, int blockIndex)
    {
        logger?.LogDebug("[Connector.Click] block={Block}", blockIndex + 1);
    }

    /// <summary>A drag of the splitter, once, where it ended: the share of the panes' width the left pane was left with.</summary>
    public static void ConnectorDrag(ILogger? logger, double splitRatio)
    {
        logger?.LogDebug("[Connector.Drag] split={Split}", splitRatio.ToString("0.###", CultureInfo.InvariantCulture));
    }

    /// <summary>A click on the overview map outside its viewport box: the row it jumped to, counted from one.</summary>
    public static void MapClick(ILogger? logger, int row)
    {
        logger?.LogDebug("[Map.Click] row={Row}", row + 1);
    }

    /// <summary>A drag of the map's viewport box, once, where it ended: the row it last scrolled to, counted from one.</summary>
    public static void MapDrag(ILogger? logger, int row)
    {
        logger?.LogDebug("[Map.Drag] row={Row}", row + 1);
    }

    /// <summary>
    /// The menu a choice was made in, by the surface it opened on and the side that surface belongs to:
    /// <c>left pane</c>, <c>right number margin</c>, <c>left change markers</c>, <c>connector</c>,
    /// <c>right overview map</c> — the map's side being the lane under the pointer, and none over the
    /// marker column between them — <c>unified pane</c>.
    /// </summary>
    internal static string MenuName(DiffPaneContext context)
    {
        string surface = context.Region switch
        {
            DiffPaneRegion.LineNumberMargin => "number margin",
            DiffPaneRegion.ChangeMarkerMargin => "change markers",
            DiffPaneRegion.ConnectorGutter => "connector",
            DiffPaneRegion.OverviewMap => "overview map",
            _ => "pane",
        };
        string? side = context.Side is { } known ? Lower(known) : context.IsUnified ? "unified" : null;
        return side is null ? surface : $"{side} {surface}";
    }

    /// <summary>A header's menu: <c>left header</c> or <c>right header</c>.</summary>
    internal static string MenuName(DiffHeaderContext context) => $"{Lower(context.Side)} header";

    /// <summary>A command's source as a line writes it: the keyboard, through the key map or the find bar's Enter.</summary>
    internal const string Keyboard = "keyboard";

    /// <summary>A command's source: a button of the view's own chrome — the find bar's, the banner's, the strip's.</summary>
    internal const string Button = "button";

    /// <summary>An edit's source, where the host made it inside <see cref="SideBySideDiffView.BeginHostEdit"/>.</summary>
    internal const string Host = "host";

    /// <summary>
    /// What a command acts on, where a line can say: a pane's selected lines, or a block by its index;
    /// <see cref="None"/> for a command that acts on neither.
    /// </summary>
    internal readonly record struct CommandSubject(DiffSide? Pane, LineRange? Lines, int? Block)
    {
        public static CommandSubject None => default;

        public static CommandSubject Selection(DiffSide pane, LineRange lines) => new(pane, lines, null);

        /// <summary>A block; an index below zero, the current change where there is none, is no subject at all.</summary>
        public static CommandSubject OfBlock(int index) => index >= 0 ? new(null, null, index) : default;

        /// <summary>
        /// What a menu's entry for <paramref name="verb"/> acts on: a copy of the selection, the lines the
        /// menu's pane held selected as it opened; a block verb, the block under the pointer, or
        /// <paramref name="currentChange"/> where there is none — the rule the entries themselves follow.
        /// </summary>
        public static CommandSubject OfMenuEntry(DiffPaneContext context, DiffCommand? verb, int currentChange) => verb switch
        {
            DiffCommand.CopyToLeft or DiffCommand.CopyToRight when context.Side is { } side && context.SelectedLines is { } lines
                => Selection(side, lines),
            DiffCommand.CopyBlockToLeft or DiffCommand.CopyBlockToRight or DiffCommand.GoToChange or DiffCommand.SelectBlock
                => OfBlock(context.Block?.Index ?? currentChange),
            _ => None,
        };
    }

    private static string Lower(DiffSide side) => side == DiffSide.Left ? "left" : "right";

    /// <summary>The first line of a range, 1-based as a reader counts them.</summary>
    private static int FirstLine(LineRange range) => range.Start + 1;

    /// <summary>The last line of a range, 1-based; a range of no lines ends where it starts.</summary>
    private static int LastLine(LineRange range) => range.Start + Math.Max(range.Count, 1);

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
