using System.Reflection;
using Bennewitz.Ninja.AssemblyQuality;
using Bennewitz.Ninja.AssemblyQuality.Rules;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// Where the library and the demo make a colour, a brush or a window, and look a resource up by name: the palette, and
/// the two places that need one, and nowhere else.
/// </summary>
/// <remarks>
/// <para>
/// <c>BNAQ1010</c>, from <c>Bennewitz.Ninja.AssemblyQuality</c> <c>2026.4.1126</c>, turned on by Brian's choice of
/// 2026-12-30, plan 00042. It reads every method body of the compiled assemblies, the compiled markup among them, and
/// writes down what the root <c>AGENTS.md</c>'s §4 held unwritten: <see cref="DiffBrushes"/> is the palette, and the
/// markup that makes a colour is the two palettes and the two dictionaries <c>theme-audit compat</c> writes. The
/// presenter's constructor is the one other place: it makes the selection and the caret transparent and finds its text
/// area's theme.
/// </para>
/// <para>
/// ⭐ <b>One reading.</b> <see cref="ConfinedUseRule.Analyze"/> is <see cref="ConfinedUseRule.Read"/> with the uses that
/// are not allowed made findings, so the gate reads once and takes its findings from that reading, and each mutation
/// of this class pays for one pass rather than two. That is also why the gate is a class of its own: in
/// <c>AssemblyQualityTests</c> every mutation of that class would pay for it.
/// </para>
/// <para>
/// ⚠ <b>A finding is only as good as its controls</b>, the rule's own remark: <c>Inspected</c> counts the bodies read,
/// which a matcher gone blind still reads. So each confinement something uses today has a positive control, a use the
/// reading must list as allowed, in the assembly that makes it. The four nothing uses yet, <c>Color.FromArgb</c>,
/// <c>Color.FromRgb</c>, <c>FindResource</c> and <c>IResourceNode.TryGetResource</c>, are forward cover, and a name of
/// one that resolves to nothing lands in <c>Skipped</c>.
/// </para>
/// <para>
/// ⛔ <b>A window class's constructor chaining to <c>Window</c>'s constructs nothing.</b> The reading lists it as a chain,
/// which is always allowed, and the demo's <c>MainWindow</c> chaining is the windows' control. The demo constructing
/// that <c>MainWindow</c> is a type the scan declares, which the confinement leaves out; any other window is a finding.
/// </para>
/// <para>
/// AgentBaseline's assembly is not read: this project does not reference it, and its one window is its own.
/// </para>
/// </remarks>
public sealed class ConfinementTests
{
    /// <summary>
    /// Well under the method bodies the two assemblies hold, 4,611 on 2026-12-30, because what it guards is a zero: a
    /// reading handed no confinement reads nothing.
    /// </summary>
    private const int BodyFloor = 1000;

    private const string LibraryAssembly = "DiffView.Avalonia";

    private const string DemoAssembly = "DiffView.Demo";

    /// <summary>The palette: the one type whose code makes a colour or a brush.</summary>
    private static readonly string[] PaletteTypes = [typeof(DiffBrushes).FullName!];

    /// <summary>
    /// The markup that makes a colour or a brush: the two palettes, and the two dictionaries <c>theme-audit compat</c>
    /// writes, by the file names their compiled code's symbols give.
    /// </summary>
    private static readonly string[] PaletteMarkup =
    [
        "DiffView.Tokens.axaml",
        "DiffView.Tokens.ColorBlind.axaml",
        "FluentKeys.Semi.axaml",
        "SimpleKeys.Semi.axaml",
    ];

    /// <summary>The presenter's constructor, which makes the selection and the caret transparent and finds its text area's theme.</summary>
    private static readonly string PresenterConstructor = $"{typeof(DiffPanePresenter).FullName}::{ConstructorInfo.ConstructorName}";

    /// <summary>The palette's lookup of each token, with the theme variant.</summary>
    private static readonly string PaletteResolve = $"{typeof(DiffBrushes).FullName}::{nameof(DiffBrushes.Resolve)}";

    private static readonly ConfinedUse SolidBrushes = ConfinedUse.Constructing("Avalonia.Media.SolidColorBrush")
        with { AllowedInTypes = PaletteTypes, AllowedInMarkup = PaletteMarkup };

    private static readonly ConfinedUse ImmutableBrushes = ConfinedUse.Constructing("Avalonia.Media.Immutable.ImmutableSolidColorBrush")
        with { AllowedInTypes = PaletteTypes, AllowedInMarkup = PaletteMarkup };

    private static readonly ConfinedUse ColourParse = ConfinedUse.Member("Avalonia.Media.Color", "Parse")
        with { AllowedInTypes = PaletteTypes, AllowedInMarkup = PaletteMarkup };

    private static readonly ConfinedUse ColourFromArgb = ConfinedUse.Member("Avalonia.Media.Color", "FromArgb")
        with { AllowedInTypes = PaletteTypes, AllowedInMarkup = PaletteMarkup };

    private static readonly ConfinedUse ColourFromRgb = ConfinedUse.Member("Avalonia.Media.Color", "FromRgb")
        with { AllowedInTypes = PaletteTypes, AllowedInMarkup = PaletteMarkup };

    private static readonly ConfinedUse ColourFromUInt32 = ConfinedUse.Member("Avalonia.Media.Color", "FromUInt32")
        with { AllowedInTypes = PaletteTypes, AllowedInMarkup = PaletteMarkup };

    private static readonly ConfinedUse NamedColours = ConfinedUse.AnyMemberOf("Avalonia.Media.Colors")
        with { AllowedInTypes = PaletteTypes, AllowedInMarkup = PaletteMarkup };

    private static readonly ConfinedUse NamedBrushes = ConfinedUse.AnyMemberOf("Avalonia.Media.Brushes")
        with { AllowedInTypes = PaletteTypes, AllowedInMethods = [PresenterConstructor] };

    private static readonly ConfinedUse TryFindLookups = ConfinedUse.Member("Avalonia.Controls.ResourceNodeExtensions", "TryFindResource")
        with { AllowedInMethods = [PaletteResolve, PresenterConstructor] };

    private static readonly ConfinedUse FindLookups = ConfinedUse.Member("Avalonia.Controls.ResourceNodeExtensions", "FindResource")
        with { AllowedInMethods = [PaletteResolve, PresenterConstructor] };

    private static readonly ConfinedUse NodeLookups = ConfinedUse.Member("Avalonia.Controls.IResourceNode", "TryGetResource")
        with { IncludingSubtypes = true, AllowedInMethods = [PaletteResolve, PresenterConstructor] };

    private static readonly ConfinedUse Windows = ConfinedUse.Constructing("Avalonia.Controls.Window")
        with { IncludingSubtypes = true, ExceptTypesTheScanDeclares = true };

    /// <summary>Every confinement, one a line, so that a mutation can take one away.</summary>
    private static readonly ConfinedUse[] Confinements =
    [
        SolidBrushes,
        ImmutableBrushes,
        ColourParse,
        ColourFromArgb,
        ColourFromRgb,
        ColourFromUInt32,
        NamedColours,
        NamedBrushes,
        TryFindLookups,
        FindLookups,
        NodeLookups,
        Windows,
    ];

    [Fact]
    public void Colours_brushes_lookups_and_windows_are_made_only_where_they_are_confined()
    {
        AssemblyScanContext scan = AssemblyScanContext.Of(typeof(SideBySideDiffView).Assembly, typeof(Demo.MainWindow).Assembly);
        Assert.Equal([LibraryAssembly, DemoAssembly], scan.Assemblies.Select(a => a.GetName().Name));

        ConfinedUseReading reading = new ConfinedUseRule(Confinements).Read(scan);

        Assert.True(
            reading.Inspected >= BodyFloor,
            $"BNAQ1010 read {reading.Inspected} method bodies of the library and the demo, under the floor of {BodyFloor}: "
            + "the reading is not reading what it should, and a clean result would mean nothing.");

        // ⛔ Skipped ahead of the controls and the findings: a confinement whose name resolves to nothing, or a body the
        // reader could not read, is a use the reading could not see, and a clean result covers only what it read.
        Assert.True(
            reading.Skipped.Count == 0,
            "BNAQ1010 could not read or decide all of what it was asked about, so a clean result covers only what it read:"
            + Environment.NewLine + string.Join(Environment.NewLine, reading.Skipped.Select(s => "  " + s)));

        // The positive controls, one for each confinement something uses today, each where the reading of 2026-12-30
        // found its uses.
        Assert.True(
            Allows(reading, SolidBrushes, LibraryAssembly),
            Missing(SolidBrushes, LibraryAssembly, "the two palettes and both compat dictionaries"));

        Assert.True(
            Allows(reading, ImmutableBrushes, LibraryAssembly),
            Missing(ImmutableBrushes, LibraryAssembly, "DiffBrushes and both compat dictionaries"));

        Assert.True(
            Allows(reading, ColourParse, LibraryAssembly),
            Missing(ColourParse, LibraryAssembly, "DiffBrushes' static constructor, 29 times"));

        Assert.True(
            Allows(reading, ColourFromUInt32, LibraryAssembly),
            Missing(ColourFromUInt32, LibraryAssembly, "the two palettes and both compat dictionaries"));

        Assert.True(
            Allows(reading, NamedColours, LibraryAssembly),
            Missing(NamedColours, LibraryAssembly, "DiffBrushes' static constructor"));

        Assert.True(
            Allows(reading, NamedBrushes, LibraryAssembly),
            Missing(NamedBrushes, LibraryAssembly, "DiffBrushes and the presenter's constructor"));

        Assert.True(
            Allows(reading, TryFindLookups, LibraryAssembly),
            Missing(TryFindLookups, LibraryAssembly, "DiffBrushes.Resolve and the presenter's constructor"));

        Assert.True(
            Allows(reading, Windows, DemoAssembly),
            Missing(Windows, DemoAssembly, "the demo's MainWindow constructor, chaining to Window's"));

        ConfinedUseMatch[] findings = [.. reading.Uses.Where(u => !u.Allowed)];
        Assert.True(
            findings.Length == 0,
            "Uses outside where they are confined. A colour or a brush is the palette's to make, DiffBrushes in code and "
            + "the two palettes in markup, and a window is one the scan declares. Move each into its place, or allow the "
            + "place here:" + Environment.NewLine
            + string.Join(Environment.NewLine, findings.Select(Describe)));
    }

    /// <summary>Whether the reading lists a use of <paramref name="confinement"/> in <paramref name="assembly"/> that it allows.</summary>
    private static bool Allows(ConfinedUseReading reading, ConfinedUse confinement, string assembly) =>
        reading.Uses.Any(u => ReferenceEquals(u.Confinement, confinement) && u.AssemblyName == assembly && u.Allowed);

    private static string Missing(ConfinedUse confinement, string assembly, string where) =>
        $"BNAQ1010 listed no allowed use of {confinement} in {assembly}, which on 2026-12-30 was made in {where}: the "
        + "confinement's matcher is not seeing what it should, or the use has moved, and a clean result would mean nothing.";

    private static string Describe(ConfinedUseMatch use) =>
        $"  {use.Kind} {use.Member} in {use.AssemblyName}'s {use.Method}"
        + (use.Source is { } source ? $", {source}" : string.Empty)
        + $": outside where {use.Confinement} is confined";
}
