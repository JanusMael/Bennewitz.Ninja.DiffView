using System.Globalization;
using System.Reflection;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Bennewitz.Ninja.AppServices.Abstractions;
using Bennewitz.Ninja.AppServices.AvaloniaUI;
using Bennewitz.Ninja.DiffView;
using Bennewitz.Ninja.DiffView.Tests;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using AvaloniaDiagnosticsOptions = Bennewitz.Ninja.LayeredEditors.Avalonia.Diagnostics.AvaloniaDiagnosticsOptions;
using BucketedRollingFileSink = Bennewitz.Ninja.LayeredEditors.Avalonia.Diagnostics.Logging.BucketedRollingFileSink;
using MelLogger = Microsoft.Extensions.Logging.ILogger;
using MelLogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace Bennewitz.Ninja.AgentBaseline.Tests;

/// <summary>
/// Plan 00037 step 3: AgentBaseline logs its review through the demo's pipeline under its own name — decision 8's
/// lines, one for each move, verb, save and theme switch and none for a caret's move, the start-up's corpus and what
/// it left out, and its panes' acts in the same log — and never the text under review, decision 9.
/// </summary>
/// <remarks>
/// Every line is read as a family sink writes it, <see cref="FamilySink.Render"/>, so an enum handed to a hole as
/// itself shows quoted and fails here as it would in the tool's own file. The window is driven as its other tests
/// drive it: a caret put where a click in the text would put it, a button clicked through its peer, F8 pressed in a
/// pane.
/// </remarks>
public sealed class ReviewLogTests
{
    /// <summary>In every body of every fixture document here, and in nothing a line may carry.</summary>
    private const string Sentinel = "SENTINEL_7f3a91";

    /// <summary>What a test types into the baseline: a sentinel of its own, so that its landing can be asserted.</summary>
    private const string Typed = "TYPED_4b2e60";

    /// <summary>The seed: One's body at line 5 and Two's at 9.</summary>
    private static readonly string Seed = Doc("# Rules", "", "## One", "", $"Alpha {Sentinel}.", "", "## Two", "", $"Beta {Sentinel}.", "");

    /// <summary>Machine 1: One and Two in versions of its own, and Three new, its body at line 13.</summary>
    private static readonly string Machine1 = Doc(
        "# Rules", "", "## One", "", $"Alpha {Sentinel}, as machine 1 has it.", "", "## Two", "", $"Beta {Sentinel}, as machine 1 has it.", "", "## Three", "", $"Gamma {Sentinel}.", "");

    /// <summary>Machine 2: One in a version of its own.</summary>
    private static readonly string Machine2 = Doc("# Rules", "", "## One", "", $"Alpha {Sentinel}, as machine 2 has it.", "", "## Two", "", $"Beta {Sentinel}.", "");

    private static string Doc(params string[] lines) => string.Join("\n", lines);

    private static ReviewQueue QueueOf(FixtureTree tree, string seed, params string[] candidates)
    {
        List<CorpusEntry> entries = [Entry(tree.Write("Seed/AGENTS.md", seed), "seed")];
        for (int i = 0; i < candidates.Length; i++)
        {
            entries.Add(Entry(tree.Write($"Machine{i + 1}/AGENTS.md", candidates[i]), $"machine {i + 1}"));
        }

        Corpus corpus = Corpus.Gather(CorpusRequest.Create(entries, seed: "seed", order: CorpusOrder.Listed));
        return corpus.Queue(cancellationToken: TestContext.Current.CancellationToken);
    }

    private static CorpusEntry Entry(string path, string label) =>
        new(path, label, new CandidateTarget(Path.GetFileName(path), null));

    /// <summary>Clicks <paramref name="button"/> through its automation peer, as <c>ReviewWindowTests</c> does.</summary>
    private static void Click(Button button)
    {
        ((IInvokeProvider)ControlAutomationPeer.CreatePeerForElement(button)).Invoke();
        ReviewHost.Layout();
    }

    private static void PressF8(ReviewHost host, RawInputModifiers modifiers = RawInputModifiers.None) =>
        host.Press(host.Right, Key.F8, modifiers, PhysicalKey.F8);

    /// <summary>Ctrl+N or Ctrl+P in <paramref name="pane"/>, as <c>SectionWalkTests</c> presses them.</summary>
    private static void Chord(ReviewHost host, DiffPanePresenter pane, Key key) =>
        host.Press(pane, key, RawInputModifiers.Control, key == Key.N ? PhysicalKey.N : PhysicalKey.P);

    /// <summary>
    /// The review the line tests share, over the seed and machines 1 and 2: a take, a leave, a deferral and a drop on
    /// machine 1, F8 to machine 2 and again at the end, the previous button back, then a save with no file chosen and
    /// one to <paramref name="saved"/>. Each caret is put before its verb, and a caret's move is not an act.
    /// </summary>
    private static async Task DriveAsync(ReviewHost host, ReviewWindow window, string saved)
    {
        ReviewHost.PutCaret(host.Right, 5);
        Click(window.TakeButton);
        ReviewHost.PutCaret(host.Right, 9);
        Click(window.LeaveButton);
        ReviewHost.PutCaret(host.Right, 13);
        Click(window.DeferButton);
        ReviewHost.PutCaret(host.Left, 9);
        Click(window.DropButton);

        await host.AwaitBuildAsync(() => PressF8(host));
        PressF8(host);
        await host.AwaitBuildAsync(() => Click(window.PreviousButton));

        window.ChooseSavePath = () => Task.FromResult<string?>(null);
        Click(window.SaveButton);
        window.ChooseSavePath = () => Task.FromResult<string?>(saved);
        Click(window.SaveButton);
    }

    [AvaloniaFact]
    public async Task A_scripted_review_writes_one_line_per_move_verb_save_and_theme_switch_and_none_for_a_caret_move()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();
        ReviewQueue queue = QueueOf(tree, Seed, Machine1, Machine2);
        string saved = Path.Combine(tree.MakeDirectory("Baseline"), "AGENTS.md");
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));
        using AvaloniaThemeService theme = new(Application.Current!, ThemeMode.System);
        window.ThemeButton.Service = theme;

        // ⭐ A caret's move is not an act, in either pane: nothing at all is written for it.
        int before = log.Lines().Count;
        ReviewHost.PutCaret(host.Right, 9);
        ReviewHost.PutCaret(host.Left, 5);
        ReviewHost.PutCaret(host.Right, 13);
        Assert.Equal(before, log.Lines().Count);

        await DriveAsync(host, window, saved);
        Click(window.ThemeButton);

        // The theme's line is AppServices', written as the button switches it, and the one line the switch has.
        int one = queue.Items[0].Changes;
        int two = queue.Items[1].Changes;
        Assert.Equal(
            [
                "[Review.Take] section=\"One\" candidate=\"machine 1\" outcome=replaced source=button",
                "[Review.Leave] section=\"Two\" candidate=\"machine 1\" outcome=left source=button",
                "[Review.Defer] section=\"Three\" candidate=\"machine 1\" outcome=deferred source=button",
                "[Review.Drop] section=\"Two\" outcome=dropped source=button",
                $"[Review.Move] direction=next outcome=moved candidate=\"machine 2\" position=2 count=2 changes={two} source=keyboard",
                $"[Review.Move] direction=next outcome=atEnd candidate=\"machine 2\" position=2 count=2 changes={two} source=keyboard",
                $"[Review.Move] direction=previous outcome=moved candidate=\"machine 1\" position=1 count=2 changes={one} source=button",
                "[Review.Save] outcome=cancelled source=button",
                $"[Review.Save] outcome=saved path=\"{Path.GetFullPath(saved)}\" staleAccepted=0 source=button",
                "[Theme.Toggle] from=System to=Dark",
            ],
            log.Lines().Where(l => l.StartsWith("[Review.", StringComparison.Ordinal) || l.StartsWith("[Theme.", StringComparison.Ordinal)));
    }

    [AvaloniaFact]
    public async Task A_press_of_the_section_walk_writes_where_it_went_and_what_made_it()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();

        // Machine 2 holds the seed's One as the seed has it and no Two, so the one section of it that differs is the
        // baseline's alone, in the left pane.
        string lacksTwo = Doc("# Rules", "", "## One", "", $"Alpha {Sentinel}.", "");
        ReviewQueue queue = QueueOf(tree, Seed, Machine1, lacksTwo);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        // Machine 1's One, Two and Three each differ, and the right has all three: the button, both chords, then the
        // button again past the last, where the walk comes round.
        Click(window.NextSectionButton);
        Chord(host, host.Right, Key.N);
        Chord(host, host.Right, Key.N);
        Click(window.NextSectionButton);

        // Back from the first, with the walk told not to come round.
        window.WrapSectionWalk = false;
        Chord(host, host.Right, Key.P);

        await host.AwaitBuildAsync(() => PressF8(host));
        Click(window.NextSectionButton);

        Assert.Equal(
            [
                "[Review.Walk] direction=next outcome=found section=\"One\" pane=Right candidate=\"machine 1\" source=button",
                "[Review.Walk] direction=next outcome=found section=\"Two\" pane=Right candidate=\"machine 1\" source=keyboard",
                "[Review.Walk] direction=next outcome=found section=\"Three\" pane=Right candidate=\"machine 1\" source=keyboard",
                "[Review.Walk] direction=next outcome=cameRound section=\"One\" pane=Right candidate=\"machine 1\" source=button",
                "[Review.Walk] direction=previous outcome=atEnd candidate=\"machine 1\" source=keyboard",
                "[Review.Walk] direction=next outcome=found section=\"Two\" pane=Left candidate=\"machine 2\" source=button",
            ],
            log.Lines("[Review.Walk]"));
    }

    [AvaloniaFact]
    public async Task No_line_carries_the_text_under_review()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();
        ReviewQueue queue = QueueOf(tree, Seed, Machine1, Machine2);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        // Typed into the baseline too, at its end: the library writes the edit as lines and counts, never as the text.
        host.Type(host.Left, host.Left.Document.TextLength, Typed);
        Assert.Contains(Typed, host.Left.Document.Text, StringComparison.Ordinal);
        await DriveAsync(host, window, Path.Combine(tree.MakeDirectory("Baseline"), "AGENTS.md"));

        // And a press of the section walk, whose line names a section by its heading path alone.
        Click(window.NextSectionButton);

        // A reading that finds nothing wrong passes when it reads nothing, so the review must have written its lines.
        Assert.Contains(log.Lines(), l => l.StartsWith("[Review.Take] ", StringComparison.Ordinal));
        Assert.Contains(log.Lines(), l => l.StartsWith("[Review.Save] outcome=saved ", StringComparison.Ordinal));
        Assert.Contains(log.Lines(), l => l.StartsWith("[Review.Walk] ", StringComparison.Ordinal));
        Assert.Contains(log.Lines(), l => l.StartsWith("[Pane.Edit] ", StringComparison.Ordinal));
        Assert.DoesNotContain(log.Events(), e => Everything(e).Contains(Sentinel, StringComparison.Ordinal));
        Assert.DoesNotContain(log.Events(), e => Everything(e).Contains(Typed, StringComparison.Ordinal));
    }

    [AvaloniaFact]
    public async Task A_take_and_a_drop_write_their_edits_as_the_hosts_and_typing_stays_the_readers()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();
        ReviewQueue queue = QueueOf(tree, Seed, Machine1);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        // Machine 1's One taken over the seed's, the baseline's Two dropped, then a word typed at the baseline's end.
        ReviewHost.PutCaret(host.Right, 5);
        Click(window.TakeButton);
        ReviewHost.PutCaret(host.Left, 9);
        Click(window.DropButton);
        host.Type(host.Left, host.Left.Document.TextLength, Typed);

        // The rests come due, and with them the re-diff the edits armed.
        await host.AwaitBuildAsync(() => host.Time.Advance(TimeSpan.FromSeconds(1)));

        Assert.Equal(
            [
                "[Pane.Edit] pane=Left firstLine=3 lastLine=5 linesAdded=2 linesRemoved=2 source=host",
                "[Pane.Edit] pane=Left firstLine=6 lastLine=6 linesAdded=0 linesRemoved=4 source=host",
                "[Pane.Edit] pane=Left firstLine=6 lastLine=6 linesAdded=0 linesRemoved=0",
            ],
            log.Lines("[Pane.Edit]"));
    }

    [AvaloniaFact]
    public async Task A_verb_in_no_section_says_so_and_a_refused_one_says_why()
    {
        // The seed holds two Ones, so a take or a drop at One cannot tell which; and a line above its title, in no section.
        const string seed = "Read this first.\n\n# Rules\n\n## One\n\nAlpha.\n\n## One\n\nAgain.\n";
        const string machine = "Read this first.\n\n# Rules\n\n## One\n\nAlpha, reworded.\n";
        using FixtureTree tree = new();
        using CapturedLog log = new();
        ReviewQueue queue = QueueOf(tree, seed, machine);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        ReviewHost.PutCaret(host.Right, 1);
        Click(window.TakeButton);
        Click(window.LeaveButton);
        Click(window.DeferButton);
        ReviewHost.PutCaret(host.Left, 1);
        Click(window.DropButton);

        ReviewHost.PutCaret(host.Right, 7);
        Click(window.TakeButton);
        ReviewHost.PutCaret(host.Left, 7);
        Click(window.DropButton);
        ReviewHost.PutCaret(host.Right, 6);
        Click(window.LeaveButton);
        Click(window.DeferButton);

        Assert.Equal(
            [
                "[Review.Take] outcome=noSection source=button",
                "[Review.Leave] outcome=noSection source=button",
                "[Review.Defer] outcome=noSection source=button",
                "[Review.Drop] outcome=noSection source=button",
                "[Review.Take] section=\"One\" candidate=\"machine 1\" outcome=refused source=button reason=\"the accumulator holds 2 sections at \"One\", so a take cannot tell which of them to replace — make their headings differ by hand first\"",
                "[Review.Drop] section=\"One\" outcome=refused source=button reason=\"the accumulator holds 2 sections at \"One\", so a drop cannot tell which of them to remove — make their headings differ by hand first\"",
                "[Review.Leave] section=\"One\" candidate=\"machine 1\" outcome=left source=button",
                "[Review.Defer] section=\"One\" candidate=\"machine 1\" outcome=refused source=button reason=\"this version of \"One\" is already left, and putting it off would leave that decision standing where nobody can see it — decide it again instead\"",
            ],
            log.Lines("[Review."));
    }

    [AvaloniaFact]
    public async Task A_verb_whose_pane_holds_no_marked_section_writes_what_is_marked_and_where()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();
        ReviewQueue queue = QueueOf(tree, Seed, Machine1);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        // Nothing is marked as the review opens; then the right's One is, and then the left's Two.
        Click(window.DropButton);
        ReviewHost.PutCaret(host.Right, 5);
        Click(window.DropButton);
        ReviewHost.PutCaret(host.Left, 9);
        Click(window.TakeButton);
        Click(window.LeaveButton);
        Click(window.DeferButton);

        Assert.Equal(
            [
                "[Review.Drop] outcome=notMarked marked=\"\" pane=none source=button",
                "[Review.Drop] outcome=notMarked marked=\"One\" pane=Right source=button",
                "[Review.Take] outcome=notMarked marked=\"Two\" pane=Left source=button",
                "[Review.Leave] outcome=notMarked marked=\"Two\" pane=Left source=button",
                "[Review.Defer] outcome=notMarked marked=\"Two\" pane=Left source=button",
            ],
            log.Lines("[Review."));
    }

    [AvaloniaFact]
    public async Task A_save_over_stale_candidates_writes_its_warning_and_then_the_save_that_accepted_it()
    {
        // As SaveTests has it: machine 3's One and Two taken over the two machines before it, so machine 1 is stale at
        // both and machine 2, which has no Two, at One alone.
        string machine1 = Doc("# Rules", "", "## One", "", "Alpha, as machine 1 has it.", "", "## Two", "", "Beta, as machine 1 has it.", "");
        string machine2 = Doc("# Rules", "", "## One", "", "Alpha, as machine 2 has it.", "");
        string machine3 = Doc("# Rules", "", "## One", "", "Alpha, as machine 3 has it.", "", "## Two", "", "Beta, as machine 3 has it.", "");
        using FixtureTree tree = new();
        using CapturedLog log = new();
        ReviewQueue queue = QueueOf(tree, Doc("# Rules", "", "## One", "", "Alpha.", "", "## Two", "", "Beta.", ""), machine1, machine2, machine3);
        string saved = Path.Combine(tree.MakeDirectory("Baseline"), "AGENTS.md");
        ReviewWindow window = new() { ChooseSavePath = () => Task.FromResult<string?>(saved) };
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));
        await host.AwaitBuildAsync(() => Click(window.NextButton));
        await host.AwaitBuildAsync(() => Click(window.NextButton));
        ReviewHost.PutCaret(host.Right, 5);
        Click(window.TakeButton);
        ReviewHost.PutCaret(host.Right, 9);
        Click(window.TakeButton);

        Click(window.SaveButton);
        Click(window.SaveButton);

        Assert.Equal(
            [
                "[Review.Save] outcome=warned staleSections=3 source=button",
                $"[Review.Save] outcome=saved path=\"{Path.GetFullPath(saved)}\" staleAccepted=3 source=button",
            ],
            log.Lines("[Review.Save]"));
    }

    [AvaloniaFact]
    public async Task A_save_that_cannot_be_made_says_why_and_writes_nothing()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();
        ReviewQueue queue = QueueOf(tree, Seed, Machine1, Machine2);
        ReviewWindow window = new() { ChooseSavePath = () => throw new PlatformNotSupportedException("no dialog in this test") };
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        Click(window.SaveButton);
        window.ChooseSavePath = () => Task.FromResult<string?>(queue.Seed.Path);
        Click(window.SaveButton);

        LogEvent[] saves = [.. log.Events().Where(e => FamilySink.Render(e).StartsWith("[Review.Save] ", StringComparison.Ordinal))];
        Assert.Equal(2, saves.Length);
        Assert.Equal("[Review.Save] outcome=noDialog source=button reason=\"there is no file dialog here\"", FamilySink.Render(saves[0]));
        Assert.Equal(LogEventLevel.Warning, saves[0].Level);
        Assert.IsType<PlatformNotSupportedException>(saves[0].Exception);
        Assert.StartsWith("[Review.Save] outcome=refused source=button reason=\"", FamilySink.Render(saves[1]), StringComparison.Ordinal);
        Assert.Contains("a save never writes over a file the corpus read", FamilySink.Render(saves[1]), StringComparison.Ordinal);
        Assert.Equal(LogEventLevel.Information, saves[1].Level);
    }

    [Fact]
    public void The_start_up_writes_the_command_lines_shape_the_corpus_the_seed_the_decisions_and_what_was_left_out()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();
        tree.Write("Seed/AGENTS.md", Seed);
        tree.Write("Machine1/AGENTS.md", Machine1);
        tree.Write("corpus.json", """
            {
              "target": "AGENTS.md",
              "seed": "seed",
              "order": "listed",
              "candidates": [
                { "path": "Seed/AGENTS.md", "label": "seed" },
                { "path": "Machine1/AGENTS.md", "label": "machine 1" },
                { "path": "Gone/AGENTS.md", "label": "gone" }
              ]
            }
            """);

        int exit = Program.Run(["--manifest", "corpus.json"], tree.Root, TextWriter.Null, TextWriter.Null, _ => 0);

        Assert.Equal(0, exit);
        Assert.Equal(
            [
                "[App.CommandLine] corpus=manifest seed=none decisions=none",
                $"[Review.Corpus] target=\"AGENTS.md\" path=\"{tree.PathOf("corpus.json")}\" candidates=1 order=listed",
                $"[Review.Seed] label=\"seed\" path=\"{tree.PathOf("Seed/AGENTS.md")}\"",
                "[Review.Decisions] earlier=0 path=none",
                $"[Review.LeftOut] kind=missing path=\"{tree.PathOf("Gone/AGENTS.md")}\" label=\"gone\" reason=\"does not exist\"",
            ],
            log.Lines());
    }

    [Fact]
    public void A_start_up_that_refuses_writes_why_at_Warning()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();

        Assert.Equal(2, Program.Run(["--manifest"], tree.Root, TextWriter.Null, TextWriter.Null, _ => 0));
        Assert.Equal(2, Program.Run(["--list", "gone.txt"], tree.Root, TextWriter.Null, TextWriter.Null, _ => 0));

        Assert.Equal(
            [
                "[Review.Refused] reason=\"--manifest needs a value\"",
                "[App.CommandLine] corpus=list seed=none decisions=none",
                $"[Review.Refused] reason=\"the path list {tree.PathOf("gone.txt")} is not there\"",
            ],
            log.Lines());
        Assert.All(log.Events().Where(e => FamilySink.Render(e).StartsWith("[Review.Refused] ", StringComparison.Ordinal)), e => Assert.Equal(LogEventLevel.Warning, e.Level));
    }

    [AvaloniaFact]
    public async Task The_view_is_handed_the_factory_so_a_click_in_a_pane_lands_in_the_same_log()
    {
        using FixtureTree tree = new();
        using CapturedLog log = new();
        ReviewQueue queue = QueueOf(tree, Seed, Machine1, Machine2);
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        await host.AwaitBuildAsync(() => window.Review(queue));

        host.ClickText(host.Right, 5);

        // The library writes a click at Debug; the factory raises it to the level the log keeps.
        LogEvent click = Assert.Single(
            log.Events(),
            e => FamilySink.Render(e).StartsWith("[Pane.Click] pane=Right button=Left region=Text at=5", StringComparison.Ordinal));
        Assert.Equal(LogEventLevel.Information, click.Level);
    }

    [Fact]
    public void Only_the_librarys_interaction_category_is_raised_to_the_level_the_log_keeps()
    {
        using CapturedLog log = new();
        string[] categories =
        [
            .. typeof(DiffViewLogCategories).GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(f => f.IsLiteral)
                .Select(f => (string)f.GetRawConstantValue()!),
            ReviewLogging.Category,
        ];
        Assert.Contains(DiffViewLogCategories.Interaction, categories);

        foreach (string category in categories)
        {
            MelLogger logger = ReviewLogging.Factory.CreateLogger(category);
            Assert.True(logger.IsEnabled(MelLogLevel.Information), $"{category} is not written at the log's level");
            Assert.Equal(category == DiffViewLogCategories.Interaction, logger.IsEnabled(MelLogLevel.Debug));
        }
    }

    [Fact]
    public void The_diagnostics_package_accepts_the_options_the_start_up_hands_it_and_names_the_file_after_the_tool()
    {
        // ConfigureLogging sets the process's logger once and for all, so the test builds the one thing it builds from
        // the options that the package checks: the sink, which refuses a prefix that is empty or holds a '-' or a
        // character no file name may. The directory is one that is not there, so the sink's sweep of it, which runs in
        // the background, finds nothing to read, and the test leaves nothing behind.
        string absent = Path.Combine(Path.GetTempPath(), $"agentbaseline-{Guid.NewGuid():N}");
        AvaloniaDiagnosticsOptions options = ReviewLogging.Options(absent);

        using BucketedRollingFileSink sink = new(options.LogsDirectory, options.BucketSize, options.Retention, options.FileNamePrefix);

        Assert.Equal("agentbaseline-20261130-00.txt", sink.FileName(new DateTime(2026, 11, 30, 0, 30, 0, DateTimeKind.Utc)));
        Assert.Equal(LogEventLevel.Information, options.MinimumLevel);
    }

    [AvaloniaFact]
    public void The_window_writes_its_size_as_it_opens_and_again_once_a_resize_has_rested()
    {
        using CapturedLog log = new();
        ReviewWindow window = new();
        using ReviewHost host = new(window);
        Assert.Equal(["[App.Window] width=1280 height=800 scaling=1"], log.Lines("[App.Window]"));

        window.Width = 1000;
        ReviewHost.Layout();
        Assert.Single(log.Lines("[App.Window]"));

        host.Time.Advance(ReviewWindow.ResizeRest);
        ReviewHost.Layout();
        Assert.Equal(["[App.Window] width=1280 height=800 scaling=1", "[App.Window] width=1000 height=800 scaling=1"], log.Lines("[App.Window]"));
    }

    /// <summary>Everything an event carries that a log file could show: its template, its rendering, each property and any exception.</summary>
    private static string Everything(LogEvent e) =>
        string.Join(
            "\n",
            [e.MessageTemplate.Text, e.RenderMessage(CultureInfo.InvariantCulture), .. e.Properties.Values.Select(v => v.ToString()), e.Exception?.ToString() ?? string.Empty]);

    /// <summary>
    /// The tool's log, captured: the process's logger, as the diagnostics package sets it, writing into a list at the
    /// level the tool keeps, so a Debug line reaches it only if the tool raised it, and both it and
    /// <see cref="ReviewLogging"/> put back on dispose. Made before the window, whose view takes the factory as it is
    /// built.
    /// </summary>
    private sealed class CapturedLog : IDisposable
    {
        private readonly ILogger _before = Log.Logger;
        private readonly Logger _logger;
        private readonly FamilySink.Capture _sink = new();

        public CapturedLog()
        {
            _logger = new LoggerConfiguration().MinimumLevel.Information().WriteTo.Sink(_sink).CreateLogger();
            Log.Logger = _logger;
            ReviewLogging.Initialize();
        }

        public IReadOnlyList<LogEvent> Events() => _sink.Events();

        /// <summary>Every line written, as the tool's sinks write it, that starts with <paramref name="prefix"/>.</summary>
        public IReadOnlyList<string> Lines(string prefix = "") =>
            [.. Events().Select(FamilySink.Render).Where(l => l.StartsWith(prefix, StringComparison.Ordinal))];

        public void Dispose()
        {
            ReviewLogging.ResetForTesting();
            Log.Logger = _before;
            _logger.Dispose();
        }
    }
}
