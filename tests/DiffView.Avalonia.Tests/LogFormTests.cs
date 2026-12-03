using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Avalonia.Input;
using Bennewitz.Ninja.DiffView.Core;
using Bennewitz.Ninja.DiffView.Tests.Composite;
using Serilog.Extensions.Logging;
using MelLogger = Microsoft.Extensions.Logging.ILogger;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// Plan 00037's decision 2, held over every project under <c>src</c>: a template handed to a log call is a
/// tag, <c>[Area.Kind]</c>, then <c>key=value</c> pairs and nothing else; free text is quoted by the
/// template, <c>path="{Path}"</c>; no hole carries <c>:l</c> or any other format; and a warning or an error
/// says why in <c>reason=</c>.
/// </summary>
/// <remarks>
/// <para>
/// The reading is textual. A call is <c>.LogDebug(</c> or a sibling, <c>Microsoft.Extensions.Logging</c>'s,
/// or <c>Log.Debug(</c> or a sibling, Serilog's; its template is the string literal that is its first
/// argument, or its second where the first is the exception. Every call found must yield a constant
/// template, so a call the reading cannot follow fails rather than passing unread.
/// </para>
/// <para>
/// ⚠ It cannot see a call made any other way, <c>ILogger.Log(level, …)</c> or a template held in a
/// variable, nor whether a hole is handed an enum, which a family sink writes quoted. For the library, the
/// third test here writes every line it can through both formatters and compares them; the demo's and
/// AgentBaseline's lines only a Serilog sink renders, and <c>DemoActionLogTests</c> and AgentBaseline's
/// <c>ReviewLogTests</c> read what those sinks write. The family's
/// CodeQuality rule, Templates' plan 00014's decision 7, reads the syntax and the types; once DiffView takes
/// the release that brings it, the textual reading has nothing left to say.
/// </para>
/// </remarks>
public sealed partial class LogFormTests
{
    private const string NotTheForm = "not a tag and key=value pairs";
    private const string NotConstant = "no constant template the reading can follow";
    private const string Built = "a template built at the call rather than written";

    [Fact]
    public void Every_template_a_project_under_src_hands_a_log_call_is_in_the_familys_form()
    {
        string src = RepoPaths.Source("src");
        List<Found> found = [.. SourceFiles(src).SelectMany(file => Read(Path.GetRelativePath(src, file), File.ReadAllText(file)))];

        // A reading that finds nothing passes, so each project that writes lines must be read.
        Assert.Contains(found, f => f.File.StartsWith("DiffView.Avalonia", StringComparison.Ordinal) && f.Template is not null);
        Assert.Contains(found, f => f.File.StartsWith("DiffView.Demo", StringComparison.Ordinal) && f.Template is not null);
        Assert.Contains(found, f => f.File.StartsWith("AgentBaseline", StringComparison.Ordinal) && f.Template is not null);

        string[] faults = [.. found.SelectMany(f => Faults(f).Select(fault => $"{f.File}:{f.Line}: {fault}"))];
        Assert.True(faults.Length == 0, "Templates not in the family's form:\n" + string.Join("\n", faults));
    }

    [Fact]
    public void The_reading_refuses_each_way_a_template_can_leave_the_form()
    {
        const string source = """
            logger?.LogDebug("[Pane.Click] pane={Pane} at={At}", pane, at);
            Log.Error(ex, "[App.Unhandled] origin=Main reason=\"a fatal error\"");
            Log.Information("Opened {Path}", path);
            logger?.LogInformation("[Pane] pane={Pane}", pane);
            logger?.LogDebug("[Pane.Click] Pane={Pane}", pane);
            logger?.LogDebug("[Pane.Click] pane=\"{Pane:l}\"", pane);
            logger?.LogDebug("[Pane.Click] pane={Pane} pane={Other}", pane, other);
            logger?.LogWarning("[Keys.Conflict] gesture={Gesture}", gesture);
            Log.Information($"[App.Start] app={name}");
            Log.Information("[App.Start] " + rest);
            """;

        Assert.Equal(
            [
                (1, null),
                (2, null),
                (3, NotTheForm),
                (4, NotTheForm),
                (5, NotTheForm),
                (6, "a hole that is not a bare name, {Pane:l}"),
                (7, "a key written twice, pane"),
                (8, "a Warning that does not say why in reason="),
                (9, NotConstant),
                (10, Built),
            ],
            Read("Fixture.cs", source).Select(f => (f.Line, Faults(f).FirstOrDefault())));
    }

    /// <summary>
    /// Every line the library can write reads the same in a family sink as under
    /// <c>Microsoft.Extensions.Logging</c>'s own formatter, which the library's other tests read through. An
    /// enum handed to a hole as itself is quoted in the first and bare in the second, and a flag is
    /// <c>true</c> in the first and <c>True</c> in the second, so only strings and numbers may reach a hole.
    /// </summary>
    [Fact]
    public void Every_line_the_library_writes_reads_the_same_in_a_family_sink_as_under_Microsoft_Extensions_Logging()
    {
        CapturingLoggerFactory direct = new();
        FamilySink.Capture sink = new();
        using Serilog.Core.Logger serilog = new Serilog.LoggerConfiguration().MinimumLevel.Verbose().WriteTo.Sink(sink).CreateLogger();
        using SerilogLoggerFactory family = new(serilog);
        MelLogger plain = direct.CreateLogger(DiffViewLogCategories.Build);
        MelLogger bridged = family.CreateLogger(DiffViewLogCategories.Build);

        List<string> called = [];
        foreach ((string method, Action<MelLogger> write) in EveryLibraryLine())
        {
            called.Add(method);
            write(plain);
            write(bridged);
        }

        // Each method of the one place the library formats a line is called, so a method added later is read too.
        Assert.Equal(
            typeof(DiffViewLog).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(m => m.Name).Distinct().Order(StringComparer.Ordinal),
            called.Distinct().Order(StringComparer.Ordinal));
        Assert.Equal(direct.Records.Select(r => r.Message), sink.Events().Select(FamilySink.Render));
    }

    /// <summary>Each line <see cref="DiffViewLog"/> can write, by the method that writes it, every branch of each.</summary>
    private static IEnumerable<(string Method, Action<MelLogger> Write)> EveryLibraryLine()
    {
        TextInfo info = TextProbe.Probe(new PaneSource("one\ntwo\n"));
        DiffDiagnostics diagnostics = new()
        {
            BuildTime = TimeSpan.FromMilliseconds(12.25),
            RowCount = 4,
            BlockCount = 1,
            Inserted = 1,
            Deleted = 0,
            Modified = 1,
            Similarity = 0.75,
            Aligned = true,
            LeftInfo = info,
            RightInfo = info,
        };
        FindResult result = new([], LeftCount: 2, RightCount: 1, Truncated: false, Error: null);
        RenderFaultEventArgs fault = new("DiffLineBackgroundRenderer", 12, new InvalidOperationException("drawing failed"), "csharp");
        DiffViewLog.LogPosition text = new(File: null, Line: 3, Column: 4);
        DiffViewLog.LogPosition beside = new(File: null, Line: 9, Column: null);
        DiffViewLog.LogPosition left = new(DiffSide.Left, Line: 9, Column: 1);
        DiffViewLog.LogPosition right = new(DiffSide.Right, Line: 11, Column: 5);

        yield return (nameof(DiffViewLog.StateChanged), l => DiffViewLog.StateChanged(l, DiffViewState.Empty, DiffViewState.Building, null));
        yield return (nameof(DiffViewLog.StateChanged), l => DiffViewLog.StateChanged(l, DiffViewState.Ready, DiffViewState.Degraded, "a renderer failed"));
        yield return (nameof(DiffViewLog.SourceAssigned), l => DiffViewLog.SourceAssigned(l, DiffSide.Left, null));
        yield return (nameof(DiffViewLog.SourceAssigned), l => DiffViewLog.SourceAssigned(l, DiffSide.Right, new PaneSource("one\ntwo\n") { Path = "work/a b.cs" }));
        yield return (nameof(DiffViewLog.BuildStarted), l => DiffViewLog.BuildStarted(l, 1, new DiffOptions { IgnoreCase = true }));
        yield return (nameof(DiffViewLog.BuildCompleted), l => DiffViewLog.BuildCompleted(l, 1, diagnostics, 0));
        yield return (nameof(DiffViewLog.BuildWarning), l => DiffViewLog.BuildWarning(l, new DiffWarning(DiffWarningCode.MixedLineEndings, "The left side mixes line endings.")));
        yield return (nameof(DiffViewLog.BuildFailed), l => DiffViewLog.BuildFailed(l, 2, new DiffBuildException(DiffBuildErrorCode.BinaryInput, "The left side is binary.")));
        yield return (nameof(DiffViewLog.BuildCancelled), l => DiffViewLog.BuildCancelled(l, 3));
        yield return (nameof(DiffViewLog.BuildSuperseded), l => DiffViewLog.BuildSuperseded(l, 3, 4));
        yield return (nameof(DiffViewLog.FindStarted), l => DiffViewLog.FindStarted(l, 1, 7, new FindOptions { MatchCase = true }));
        yield return (nameof(DiffViewLog.FindCompleted), l => DiffViewLog.FindCompleted(l, 1, result, TimeSpan.FromMilliseconds(0.5)));
        yield return (nameof(DiffViewLog.FindFailed), l => DiffViewLog.FindFailed(l, 2, null));
        yield return (nameof(DiffViewLog.FindFailed), l => DiffViewLog.FindFailed(l, 2, new RegexMatchTimeoutException()));
        yield return (nameof(DiffViewLog.FindCancelled), l => DiffViewLog.FindCancelled(l, 3));
        yield return (nameof(DiffViewLog.FindSuperseded), l => DiffViewLog.FindSuperseded(l, 3, 4));
        yield return (nameof(DiffViewLog.SyntaxInstalled), l => DiffViewLog.SyntaxInstalled(l, DiffSide.Left, "csharp"));
        yield return (nameof(DiffViewLog.SyntaxUnavailable), l => DiffViewLog.SyntaxUnavailable(l, null, ".txt"));
        yield return (nameof(DiffViewLog.KeyGestureConflict), l => DiffViewLog.KeyGestureConflict(l, "F7", nameof(DiffCommand.NextChange), nameof(DiffCommand.PreviousChange)));
        yield return (nameof(DiffViewLog.KeyCommandUnsupported), l => DiffViewLog.KeyCommandUnsupported(l, nameof(DiffCommand.SwitchPane), "F6"));
        yield return (nameof(DiffViewLog.RenderFault), l => DiffViewLog.RenderFault(l, DiffSide.Right, fault));
        yield return (nameof(DiffViewLog.WordWrapRefused), l => DiffViewLog.WordWrapRefused(l, null));
        yield return (nameof(DiffViewLog.PaneClick), l => DiffViewLog.PaneClick(l, DiffSide.Left, MouseButton.Left, DiffPaneRegion.Text, onPadding: false, text));
        yield return (nameof(DiffViewLog.PaneClick), l => DiffViewLog.PaneClick(l, DiffSide.Left, MouseButton.Right, DiffPaneRegion.Text, onPadding: true, beside));
        yield return (nameof(DiffViewLog.PaneClick), l => DiffViewLog.PaneClick(l, null, MouseButton.Left, DiffPaneRegion.LineNumberMargin, onPadding: false, left));
        yield return (nameof(DiffViewLog.PaneSelection), l => DiffViewLog.PaneSelection(l, DiffSide.Left, text, beside, 23));
        yield return (nameof(DiffViewLog.PaneSelection), l => DiffViewLog.PaneSelection(l, null, left, right, 42));
        yield return (nameof(DiffViewLog.FoldOpened), l => DiffViewLog.FoldOpened(l, 11, 9));

        // Plan 00037 step 4's acts, every branch of each.
        DiffViewLog.CommandSubject selected = DiffViewLog.CommandSubject.Selection(DiffSide.Left, new LineRange(8, 3));
        DiffViewLog.CommandSubject block = DiffViewLog.CommandSubject.OfBlock(2);
        DiffViewLog.CommandSubject none = DiffViewLog.CommandSubject.None;
        yield return (nameof(DiffViewLog.Command), l => DiffViewLog.Command(l, nameof(DiffCommand.CopyToRight), DiffViewLog.Keyboard, selected));
        yield return (nameof(DiffViewLog.Command), l => DiffViewLog.Command(l, nameof(DiffCommand.CopyBlockToLeft), DiffViewLog.Keyboard, block));
        yield return (nameof(DiffViewLog.Command), l => DiffViewLog.Command(l, "Retry", DiffViewLog.Button, none));
        yield return (nameof(DiffViewLog.MenuChoice), l => DiffViewLog.MenuChoice(l, null, "A host's entry", "left pane", none));
        yield return (nameof(DiffViewLog.MenuChoice), l => DiffViewLog.MenuChoice(l, nameof(DiffCommand.CopyToRight), null, "left pane", selected));
        yield return (nameof(DiffViewLog.MenuChoice), l => DiffViewLog.MenuChoice(l, nameof(DiffCommand.GoToChange), null, "connector", block));
        yield return (nameof(DiffViewLog.MenuChoice), l => DiffViewLog.MenuChoice(l, "Save", null, "left header", none));
        yield return (nameof(DiffViewLog.CommandRan), l => DiffViewLog.CommandRan(l, DiffCommand.PreviousChange, 1, 4, -1, 0));
        yield return (nameof(DiffViewLog.CommandRan), l => DiffViewLog.CommandRan(l, DiffCommand.FindPrevious, 1, 4, 2, 7));
        yield return (nameof(DiffViewLog.CommandRan), l => DiffViewLog.CommandRan(l, DiffCommand.SwitchPane, 1, 4, 2, 7));
        yield return (nameof(DiffViewLog.Landed), l => DiffViewLog.Landed(l, -1, 4));
        yield return (nameof(DiffViewLog.Landed), l => DiffViewLog.Landed(l, 3, 4));
        yield return (nameof(DiffViewLog.FindLanded), l => DiffViewLog.FindLanded(l, -1, 0));
        yield return (nameof(DiffViewLog.FindLanded), l => DiffViewLog.FindLanded(l, 6, 7));
        yield return (nameof(DiffViewLog.FindQueryRested), l => DiffViewLog.FindQueryRested(l, 4));
        yield return (nameof(DiffViewLog.FindOptionsChosen), l => DiffViewLog.FindOptionsChosen(l, new FindOptions { MatchCase = true, Scope = FindScope.Left }));
        yield return (nameof(DiffViewLog.PaneCopy), l => DiffViewLog.PaneCopy(l, DiffSide.Left, block));
        yield return (nameof(DiffViewLog.PaneCopy), l => DiffViewLog.PaneCopy(l, DiffSide.Right, selected));
        yield return (nameof(DiffViewLog.PaneCopy), l => DiffViewLog.PaneCopy(l, DiffSide.Left, none));
        yield return (nameof(DiffViewLog.PaneEdited), l => DiffViewLog.PaneEdited(l, DiffSide.Left, 3, 5, 1, 0, byHost: false));
        yield return (nameof(DiffViewLog.PaneEdited), l => DiffViewLog.PaneEdited(l, DiffSide.Left, 3, 5, 1, 0, byHost: true));
        yield return (nameof(DiffViewLog.PaneSaved), l => DiffViewLog.PaneSaved(l, DiffSide.Right, SaveOutcome.ChangedOnDisk));
        yield return (nameof(DiffViewLog.ConnectorClick), l => DiffViewLog.ConnectorClick(l, 2));
        yield return (nameof(DiffViewLog.ConnectorDrag), l => DiffViewLog.ConnectorDrag(l, 0.625));
        yield return (nameof(DiffViewLog.MapClick), l => DiffViewLog.MapClick(l, 11));
        yield return (nameof(DiffViewLog.MapDrag), l => DiffViewLog.MapDrag(l, 40));
    }

    /// <summary>What the reading found at one call: its template, or why it could not read one.</summary>
    private sealed record Found(string File, int Line, string Level, string? Template, string? Problem);

    /// <summary>Every <c>.cs</c> file under <paramref name="directory"/>, build output pruned on the way down.</summary>
    private static IEnumerable<string> SourceFiles(string directory)
    {
        foreach (string file in Directory.EnumerateFiles(directory, "*.cs"))
        {
            yield return file;
        }

        foreach (string child in Directory.EnumerateDirectories(directory))
        {
            if (Path.GetFileName(child) is "bin" or "obj")
            {
                continue;
            }

            foreach (string file in SourceFiles(child))
            {
                yield return file;
            }
        }
    }

    /// <summary>Every log call in <paramref name="text"/>, with its template or why none could be read.</summary>
    private static IEnumerable<Found> Read(string file, string text)
    {
        foreach (Match call in CallPattern().Matches(text))
        {
            int line = 1 + text.AsSpan(0, call.Index).Count('\n');
            string level = call.Groups["level"].Value;
            int at = SkipSpace(text, call.Index + call.Length);
            if (at < text.Length && text[at] != '"')
            {
                // The first argument is the exception, so the template is the second, if there is one.
                int comma = EndOfArgument(text, at);
                if (comma < 0)
                {
                    yield return new Found(file, line, level, null, NotConstant);
                    continue;
                }

                at = SkipSpace(text, comma + 1);
            }

            if (at >= text.Length || text[at] != '"' || text.AsSpan(at).StartsWith("\"\"\"", StringComparison.Ordinal))
            {
                yield return new Found(file, line, level, null, NotConstant);
                continue;
            }

            (string? template, int end) = Literal(text, at);
            int after = SkipSpace(text, end + 1);
            if (template is null)
            {
                yield return new Found(file, line, level, null, NotConstant);
            }
            else if (after >= text.Length || text[after] is not (',' or ')'))
            {
                yield return new Found(file, line, level, null, Built);
            }
            else
            {
                yield return new Found(file, line, level, template, null);
            }
        }
    }

    /// <summary>What is wrong with what the reading found, the holes first, then the form, then the keys.</summary>
    private static IEnumerable<string> Faults(Found found)
    {
        if (found.Template is not { } template)
        {
            yield return found.Problem ?? NotConstant;
            yield break;
        }

        foreach (Match hole in HolePattern().Matches(template))
        {
            if (!HoleNamePattern().IsMatch(hole.Groups[1].Value))
            {
                yield return $"a hole that is not a bare name, {hole.Value}";
            }
        }

        Match form = FormPattern().Match(template);
        if (!form.Success)
        {
            yield return NotTheForm;
            yield break;
        }

        string[] keys = [.. form.Groups["key"].Captures.Select(c => c.Value)];
        foreach (string twice in keys.GroupBy(k => k, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key))
        {
            yield return $"a key written twice, {twice}";
        }

        if (found.Level is "Warning" or "Error" or "Critical" or "Fatal" && !keys.Contains("reason", StringComparer.Ordinal))
        {
            yield return $"a {found.Level} that does not say why in reason=";
        }
    }

    private static int SkipSpace(string text, int at)
    {
        while (at < text.Length && char.IsWhiteSpace(text[at]))
        {
            at++;
        }

        return at;
    }

    /// <summary>The comma that ends the argument starting at <paramref name="at"/>, or -1 where the call ends first.</summary>
    private static int EndOfArgument(string text, int at)
    {
        int depth = 0;
        for (int i = at; i < text.Length; i++)
        {
            switch (text[i])
            {
                case '"':
                    i = Literal(text, i).End;
                    break;
                case '\'':
                    i = text.IndexOf('\'', i + (text[i + 1] == '\\' ? 3 : 2));
                    break;
                case '(' or '[' or '{':
                    depth++;
                    break;
                case ')' or ']' or '}':
                    if (depth == 0)
                    {
                        return -1;
                    }

                    depth--;
                    break;
                case ',' when depth == 0:
                    return i;
            }

            if (i < 0)
            {
                return -1;
            }
        }

        return -1;
    }

    /// <summary>
    /// The regular string literal whose opening quote is at <paramref name="at"/>, unescaped, and the index of
    /// its closing quote; no value where a line or the text ends first.
    /// </summary>
    private static (string? Value, int End) Literal(string text, int at)
    {
        StringBuilder value = new();
        for (int i = at + 1; i < text.Length; i++)
        {
            switch (text[i])
            {
                case '"':
                    return (value.ToString(), i);
                case '\\' when i + 1 < text.Length:
                    i++;
                    value.Append(text[i] switch
                    {
                        'n' => '\n',
                        't' => '\t',
                        char other => other,
                    });
                    break;
                case '\n':
                    return (null, i);
                default:
                    value.Append(text[i]);
                    break;
            }
        }

        return (null, text.Length);
    }

    [GeneratedRegex(@"(?:\.Log(?<level>Trace|Debug|Information|Warning|Error|Critical)|\bLog\.(?<level>Verbose|Debug|Information|Warning|Error|Fatal))\s*\(")]
    private static partial Regex CallPattern();

    [GeneratedRegex(@"^\[[A-Z][A-Za-z0-9]*\.[A-Z][A-Za-z0-9]*\](?: (?<key>[a-z][A-Za-z0-9]*)=(?:""[^""]*""|\{[A-Z][A-Za-z0-9]*\}|[^ ""{}]+))*$")]
    private static partial Regex FormPattern();

    [GeneratedRegex(@"\{([^{}]*)\}")]
    private static partial Regex HolePattern();

    [GeneratedRegex(@"^[A-Z][A-Za-z0-9]*$")]
    private static partial Regex HoleNamePattern();
}
