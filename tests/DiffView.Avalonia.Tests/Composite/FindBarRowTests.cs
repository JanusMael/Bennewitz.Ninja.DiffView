using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Logging;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Bennewitz.Ninja.DiffView.Tests.Inline;
using Bennewitz.Ninja.DiffView.Tests.Presenter;

namespace Bennewitz.Ninja.DiffView.Tests.Composite;

/// <summary>
/// Open item 53: the find bar's row wraps, so that every control of it is in view and in tab order at any width, and
/// the count's place is as wide as the longest text it can show, so that typing moves nothing.
/// </summary>
/// <remarks>
/// The bar was one row that neither wrapped nor gave way, and in German on Linux, with a count showing, its Close
/// button began past the edge of a 900-pixel view. Both views are asked, because each gives its bar the count's
/// longest text itself and the unified one hides a group of the row.
/// </remarks>
public sealed class FindBarRowTests
{
    /// <summary>The narrowest view asked about: the query box, the one control of a fixed width, with the bar's padding round it.</summary>
    private const double Narrowest = 240;

    /// <summary>A view wide enough for the whole row in every language here, in the test font.</summary>
    private const double Widest = 1280;

    private const double Step = 80;

    private const string CountPart = "PART_Count";

    private static readonly string[] ScopeControls =
        [DiffFindBar.ScopeLeftPart, DiffFindBar.ScopeRightPart, DiffFindBar.ScopeBothPart];

    /// <summary>Everything in the bar that takes the keyboard, in the order it reads.</summary>
    private static readonly string[] Controls =
    [
        DiffFindBar.QueryPart,
        DiffFindBar.MatchCasePart,
        DiffFindBar.WholeWordPart,
        DiffFindBar.RegexPart,
        DiffFindBar.ChangedRowsOnlyPart,
        .. ScopeControls,
        DiffFindBar.PreviousPart,
        DiffFindBar.NextPart,
        DiffFindBar.ClosePart,
    ];

    /// <summary>English and the languages the library ships.</summary>
    public static TheoryData<string> Languages { get; } =
        new("en-US", "de-DE", "es-ES", "fr-FR", "ja-JP", "ko-KR", "pt-BR", "ru-RU", "zh-CN");

    [AvaloniaTheory]
    [MemberData(nameof(Languages))]
    public void Every_control_of_the_bar_is_in_view_at_any_width_and_none_covers_another(string language)
    {
        using IDisposable chrome = DiffViewStrings.Override(new DiffViewLocalization { Culture = CultureInfo.GetCultureInfo(language) });
        AssertInViewAtAnyWidth(scaling: 1);
    }

    /// <summary>A group is given exactly the width it asked for, and at such a scaling that width is a rounded one.</summary>
    [AvaloniaTheory]
    [InlineData(1.25)]
    [InlineData(1.5)]
    [InlineData(1.75)]
    [InlineData(2.25)]
    public void Every_control_of_the_bar_is_in_view_at_a_fractional_scaling_and_none_covers_another(double scaling)
    {
        AssertInViewAtAnyWidth(scaling);
    }

    [AvaloniaTheory]
    [InlineData(Narrowest)]
    [InlineData(Widest)]
    public void Tab_goes_through_the_bars_controls_in_their_order_on_several_lines_as_on_one(double width)
    {
        using CompositeHost sideBySide = new(width);
        sideBySide.Show();
        sideBySide.View.OpenFind();
        AssertTabOrder(sideBySide.Window, sideBySide.View.FindBar!, Controls);

        using InlineHost unified = new(width);
        unified.Show();
        unified.View.OpenFind();
        AssertTabOrder(unified.Window, unified.View.FindBar!, [.. Controls.Except(ScopeControls)]);
        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    [AvaloniaFact]
    public async Task Typing_moves_no_control_of_the_side_by_side_views_bar()
    {
        using CompositeHost host = new();
        host.Show();
        (string left, string right) = CompositeHost.SmallFixture();
        await host.LoadAsync(left, right);
        host.View.FindOptions = host.View.FindOptions with { MaxMatches = 10 };
        host.View.OpenFind();
        CompositeHost.Layout();

        await AssertTypingMovesNothing(host.View.FindBar!, host.FindAsync, host.View.FindNext);
    }

    [AvaloniaFact]
    public async Task Typing_moves_no_control_of_the_unified_views_bar()
    {
        using InlineHost host = new();
        host.Show();
        (string left, string right) = InlineHost.SmallFixture();
        await host.LoadAsync(left, right);
        host.View.FindOptions = host.View.FindOptions with { MaxMatches = 10 };
        host.View.OpenFind();
        InlineHost.Layout();

        await AssertTypingMovesNothing(host.View.FindBar!, host.FindAsync, host.View.FindNext);
    }

    [AvaloniaTheory]
    [MemberData(nameof(Languages))]
    public void The_counts_place_is_as_wide_as_the_longest_count_in_every_language(string language)
    {
        using IDisposable chrome = DiffViewStrings.Override(new DiffViewLocalization { Culture = CultureInfo.GetCultureInfo(language) });
        using CompositeHost host = new(Widest);
        host.Show();
        host.View.OpenFind();
        CompositeHost.Layout();
        DiffFindBar bar = host.View.FindBar!;
        Panel place = PlaceOfTheCount(bar);
        double held = place.Bounds.Width;
        int most = host.View.FindOptions.MaxMatches;

        foreach (string text in new[]
                 {
                     DiffViewStrings.Get(DiffViewStrings.FindNoMatches),
                     DiffViewStrings.Format(DiffViewStrings.FindMatches, Number(most), Number(most / 2), Number(most / 2)),
                     DiffViewStrings.Format(DiffViewStrings.FindMatchOf, Number(most), Number(most), Number(most / 2), Number(most / 2)),
                 })
        {
            bar.CountText = text;
            CompositeHost.Layout();
            Assert.True(
                place.Bounds.Width == held,
                $"In {language} \"{text}\" took the count's place from {held:0.#} px to {place.Bounds.Width:0.#}.");
        }
    }

    [AvaloniaFact]
    public async Task The_text_that_holds_the_counts_place_is_neither_drawn_nor_read_out()
    {
        using CompositeHost host = new(Widest);
        host.Show();
        (string left, string right) = CompositeHost.SmallFixture();
        await host.LoadAsync(left, right);
        host.View.OpenFind();
        CompositeHost.Layout();
        Panel place = PlaceOfTheCount(host.View.FindBar!);
        Point at = place.TranslatePoint(default, host.Window) ?? throw new InvalidOperationException("The count's place is not in the window.");
        PixelRect area = new((int)at.X, (int)at.Y, (int)place.Bounds.Width, (int)place.Bounds.Height);
        Color ground = PresenterHost.Token("DiffView.HeaderBackgroundBrush");

        using (WriteableBitmap uncounted = host.Capture())
        {
            int drawn = PixelProbe.Count(uncounted, area, c => c != ground);
            Assert.True(drawn == 0, $"{drawn} pixels are drawn in the count's place while nothing is counted.");
        }

        // The same reading of the same place, once there is a count to draw in it.
        await host.FindAsync("e");
        using (WriteableBitmap counted = host.Capture())
        {
            Assert.True(PixelProbe.Count(counted, area, c => c != ground) > 0, "The count is not drawn in its own place, so finding nothing there proves nothing.");
        }

        TextBlock held = Assert.Single(place.Children.OfType<TextBlock>(), t => t.Name != CountPart);
        AutomationPeer peer = ControlAutomationPeer.CreatePeerForElement(held);
        Assert.False(peer.IsControlElement() || peer.IsContentElement(), $"\"{held.Text}\" holds the count's place and would be read out as if it were the count.");
    }

    /// <summary>Opens the bar of each view and reads every control's place at each width, the bar's own floor included.</summary>
    private static void AssertInViewAtAnyWidth(double scaling)
    {
        using CompositeHost sideBySide = new();
        sideBySide.Show();
        sideBySide.Window.SetRenderScaling(scaling);
        sideBySide.View.OpenFind();
        AssertInViewAtAnyWidth(sideBySide.Window, sideBySide.View.FindBar!);

        using InlineHost unified = new();
        unified.Show();
        unified.Window.SetRenderScaling(scaling);
        unified.View.OpenFind();
        AssertInViewAtAnyWidth(unified.Window, unified.View.FindBar!);
        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    private static void AssertInViewAtAnyWidth(Window window, DiffFindBar bar)
    {
        for (double width = Narrowest; width <= Widest; width += Step)
        {
            window.Width = width;
            Dispatcher.UIThread.RunJobs();
            Assert.True(bar.Bounds.Width == width, $"The bar is {bar.Bounds.Width:0.#} px wide in a view of {width}, so this says nothing about that width.");

            List<(string Name, Rect Place)> places = PlacesOf(bar);
            for (int i = 0; i < places.Count; i++)
            {
                (string name, Rect place) = places[i];
                Assert.True(
                    new Rect(bar.Bounds.Size).Contains(place),
                    $"In a view {width} px wide {name} is at {place}, past the edge of a bar of {bar.Bounds.Size}.");
                foreach ((string other, Rect covered) in places.Skip(i + 1))
                {
                    Assert.False(place.Intersects(covered), $"In a view {width} px wide {name} at {place} covers {other} at {covered}.");
                }
            }
        }
    }

    private static void AssertTabOrder(Window window, DiffFindBar bar, string[] expected)
    {
        Dispatcher.UIThread.RunJobs();
        Assert.True(bar.QueryBox!.IsFocused, "The query box has not taken the keyboard, so Tab would start elsewhere.");
        bool oneLine = window.Width >= Widest;
        Assert.True(LinesOf(bar) == 1 == oneLine, $"The row is on {LinesOf(bar)} lines in a view {window.Width} px wide, so this says nothing about the other case.");

        List<string?> walked = [FocusedIn(window)];
        while (walked.Count < expected.Length)
        {
            window.KeyPress(Key.Tab, RawInputModifiers.None, PhysicalKey.Tab, null);
            window.KeyRelease(Key.Tab, RawInputModifiers.None, PhysicalKey.Tab, null);
            Dispatcher.UIThread.RunJobs();
            walked.Add(FocusedIn(window));
        }

        Assert.Equal(expected, walked);
    }

    /// <summary>
    /// Types through each kind of count there is, none, no matches, some of them and one of them, to the last match the
    /// cap lets through, and holds every control of the bar to where it stood before the first key.
    /// </summary>
    private static async Task AssertTypingMovesNothing(DiffFindBar bar, Func<string, Task> find, Action next)
    {
        Assert.Null(bar.CountText);
        List<(string Name, Rect Place)> before = PlacesOf(bar);

        await find("no line of the fixture says this");
        AssertNothingMoved(before, bar);
        await find("e");
        Assert.True(bar.NoticeText is not null, $"\"e\" was not cut off at ten matches, so \"{bar.CountText}\" is not the longest count.");
        AssertNothingMoved(before, bar);
        for (int match = 0; match < 10; match++)
        {
            next();
            Dispatcher.UIThread.RunJobs();
            AssertNothingMoved(before, bar);
        }

        TestLogSink.AssertNoWarnings(LogArea.Binding);
    }

    private static void AssertNothingMoved(List<(string Name, Rect Place)> before, DiffFindBar bar)
    {
        Assert.NotNull(bar.CountText);
        foreach (((string name, Rect was), (_, Rect now)) in before.Zip(PlacesOf(bar)))
        {
            Assert.True(now == was, $"{name} went from {was} to {now} as the count became \"{bar.CountText}\".");
        }
    }

    /// <summary>How many lines the row is on: a control below the bottom of the one before it starts another.</summary>
    private static int LinesOf(DiffFindBar bar)
    {
        List<(string Name, Rect Place)> places = PlacesOf(bar);
        return 1 + places.Zip(places.Skip(1)).Count(pair => pair.Second.Place.Top >= pair.First.Place.Bottom);
    }

    /// <summary>Where each control of the bar that shows is, in the bar.</summary>
    private static List<(string Name, Rect Place)> PlacesOf(DiffFindBar bar)
    {
        return
        [
            .. Controls.Select(name => (Name: name, Control: Part<Control>(bar, name)))
                       .Where(part => part.Control.IsEffectivelyVisible)
                       .Select(part => (part.Name, new Rect(
                           part.Control.TranslatePoint(default, bar) ?? throw new InvalidOperationException($"{part.Name} is not in the bar."),
                           part.Control.Bounds.Size))),
        ];
    }

    private static Panel PlaceOfTheCount(DiffFindBar bar)
    {
        return Assert.IsType<Panel>(Part<TextBlock>(bar, CountPart).GetVisualParent());
    }

    private static T Part<T>(DiffFindBar bar, string name)
        where T : Control
    {
        return Assert.Single(bar.GetVisualDescendants().OfType<T>(), part => part.Name == name);
    }

    private static string? FocusedIn(Window window) => (window.FocusManager?.GetFocusedElement() as Control)?.Name;

    private static string Number(int value) => value.ToString("N0", CultureInfo.CurrentCulture);
}
