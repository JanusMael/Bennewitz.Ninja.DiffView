using System.Globalization;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Logging;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Media;
using Bennewitz.Ninja.DiffView;
using Bennewitz.Ninja.DiffView.Tests;
using Semi.Avalonia;

// Avalonia tests share one dispatcher; xunit.runner.json in this project turns collection
// parallelization off so they run serially.
[assembly: AvaloniaTestApplication(typeof(HeadlessTestApp))]

// The isolation every test here has always run under, stated as BNCQ3004 asks: ordinary tests share this assembly
// with the headless ones, and PerAssembly would hand them all one application. Plan 00040 kept it, and what it lets
// happen to a test that is starting is what ClaimingTheUiThreadFirst below is for.
[assembly: AvaloniaTestIsolation(AvaloniaTestIsolationLevel.PerTest)]

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// The application every headless test runs under: Semi as the base theme (the intended host's),
/// the DiffView styles on top, Skia rendering so frames can be captured, the bundled monospace
/// font as the default family so frames are deterministic, and Avalonia's logger routed into
/// <see cref="TestLogSink"/> so a binding warning can fail a test.
/// </summary>
public sealed class HeadlessTestApp : Application
{
    public override void Initialize()
    {
        Styles.Add(new SemiTheme { Locale = CultureInfo.GetCultureInfo("en-US") });
        Styles.Add(new StyleInclude(new Uri("avares://DiffView.Avalonia.Tests/")) { Source = DiffViewResources.ThemeUri });
        // The panes' font token, overridden with the bundled font: application resources beat
        // the theme include's, so rendered frames never depend on the machine's installed fonts.
        Resources[DiffViewResources.MonospaceFontFamilyKey] = new FontFamily(TestFonts.MonoFamilyName);
        // No test window opens a tooltip: one waits on the real clock and, drawn over the window, takes a click.
        Styles.Add(HeadlessToolTips.Off());
    }

    /// <summary>
    /// The UI culture every test resolves text in. Pinned for the same reason the theme's
    /// <c>Locale</c> is: once the library ships satellite assemblies, an assertion of English text
    /// is an assertion about the machine unless something says otherwise — green on an English CI
    /// box and red on a German desk. A test that wants a locale asks for it through
    /// <see cref="DiffViewStrings.Override"/>.
    /// </summary>
    /// <remarks>
    /// <c>DIFFVIEW_TEST_UI_CULTURE</c> overrides it, which is how CI runs the suite a second time
    /// under a culture the library ships. A test that fails only under that leg was asserting
    /// English without pinning, and is invisible on an English runner.
    /// </remarks>
    public static readonly CultureInfo TextCulture =
        CultureInfo.GetCultureInfo(Environment.GetEnvironmentVariable("DIFFVIEW_TEST_UI_CULTURE") ?? "en-US");

    public static AppBuilder BuildAvaloniaApp()
    {
        Logger.Sink = TestLogSink.Instance;
        CultureInfo.DefaultThreadCurrentUICulture = TextCulture;
        CultureInfo.CurrentUICulture = TextCulture;

        return AppBuilder.Configure<HeadlessTestApp>()
                         .UseSkia()
                         .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
                         .With(new FontManagerOptions
                         {
                             DefaultFamilyName = TestFonts.MonoFamilyName,
                             FontFallbacks = [new FontFallback { FontFamily = new FontFamily(TestFonts.MonoFamilyName) }],
                         })
                         .ClaimingTheUiThreadFirst();
    }
}

/// <summary>The bundled font, addressed through this assembly's resources.</summary>
internal static class TestFonts
{
    public const string MonoFamilyName = "avares://DiffView.Avalonia.Tests/Fonts#DejaVu Sans Mono";
}
