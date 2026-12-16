using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media.TextFormatting;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaEdit;
using AvaloniaEdit.Rendering;
using Bennewitz.Ninja.DiffView;
using Bennewitz.Ninja.DiffView.Tests.Composite;

namespace Bennewitz.Ninja.AgentBaseline.Tests;

/// <summary>
/// A shown window holding one <see cref="SideBySideDiffView"/> on a hand-advanced clock — this
/// project's own <c>CompositeHost</c>, which plan 00034 step 5 says it must write, that one being
/// internal to the library's test assembly. The window is a bare one, or since step 7 the tool's own
/// <see cref="ReviewWindow"/>, its view on the same clock.
/// </summary>
/// <remarks>
/// <para>
/// ⛔ <b>A build is awaited, never pumped for</b> — AGENTS.md §5. The view runs a diff on the thread
/// pool and posts its outcome to the dispatcher, so a layout pass lands a build only when the pool
/// happened to finish first. <c>CompositeHost</c> awaits the view's internal <c>CurrentBuild</c>; this
/// host reaches only the public surface, so it waits for <see cref="SideBySideDiffView.BuildCompleted"/>
/// instead, subscribed before the change that starts the build so the build cannot land unseen.
/// </para>
/// <para>
/// The clock is never advanced here, so the re-diff an edit arms stays armed and no debounce fires
/// behind a test's back: every build in these tests is one an assignment started. Syntax highlighting
/// stays off for the reason <c>CompositeHost</c> keeps it off — TextMateSharp works on its own thread.
/// </para>
/// </remarks>
internal sealed class ReviewHost : IDisposable
{
    private static readonly TimeSpan BuildTimeout = TimeSpan.FromSeconds(30);

    /// <summary>The theme the application asked for before this window was shown, for <see cref="Dispose"/> to put back.</summary>
    private readonly ThemeVariant? _requestedTheme = Application.Current!.RequestedThemeVariant;

    /// <summary>A bare window holding a view, for a session driven from code.</summary>
    internal ReviewHost()
        : this(new SideBySideDiffView(), view => new Window { Width = 900, Height = 600, Content = view })
    {
    }

    /// <summary>The tool's own window, for a review driven through its commands — plan 00034 step 7.</summary>
    internal ReviewHost(ReviewWindow window)
        : this(window.View, _ => window)
    {
    }

    private ReviewHost(SideBySideDiffView view, Func<SideBySideDiffView, Window> windowFor)
    {
        Time = new FakeTimeProvider();
        View = view;
        View.TimeProvider = Time;
        View.IsCaretBlinkEnabled = false;
        View.UseSyntaxHighlighting = false;
        Window = windowFor(view);
        Window.Show();
        Layout();
    }

    internal SideBySideDiffView View { get; }

    internal Window Window { get; }

    internal FakeTimeProvider Time { get; }

    /// <summary>The left pane, found by the part name the view publishes.</summary>
    internal DiffPanePresenter Left => Pane(SideBySideDiffView.LeftPanePart);

    /// <summary>The right pane, found by the part name the view publishes.</summary>
    internal DiffPanePresenter Right => Pane(SideBySideDiffView.RightPanePart);

    internal static void Layout() => Dispatcher.UIThread.RunJobs();

    /// <summary>Runs <paramref name="change"/>, which must start a build, and waits for that build to land.</summary>
    internal async Task<T> AwaitBuildAsync<T>(Func<T> change)
    {
        TaskCompletionSource landed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        void Completed(object? sender, DiffBuildCompletedEventArgs e) => landed.TrySetResult();
        void Failed(object? sender, DiffBuildFailedEventArgs e) =>
            landed.TrySetException(new InvalidOperationException($"The build failed: {e.Exception.Message}", e.Exception));

        View.BuildCompleted += Completed;
        View.BuildFailed += Failed;
        try
        {
            T result = change();
            try
            {
                await landed.Task.WaitAsync(BuildTimeout);
            }
            catch (TimeoutException ex)
            {
                throw new InvalidOperationException(
                    $"No build landed within {BuildTimeout.TotalSeconds} s of the change: it started none, or one never finished.",
                    ex);
            }

            Layout();
            return result;
        }
        finally
        {
            View.BuildCompleted -= Completed;
            View.BuildFailed -= Failed;
        }
    }

    /// <inheritdoc cref="AwaitBuildAsync{T}(Func{T})"/>
    internal Task AwaitBuildAsync(Action change) =>
        AwaitBuildAsync(() =>
        {
            change();
            return true;
        });

    /// <summary>
    /// As <see cref="AwaitBuildAsync(Action)"/>, with the window laid out and both carets placed as the build begins, over
    /// text the build has put no padding in yet. Left to the pool it is a race: a small build can land before the first
    /// layout, and a pane that never placed its caret without the padding has none to settle over it. The view turns to
    /// <see cref="DiffViewState.Building"/> before it starts the diff, so laying out there comes first for certain.
    /// </summary>
    internal async Task AwaitBuildOverALayoutAsync(Action change)
    {
        bool laidOut = false;
        void LayOutAsItBegins(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == SideBySideDiffView.StateProperty && View.State == DiffViewState.Building)
            {
                Window.UpdateLayout();
                _ = (Left.TextArea.Caret.VisualColumn, Right.TextArea.Caret.VisualColumn);
                laidOut = true;
            }
        }

        View.PropertyChanged += LayOutAsItBegins;
        try
        {
            await AwaitBuildAsync(change);
        }
        finally
        {
            View.PropertyChanged -= LayOutAsItBegins;
        }

        Assert.True(laidOut, "premise: the window was laid out as the build began");
    }

    /// <summary>
    /// Types <paramref name="text"/> into <paramref name="pane"/> at <paramref name="offset"/>, through
    /// the keyboard — so a pane that is read-only refuses it, where an edit made straight on the
    /// document would not be refused at all.
    /// </summary>
    internal void Type(DiffPanePresenter pane, int offset, string text)
    {
        pane.TextArea.Focus();
        pane.TextArea.Caret.Offset = offset;
        Layout();
        Window.KeyTextInput(text);
        Layout();
    }

    /// <summary>
    /// Presses <paramref name="key"/> with <paramref name="modifiers"/> in <paramref name="pane"/>, through
    /// the keyboard, so whatever the window and the view bind is asked in the order it would be.
    /// </summary>
    internal void Press(DiffPanePresenter pane, Key key, RawInputModifiers modifiers, PhysicalKey physical)
    {
        pane.TextArea.Focus();
        Layout();
        Window.KeyPress(key, modifiers, physical, null);
        Window.KeyRelease(key, modifiers, physical, null);
        Layout();
    }

    /// <summary>
    /// Puts <paramref name="pane"/>'s caret at the start of 1-based <paramref name="line"/>, where a click
    /// in the text would put it.
    /// </summary>
    internal static void PutCaret(DiffPanePresenter pane, int line)
    {
        pane.TextArea.Caret.Position = new TextViewPosition(line, 1);
        Layout();
    }

    /// <summary>
    /// Clicks the first character of 1-based <paramref name="line"/> in <paramref name="pane"/> with a pointer, so that
    /// the pane takes the keyboard too, as <see cref="PutCaret"/> has it take none.
    /// </summary>
    internal void ClickText(DiffPanePresenter pane, int line)
    {
        TextView view = pane.TextArea.TextView;
        VisualLine visual = view.GetOrConstructVisualLine(pane.Document.GetLineByNumber(line));
        TextLine text = visual.TextLines[0];
        double x = visual.GetTextLineVisualXPosition(text, visual.GetVisualColumn(0)) - view.HorizontalOffset;
        double y = visual.GetTextLineVisualYPosition(text, VisualYPosition.TextMiddle) - view.VerticalOffset;
        Point? at = view.TranslatePoint(new Point(x + 1, y), Window);
        Assert.NotNull(at);
        Window.MouseDown(at.Value, MouseButton.Left);
        Window.MouseUp(at.Value, MouseButton.Left);
        Layout();
    }

    /// <summary>
    /// Closes the window, and has the application ask for the theme it asked for before: the window's theme button
    /// switches the whole application, and the service behind it leaves the last theme asked for in place.
    /// </summary>
    public void Dispose()
    {
        Window.Close();
        Application.Current!.RequestedThemeVariant = _requestedTheme;
    }

    private DiffPanePresenter Pane(string part) =>
        View.GetVisualDescendants().OfType<DiffPanePresenter>().Single(p => p.Name == part);
}
