using Avalonia;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Bennewitz.Ninja.DiffView.Tests.Presenter;

namespace Bennewitz.Ninja.DiffView.Tests.Composite;

/// <summary>
/// Open item 58: the connector draws, and takes clicks, in its own column alone, however far up a change runs.
/// </summary>
/// <remarks>
/// A change that begins above the view has a polygon that does too, and nothing clipped it. It ran on up over the find
/// bar and the header, and a click on either of them there was the connector's.
/// </remarks>
public sealed class ConnectorClipTests
{
    /// <summary>Rows of the fixture's one change: scrolled halfway through it, more of them are above the panes than the find bar and the header are tall.</summary>
    private const int ChangedRows = 40;

    private const int RowsBefore = 5;

    [AvaloniaFact]
    public async Task Scrolling_into_a_tall_change_draws_nothing_above_the_panes()
    {
        using CompositeHost host = await WithOneTallChange();
        host.View.OpenFind();
        CompositeHost.Layout();

        // The query box's own caret comes and goes, and it is in the rows this compares.
        host.Left.TextArea.Focus();
        PixelRect above = AboveTheConnector(host);
        using WriteableBitmap before = host.Capture();
        ScrollHalfwayThroughTheChange(host);
        using WriteableBitmap after = host.Capture();

        int x = above.X + above.Width / 2;
        Assert.True(
            PixelProbe.At(before, x, above.Bottom + 1) != PixelProbe.At(after, x, above.Bottom + 1),
            "The change is not drawn at the top of the connector either, so finding nothing above it proves nothing.");

        int changed = 0;
        for (int y = above.Y; y < above.Bottom; y++)
        {
            for (int column = above.X; column < above.Right; column++)
            {
                changed += PixelProbe.At(before, column, y) == PixelProbe.At(after, column, y) ? 0 : 1;
            }
        }

        Assert.True(changed == 0, $"{changed} of the {above.Width * above.Height} pixels above the connector changed as the panes scrolled into the change.");
    }

    [AvaloniaFact]
    public async Task A_click_on_the_header_is_not_the_connectors_while_a_tall_change_is_half_scrolled_past()
    {
        using CompositeHost host = await WithOneTallChange();
        ScrollHalfwayThroughTheChange(host);

        // A click lands on what the last frame drew.
        host.Capture().Dispose();
        PixelRect above = AboveTheConnector(host);
        Assert.Equal(-1, host.View.CurrentChangeIndex);
        int x = above.X + above.Width / 2;

        Click(host, new Point(x, above.Y + above.Height / 2));
        Assert.True(host.View.CurrentChangeIndex == -1, "A click on the header made the change scrolled past it the current one.");

        // The same click below the header's edge is in the connector, and on that change.
        Click(host, new Point(x, above.Bottom + 4));
        Assert.Equal(0, host.View.CurrentChangeIndex);
    }

    private static async Task<CompositeHost> WithOneTallChange()
    {
        string[] lines = [.. Enumerable.Range(0, RowsBefore + ChangedRows + 60).Select(i => $"line {i}")];
        string left = string.Join('\n', lines);
        string right = string.Join('\n', lines.Select((line, i) => i >= RowsBefore && i < RowsBefore + ChangedRows ? line.ToUpperInvariant() : line));
        CompositeHost host = new(width: 900, height: 400);
        host.Show();
        await host.LoadAsync(left, right);
        Assert.Equal(ChangedRows, Assert.Single(host.View.Document!.Blocks).ModifiedCount);
        return host;
    }

    private static void ScrollHalfwayThroughTheChange(CompositeHost host)
    {
        PixelRect above = AboveTheConnector(host);
        double hidden = ChangedRows / 2 * host.Left.TextArea.TextView.DefaultLineHeight;
        Assert.True(hidden > above.Height, $"{hidden:0.#} px of the change are scrolled past, which is not as far up as the top of the view.");
        PresenterHost.ScrollTo(host.Left, RowsBefore * host.Left.TextArea.TextView.DefaultLineHeight + hidden);
        CompositeHost.Layout();
    }

    /// <summary>The connector's column from the top of the window down to the connector: the header, and the find bar while it is open.</summary>
    private static PixelRect AboveTheConnector(CompositeHost host)
    {
        ChangeConnectorGutter gutter = host.View.Gutter!;
        Point top = gutter.TranslatePoint(default, host.Window) ?? throw new InvalidOperationException("The connector is not in the window.");
        return new PixelRect((int)top.X, 0, (int)gutter.Bounds.Width, (int)top.Y);
    }

    private static void Click(CompositeHost host, Point at)
    {
        host.Window.MouseDown(at, MouseButton.Left);
        host.Window.MouseUp(at, MouseButton.Left);
        CompositeHost.Layout();
    }
}
