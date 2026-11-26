using System.Globalization;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Serilog;

namespace Bennewitz.Ninja.DiffView.Demo;

/// <summary>
/// Plan 00029: what the demo's user did, written to the demo's own log at <c>Information</c> — the
/// level it keeps — so a bug found by hand can be read back instead of reconstructed.
/// </summary>
/// <remarks>
/// <para>
/// Since plan 00037 the library writes every act on its own surfaces — the panes' clicks and
/// selections, the key map's commands, its menus' choices, the find bar, the copies, the edits, the
/// connector and the map — under <see cref="DiffViewLogCategories.Interaction"/>, which
/// <see cref="DemoLogging"/> raises to the demo's level. This writes only what is the demo's own: the
/// machine, the window, and the demo's menu bar. One act written by two writers would be written twice.
/// </para>
/// <para>
/// Never document text, in any form: names, positions and counts.
/// </para>
/// </remarks>
internal sealed class ActionLog
{
    /// <summary>How long a resize must rest before it is written as one line.</summary>
    internal static readonly TimeSpan Quiet = TimeSpan.FromMilliseconds(500);

    private readonly Window _window;
    private readonly SideBySideDiffView _diff;
    private ITimer? _resize;
    private (int Width, int Height, double Scaling)? _logged;

    /// <summary>Watches the window and its menu bar; the views write their own acts.</summary>
    public ActionLog(Window window, Menu menu, SideBySideDiffView diff)
    {
        _window = window;
        _diff = diff;

        window.Opened += (_, _) => LogWindow();
        window.PropertyChanged += (_, e) =>
        {
            if (e.Property == TopLevel.ClientSizeProperty && window.IsVisible)
            {
                ScheduleWindow();
            }
        };
        window.ScalingChanged += (_, _) => ScheduleWindow();

        // Bubbling up from the item. Avalonia's menu handler toggles a check or radio item before it
        // raises the click, so the state read here is the one the click left.
        menu.AddHandler(MenuItem.ClickEvent, OnMenuClick, RoutingStrategies.Bubble, handledEventsToo: true);
    }

    /// <summary>The side-by-side view's clock: the system's in the demo, a test's hand-advanced one under test.</summary>
    private TimeProvider Clock => _diff.TimeProvider;

    /// <summary>The machine, once, beside the flags line: its host name — never an address — its OS and its runtime.</summary>
    public static void LogMachine()
    {
        Log.Information(
            "[App.Host] machine=\"{Machine}\" os=\"{Os}\" runtime=\"{Runtime}\"",
            Environment.MachineName, RuntimeInformation.OSDescription, RuntimeInformation.FrameworkDescription);
    }

    private void ScheduleWindow()
    {
        _resize?.Dispose();
        _resize = Clock.CreateTimer(
            _ => Dispatcher.UIThread.Post(() =>
            {
                _resize?.Dispose();
                _resize = null;
                LogWindow();
            }),
            state: null,
            Quiet,
            Timeout.InfiniteTimeSpan);
    }

    /// <summary>The window's size and scaling, when they differ from the last written: opening lays the window out, which is not a resize.</summary>
    private void LogWindow()
    {
        (int Width, int Height, double Scaling) now = (
            (int)Math.Round(_window.ClientSize.Width),
            (int)Math.Round(_window.ClientSize.Height),
            _window.RenderScaling);
        if (now == _logged)
        {
            return;
        }

        _logged = now;
        Log.Information(
            "[App.Window] width={Width} height={Height} scaling={Scaling}",
            now.Width, now.Height, now.Scaling.ToString("0.##", CultureInfo.InvariantCulture));
    }

    private static void OnMenuClick(object? sender, RoutedEventArgs e)
    {
        if (e.Source is not MenuItem item)
        {
            return;
        }

        string path = string.Join(" ▸ ", PathOf(item));
        if (item.ToggleType == MenuItemToggleType.None)
        {
            Log.Information("[Menu.Click] path=\"{Path}\"", path);
        }
        else
        {
            Log.Information("[Menu.Click] path=\"{Path}\" checked={Checked}", path, item.IsChecked);
        }
    }

    /// <summary>The headers from the menu bar down to <paramref name="item"/>, without their access-key markers.</summary>
    private static IEnumerable<string> PathOf(MenuItem item)
    {
        Stack<string> headers = new();
        for (StyledElement? at = item; at is MenuItem menuItem; at = menuItem.Parent)
        {
            headers.Push(Unmarked(menuItem.Header?.ToString()) ?? string.Empty);
        }

        return headers;
    }

    private static string? Unmarked(string? header) => header?.Replace("_", string.Empty, StringComparison.Ordinal);
}
