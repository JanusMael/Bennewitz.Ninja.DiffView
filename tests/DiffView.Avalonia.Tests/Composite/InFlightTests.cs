using Avalonia.Headless.XUnit;
using Bennewitz.Ninja.DiffView.Core;
using Bennewitz.Ninja.DiffView.Tests.Inline;

namespace Bennewitz.Ninja.DiffView.Tests.Composite;

/// <summary>
/// Open items 59 and 60: a build or a search that has landed is in flight no longer, wherever it landed, and one a
/// view cancelled changes nothing, however it ended.
/// </summary>
/// <remarks>
/// The side-by-side view and the unified one each run builds and searches of their own, so each case is asked of
/// both. The viewer runs the side-by-side view's builds and has no search.
/// </remarks>
public sealed class InFlightTests
{
    private const string LeftText = "alpha\nbeta\ngamma";

    private const string RightText = "alpha\nbeta two\ngamma";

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
