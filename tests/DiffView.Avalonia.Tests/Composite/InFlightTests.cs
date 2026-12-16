using Avalonia;
using Avalonia.Headless.XUnit;
using Bennewitz.Ninja.DiffView.Core;
using Bennewitz.Ninja.DiffView.Tests.Inline;

namespace Bennewitz.Ninja.DiffView.Tests.Composite;

/// <summary>
/// Open items 59 to 61: a build or a search that has landed is in flight no longer, wherever it landed; one a view
/// cancelled changes nothing, however it ended; and a build a host asks for from inside one of the view's own
/// notifications has the last word.
/// </summary>
/// <remarks>
/// The side-by-side view and the unified one each run builds and searches of their own, so each case is asked of
/// both. The viewer runs the side-by-side view's builds and has no search.
/// </remarks>
public sealed class InFlightTests
{
    private const string LeftText = "alpha\nbeta\ngamma";

    private const string RightText = "alpha\nbeta two\ngamma";

    /// <summary>What a host assigns from a handler: four lines, where every source it answers has fewer.</summary>
    private const string HostsText = "alpha\nbeta two\ngamma\ndelta";

    private const string Needle = "beta";

    [AvaloniaFact]
    public void A_build_that_lands_before_its_start_returns_leaves_none_in_flight_in_the_side_by_side_view()
    {
        using CompositeHost host = new();
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;

        Assert.Equal(DiffViewState.Ready, host.View.State);
        Assert.Null(host.View.CurrentBuild);
    }

    [AvaloniaFact]
    public void A_build_that_lands_before_its_start_returns_leaves_none_in_flight_in_the_unified_view()
    {
        using InlineHost host = new();
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;

        Assert.Equal(DiffViewState.Ready, host.View.State);
        Assert.Null(host.View.CurrentBuild);
    }

    /// <summary>
    /// A host may answer a build that landed by starting the next, and the first can land inside its own start. The
    /// second is then the one in flight, and the first's start must not write over it as it returns.
    /// </summary>
    [AvaloniaFact]
    public async Task A_build_a_host_starts_as_another_lands_is_the_one_in_flight()
    {
        using CompositeHost host = new();
        using Hold hold = new();
        Task? second = null;
        host.View.BuildCompleted += (_, _) =>
        {
            if (second is null)
            {
                host.View.Worker = Task.Run;
                host.View.Builder = hold.Build;
                host.View.RightSource = RightText + "\ndelta";
                second = host.View.CurrentBuild;
            }
        };
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;

        Assert.NotNull(second);
        Assert.Same(second, host.View.CurrentBuild);
        hold.LetGo();
        await host.WaitForBuildAsync();
        Assert.Equal(4, host.View.Document!.Right.Lines.Count);
        Assert.Null(host.View.CurrentBuild);
    }

    /// <summary>
    /// A view says that a build starts before it starts it, one property at a time, so a source a host assigns from a
    /// handler of any of them arrives with the first build half announced. That one never runs.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("RightDocument")]
    [InlineData("Document")]
    [InlineData("State")]
    public void A_source_a_host_assigns_as_a_build_is_announced_is_the_one_the_side_by_side_view_builds(string property)
    {
        using CompositeHost host = new();
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;
        List<string> built = [];
        host.View.Builder = Recording(built);
        AnswerOnce(host.View, property, () => true, () => host.View.RightSource = HostsText);

        host.View.RightSource = "alpha";

        Assert.Equal([HostsText], built);
        Assert.Equal(HostsText, host.View.RightDocument.Text);
        Assert.Equal(DiffViewState.Ready, host.View.State);
        Assert.Equal(4, host.View.Document!.Right.Lines.Count);
        Assert.Null(host.View.CurrentBuild);
    }

    /// <inheritdoc cref="A_source_a_host_assigns_as_a_build_is_announced_is_the_one_the_side_by_side_view_builds"/>
    [AvaloniaTheory]
    [InlineData("Document")]
    [InlineData("Inline")]
    [InlineData("State")]
    public void A_source_a_host_assigns_as_a_build_is_announced_is_the_one_the_unified_view_builds(string property)
    {
        using InlineHost host = new();
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;
        List<string> built = [];
        host.View.Builder = Recording(built);
        AnswerOnce(host.View, property, () => true, () => host.View.RightSource = HostsText);

        host.View.RightSource = "alpha";

        Assert.Equal([HostsText], built);
        Assert.Equal(HostsText, host.View.RightDocument.Text);
        Assert.Equal(DiffViewState.Ready, host.View.State);
        Assert.Equal(4, host.View.Document!.Right.Lines.Count);
        Assert.Null(host.View.CurrentBuild);
    }

    /// <summary>
    /// And it says what a build came to one property at a time. The host's build is held here, so what the view says
    /// while it runs can be read: that it builds, with nothing to show yet, and never that it is ready.
    /// </summary>
    [AvaloniaTheory]
    [InlineData("Document")]
    [InlineData("ChangeCount")]
    [InlineData("State")]
    public async Task A_source_a_host_assigns_as_a_build_lands_has_the_last_word_in_the_side_by_side_view(string property)
    {
        using CompositeHost host = new();
        using Hold hold = new();
        List<SideBySideDocument> completed = [];
        host.View.BuildCompleted += (_, e) => completed.Add(e.Result.Document);
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        AnswerOnce(host.View, property, () => host.View.Document is not null, () =>
        {
            host.View.Worker = Task.Run;
            host.View.Builder = hold.Build;
            host.View.RightSource = HostsText;
        });

        host.View.RightSource = RightText;

        Assert.Equal(DiffViewState.Building, host.View.State);
        Assert.Null(host.View.Document);
        Assert.NotNull(host.View.CurrentBuild);
        hold.LetGo();
        await host.WaitForBuildAsync();
        Assert.Equal(DiffViewState.Ready, host.View.State);
        Assert.Equal(4, host.View.Document!.Right.Lines.Count);
        Assert.Same(host.View.Document, Assert.Single(completed));
    }

    /// <inheritdoc cref="A_source_a_host_assigns_as_a_build_lands_has_the_last_word_in_the_side_by_side_view"/>
    [AvaloniaTheory]
    [InlineData("Document")]
    [InlineData("ChangeCount")]
    [InlineData("State")]
    public async Task A_source_a_host_assigns_as_a_build_lands_has_the_last_word_in_the_unified_view(string property)
    {
        using InlineHost host = new();
        using Hold hold = new();
        List<SideBySideDocument> completed = [];
        host.View.BuildCompleted += (_, e) => completed.Add(e.Result.Document);
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        AnswerOnce(host.View, property, () => host.View.Document is not null, () =>
        {
            host.View.Worker = Task.Run;
            host.View.Builder = hold.Build;
            host.View.RightSource = HostsText;
        });

        host.View.RightSource = RightText;

        Assert.Equal(DiffViewState.Building, host.View.State);
        Assert.Null(host.View.Document);
        Assert.NotNull(host.View.CurrentBuild);
        hold.LetGo();
        await host.WaitForBuildAsync();
        Assert.Equal(DiffViewState.Ready, host.View.State);
        Assert.Equal(4, host.View.Document!.Right.Lines.Count);
        Assert.Same(host.View.Document, Assert.Single(completed));
    }

    /// <summary>A host that answers every announcement has each answer put in place, and only the last compared.</summary>
    [AvaloniaFact]
    public void A_host_that_answers_each_source_taken_up_with_another_has_only_its_last_built()
    {
        using CompositeHost host = new();
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;
        List<string> built = [];
        host.View.Builder = Recording(built);
        Queue<string> answers = new(["one", "two", HostsText]);
        host.View.PropertyChanged += (_, e) =>
        {
            if (e.Property.Name == "RightDocument" && answers.TryDequeue(out string? next))
            {
                host.View.RightSource = next;
            }
        };

        host.View.RightSource = "alpha";

        Assert.Empty(answers);
        Assert.Equal([HostsText], built);
        Assert.Equal(HostsText, host.View.RightDocument.Text);
        Assert.Equal(DiffViewState.Ready, host.View.State);
    }

    /// <summary>
    /// Both sides from one handler make one build over both, and neither side is compared with what the other held
    /// before.
    /// </summary>
    [AvaloniaFact]
    public void Two_sources_a_host_assigns_from_one_handler_make_one_build()
    {
        using CompositeHost host = new();
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;
        List<string> built = [];
        host.View.Builder = (left, right, options, token) =>
        {
            built.Add(left.Text + "|" + right.Text);
            return CompositeHost.ZeroTimeBuilder(left, right, options, token);
        };
        AnswerOnce(host.View, "State", () => true, () =>
        {
            host.View.LeftSource = "one";
            host.View.RightSource = "two";
        });

        host.View.RightSource = "alpha";

        Assert.Equal(["one|two"], built);
        Assert.Equal("one", host.View.LeftDocument.Text);
        Assert.Equal("two", host.View.RightDocument.Text);
    }

    /// <summary>
    /// An option a host sets as a build lands is compared under in its turn, and the model that just landed stays on
    /// screen, marked stale, until it is: no text changed, so it still describes the panes.
    /// </summary>
    [AvaloniaFact]
    public async Task An_option_a_host_sets_as_a_build_lands_keeps_that_builds_model_until_its_own_lands()
    {
        using CompositeHost host = new();
        using Hold hold = new();
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = "alpha\nBETA";
        AnswerOnce(host.View, "ChangeCount", () => host.View.Document is not null, () =>
        {
            host.View.Worker = Task.Run;
            host.View.Builder = hold.Build;
            host.View.IgnoreCase = true;
        });

        host.View.RightSource = "alpha\nbeta";

        Assert.Equal(DiffViewState.Building, host.View.State);
        Assert.Equal(1, host.View.Document?.Blocks.Count);
        Assert.True(host.View.IsStale);
        hold.LetGo();
        await host.WaitForBuildAsync();
        Assert.Equal(DiffViewState.Ready, host.View.State);
        Assert.Empty(host.View.Document!.Blocks);
        Assert.False(host.View.IsStale);
    }

    /// <summary>A failure answered with another source is not the last word either, and no host is told that it was.</summary>
    [AvaloniaFact]
    public void A_source_a_host_assigns_as_a_build_fails_is_built_and_the_failure_is_not_raised()
    {
        using CompositeHost host = new();
        int failed = 0;
        host.View.BuildFailed += (_, _) => failed++;
        host.View.Worker = OnThisThread;
        host.View.Builder = CompositeHost.FailingBuilder;
        host.Show();
        host.View.LeftSource = LeftText;
        AnswerOnce(host.View, "State", () => host.View.State == DiffViewState.Failed, () =>
        {
            host.View.Builder = CompositeHost.ZeroTimeBuilder;
            host.View.RightSource = HostsText;
        });

        host.View.RightSource = RightText;

        Assert.Equal(DiffViewState.Ready, host.View.State);
        Assert.Equal(DiffBannerKind.None, host.View.BannerKind);
        Assert.Equal(0, failed);
    }

    /// <summary>
    /// A side assigned from a handler has the new source's path while its document is still the one before, so what was
    /// typed into that one, before the assignment or after it, must not be saved over the new source's file.
    /// </summary>
    [AvaloniaFact]
    public void A_save_a_host_makes_as_soon_as_it_has_assigned_a_source_does_not_write_the_old_text_to_the_new_file()
    {
        string path = Path.Combine(Path.GetTempPath(), $"diffview-in-flight-{Guid.NewGuid():N}.txt");
        File.WriteAllText(path, HostsText);
        try
        {
            using CompositeHost host = new();
            host.View.Worker = OnThisThread;
            host.Show();
            host.View.LeftSource = LeftText;
            host.View.RightSource = RightText;
            host.View.RightDocument.Insert(0, "typed ");
            Assert.True(host.View.IsDirty(DiffSide.Right));
            List<SaveOutcome> outcomes = [];
            AnswerOnce(host.View, "State", () => true, () =>
            {
                host.View.RightSource = PaneSource.FromFile(path);
                outcomes.Add(host.View.Save(DiffSide.Right));
                host.View.RightDocument.Insert(0, "typed ");
                outcomes.Add(host.View.Save(DiffSide.Right));
            });

            host.View.IgnoreCase = true;

            Assert.Equal([SaveOutcome.NotDirty, SaveOutcome.NotDirty], outcomes);
            Assert.Equal(HostsText, File.ReadAllText(path));
            Assert.Equal(HostsText, host.View.RightDocument.Text);

            host.View.RightDocument.Insert(0, "typed ");
            Assert.Equal(SaveOutcome.Saved, host.View.Save(DiffSide.Right));
            Assert.Equal("typed " + HostsText, File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>A source a host clears as a build lands leaves the view empty, though the build had a result.</summary>
    [AvaloniaFact]
    public void A_source_a_host_clears_as_a_build_lands_leaves_the_view_empty()
    {
        using CompositeHost host = new();
        int completed = 0;
        host.View.BuildCompleted += (_, _) => completed++;
        host.View.Worker = OnThisThread;
        host.Show();
        host.View.LeftSource = LeftText;
        AnswerOnce(host.View, "Document", () => host.View.Document is not null, () => host.View.RightSource = null);

        host.View.RightSource = RightText;

        Assert.Equal(DiffViewState.Empty, host.View.State);
        Assert.Null(host.View.Document);
        Assert.Equal(string.Empty, host.View.RightDocument.Text);
        Assert.Equal(0, completed);
        Assert.Null(host.View.CurrentBuild);
    }

    [AvaloniaFact]
    public async Task A_search_run_on_the_UI_thread_leaves_none_in_flight_in_the_side_by_side_view()
    {
        using CompositeHost host = new();
        host.Show();
        await host.LoadAsync(LeftText, RightText);
        host.View.OpenFind();
        await host.FindAsync(Needle);

        Assert.Equal(2, host.View.FindResult!.Matches.Count);
        Assert.Null(host.View.CurrentFind);
    }

    [AvaloniaFact]
    public async Task A_search_run_on_the_UI_thread_leaves_none_in_flight_in_the_unified_view()
    {
        using InlineHost host = new();
        host.Show();
        await host.LoadAsync(LeftText, RightText);
        host.View.OpenFind();
        await host.FindAsync(Needle);

        Assert.Equal(2, host.View.FindResult!.Matches.Count);
        Assert.Null(host.View.CurrentFind);
    }

    /// <summary>
    /// The builder looks at its token for the last time before it puts the model together, so a source cleared after
    /// that cancels a build that finishes all the same.
    /// </summary>
    [AvaloniaFact]
    public async Task A_source_cleared_as_its_build_ends_leaves_the_side_by_side_view_empty()
    {
        using CompositeHost host = new();
        using Hold hold = new();
        host.View.Builder = hold.Build;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;
        Task build = host.View.CurrentBuild ?? throw new InvalidOperationException("no build started");
        hold.WaitUntilRunning();

        host.View.RightSource = null;
        hold.LetGo();
        await build;
        CompositeHost.Layout();

        Assert.Equal(DiffViewState.Empty, host.View.State);
        Assert.Null(host.View.Document);
        Assert.Null(host.View.CurrentBuild);
    }

    [AvaloniaFact]
    public async Task A_source_cleared_as_its_build_ends_leaves_the_unified_view_empty()
    {
        using InlineHost host = new();
        using Hold hold = new();
        host.View.Builder = hold.Build;
        host.Show();
        host.View.LeftSource = LeftText;
        host.View.RightSource = RightText;
        Task build = host.View.CurrentBuild ?? throw new InvalidOperationException("no build started");
        hold.WaitUntilRunning();

        host.View.RightSource = null;
        hold.LetGo();
        await build;
        InlineHost.Layout();

        Assert.Equal(DiffViewState.Empty, host.View.State);
        Assert.Null(host.View.Document);
        Assert.Null(host.View.CurrentBuild);
    }

    /// <summary>A search looks at its token once every 256 rows, so it too can finish after it was cancelled.</summary>
    [AvaloniaFact]
    public async Task A_find_bar_closed_as_its_search_ends_leaves_no_match_in_the_side_by_side_view()
    {
        using CompositeHost host = new();
        using Hold hold = new();
        host.Show();
        await host.LoadAsync(LeftText, RightText);
        host.View.FindWorkerRowThreshold = 0;
        host.View.Searcher = hold.Searching(host.View.Searcher);
        host.View.OpenFind();
        host.View.FindQuery = Needle;
        host.Time.Advance(SideBySideDiffView.FindDebounce);
        CompositeHost.Layout();
        Task search = host.View.CurrentFind ?? throw new InvalidOperationException("no search started");
        hold.WaitUntilRunning();

        host.View.CloseFind();
        hold.LetGo();
        await search;
        CompositeHost.Layout();

        Assert.Null(host.View.FindResult);
        Assert.Empty(host.Left.SearchMatches);
        Assert.Null(host.View.CurrentFind);
    }

    [AvaloniaFact]
    public async Task A_find_bar_closed_as_its_search_ends_leaves_no_match_in_the_unified_view()
    {
        using InlineHost host = new();
        using Hold hold = new();
        host.Show();
        await host.LoadAsync(LeftText, RightText);
        host.View.FindWorkerRowThreshold = 0;
        host.View.Searcher = hold.Searching(host.View.Searcher);
        host.View.OpenFind();
        host.View.FindQuery = Needle;
        host.Time.Advance(SideBySideDiffView.FindDebounce);
        InlineHost.Layout();
        Task search = host.View.CurrentFind ?? throw new InvalidOperationException("no search started");
        hold.WaitUntilRunning();

        host.View.CloseFind();
        hold.LetGo();
        await search;
        InlineHost.Layout();

        Assert.Null(host.View.FindResult);
        Assert.Empty(host.Pane.SearchMatches);
        Assert.Null(host.View.CurrentFind);
    }

    /// <summary>A worker that is done before it is awaited, which the pool's is now and then and this one always.</summary>
    private static Task<DiffBuildResult> OnThisThread(Func<DiffBuildResult> build, CancellationToken token) => Task.FromResult(build());

    /// <summary>A builder that writes down the right side of every build it is given.</summary>
    private static Func<PaneSource, PaneSource, DiffOptions, CancellationToken, DiffBuildResult> Recording(List<string> built) =>
        (left, right, options, token) =>
        {
            built.Add(right.Text);
            return CompositeHost.ZeroTimeBuilder(left, right, options, token);
        };

    /// <summary>A host that answers the first change of <paramref name="property"/> seen while <paramref name="when"/> holds.</summary>
    private static void AnswerOnce(AvaloniaObject view, string property, Func<bool> when, Action answer)
    {
        bool answered = false;
        view.PropertyChanged += (_, e) =>
        {
            if (!answered && e.Property.Name == property && when())
            {
                answered = true;
                answer();
            }
        };
    }

    /// <summary>
    /// Holds a build or a search past its last look at its token, so that it finishes once it is let go, cancelled or
    /// not.
    /// </summary>
    private sealed class Hold : IDisposable
    {
        private static readonly TimeSpan AtMost = TimeSpan.FromSeconds(10);

        private readonly ManualResetEventSlim _running = new(initialState: false);

        private readonly ManualResetEventSlim _letGo = new(initialState: false);

        /// <summary>
        /// Waits for the pool to have started the work. Cancelled before that it never runs, so a test that did not
        /// wait would pass with nothing to show for it.
        /// </summary>
        public void WaitUntilRunning() => Assert.True(_running.Wait(AtMost), "The pool never started the work, so there is nothing here to cancel.");

        public void LetGo() => _letGo.Set();

        public DiffBuildResult Build(PaneSource left, PaneSource right, DiffOptions options, CancellationToken token)
        {
            Wait();
            return CompositeHost.ZeroTimeBuilder(left, right, options, CancellationToken.None);
        }

        public Func<SideBySideDocument, IPaneText, IPaneText, string, FindOptions, CancellationToken, FindResult> Searching(
            Func<SideBySideDocument, IPaneText, IPaneText, string, FindOptions, CancellationToken, FindResult> search) =>
            (document, left, right, query, options, _) =>
            {
                Wait();
                return search(document, left, right, query, options, CancellationToken.None);
            };

        public void Dispose()
        {
            _running.Dispose();
            _letGo.Dispose();
        }

        private void Wait()
        {
            _running.Set();
            _letGo.Wait(AtMost);
        }
    }
}
