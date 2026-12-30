using Bennewitz.Ninja.XamlQuality;
using Bennewitz.Ninja.XamlQuality.Rules;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// Three things that build and then fail without a word: a binding Avalonia's XAML compiler does not check, a lookup
/// of a resource that varies by theme which passes no theme variant, and a dictionary entry that is a
/// <c>&lt;DynamicResource&gt;</c>.
/// </summary>
/// <remarks>
/// <para>
/// <c>BNXQ1012</c> and <c>BNXQ1021</c>, from <c>Bennewitz.Ninja.XamlQuality</c> <c>2026.4.1216</c>: the two of that
/// release's ten new rules with something in this repository to read, turned on by Brian's choice of 2026-12-23,
/// open item 64. The other eight read nothing here and stay off.
/// </para>
/// <para>
/// ⭐ <b>A compiled binding's wrong path fails the build; one the compiler does not check fails as a warning in a
/// running application's log</b>, which nobody reads. A <c>{ReflectionBinding}</c> is not checked, nor a
/// <c>{Binding}</c> that <c>x:CompileBindings="False"</c> reaches. A plain <c>{Binding}</c> with no directive
/// around it is taken as compiled, which holds here because the root <c>Directory.Build.props</c> sets
/// <c>AvaloniaUseCompiledBindingsByDefault</c>. The one binding with a path in the repository's markup is the review
/// window's outcome band, which shows itself while <c>OutcomeText</c> has text.
/// </para>
/// <para>
/// ⭐ <b>A lookup with no variant never finds a key that markup defines only in a variant's theme dictionary</b>,
/// in any variant, so a caller with a fallback draws that one colour in both. The rule reads lookups from compiled
/// code where the key is a literal, so it sees the presenter's lookup of
/// <see cref="DiffPanePresenter.TextAreaThemeKey"/>, defined outside any variant and so found, and not
/// <c>DiffBrushes.Resolve</c>'s, whose keys come from its table and which passes <c>ActualThemeVariant</c>. A key
/// defined in <c>Default</c>'s dictionary as well as a variant's, as every token of <c>DiffView.Tokens.axaml</c> is,
/// is one a lookup with no variant may find as another variant's value, and the rule names it in
/// <see cref="XamlRuleResult.Skipped"/>.
/// </para>
/// <para>
/// ⛔ <b><c>.WithAssemblies(…)</c> is not optional for <c>BNXQ1021</c>, and its absence is silent</b>: handed no
/// assemblies it reads no code, inspects nothing and reports clean, which the floor is there to notice. It is handed
/// the library's assembly, where both lookups are, and the demo's, a host whose code may come to look a token up.
/// AgentBaseline's is not one this project references, and its code looks no resource up by name.
/// </para>
/// <para>
/// ⭐ <b><c>&lt;DynamicResource x:Key="B" ResourceKey="T"/&gt;</c> builds, and a <c>{DynamicResource B}</c> that takes
/// it throws <c>InvalidCastException</c></b>, where a <c>{StaticResource B}</c> is drawn in <c>T</c>'s colour.
/// <c>BNXQ1022</c>, from <c>2026.4.1224</c>, turned on by Brian's choice of 2026-12-30, plan 00042. Every entry it reads
/// here is an alias of a compat dictionary, which <c>theme-audit compat</c> writes as a <c>&lt;StaticResource&gt;</c>,
/// so the gate holds what the tool writes as well as what is written by hand.
/// </para>
/// </remarks>
public sealed class SilentFailureTests
{
    /// <summary>The bindings with a path in the repository's markup: the review window's outcome band's one.</summary>
    /// <remarks>
    /// ⛔ <b>A floor at the population</b>, as <see cref="TooltipCoverageTests"/>' are. A binding taken away trips it as
    /// surely as markup the scan stopped reaching, so the floor moves in the change that takes one away.
    /// </remarks>
    private const int BindingFloor = 1;

    /// <summary>The lookups by a literal key the scanned markup defines: the presenter's of its text area's theme.</summary>
    /// <remarks>A floor of the same kind as <see cref="BindingFloor"/>.</remarks>
    private const int LookupFloor = 1;

    /// <summary>
    /// Well under the entries naming another key that the scanned markup holds: 1,059 on 2026-12-30, 1,019 in the
    /// Fluent compat dictionary and 40 in the Simple one, and none written by hand.
    /// </summary>
    /// <remarks>
    /// ⛔ <b>Not a floor at the population</b>, as <see cref="BindingFloor"/> is, because <c>theme-audit compat</c> rewrites
    /// those dictionaries with every theme release. What it guards is a zero, a scan with nothing to read, as
    /// <c>AssemblyQualityTests</c>' shadow floor does; and it is over the Simple dictionary's 40, so a scan that stopped
    /// reading the Fluent one trips it too.
    /// </remarks>
    private const int EntryFloor = 200;

    [Fact]
    public void No_markup_asks_for_a_binding_the_compiler_does_not_check()
    {
        XamlRuleResult result = new UncheckedBindingRule().Analyze(XamlScanContext.Load(RepoPaths.Source("src")));

        Assert.True(
            result.Inspected >= BindingFloor,
            $"BNXQ1012 inspected {result.Inspected} bindings in the repository's markup, which holds {BindingFloor}: the "
            + "scan is not reading what it should, and a clean result would mean nothing.");

        Assert.True(
            result.Findings.Count == 0,
            "Bindings the XAML compiler does not check, so a wrong path in one builds and shows only as a warning in a "
            + "running application's log. Make each a compiled binding:" + Environment.NewLine
            + string.Join(Environment.NewLine, result.Findings.Select(f => "  " + f)));
    }

    [Fact]
    public void Every_lookup_by_name_of_a_resource_that_varies_by_theme_passes_the_theme_variant()
    {
        XamlRuleResult result = new VariantlessLookupRule().Analyze(
            XamlScanContext.Load(RepoPaths.Source("src"))
                .WithAssemblies(typeof(SideBySideDiffView).Assembly, typeof(Demo.MainWindow).Assembly));

        // ⛔ Skipped FIRST. A lookup with no variant of a key defined in Default's dictionary or outside every
        // variant's, as well as in a variant's, may find another variant's value, and a lookup the rule could not
        // decide is not one it found sound.
        Assert.True(
            result.Skipped.Count == 0,
            "BNXQ1021 could not decide some lookups: a key defined in a variant's theme dictionary and outside one, or "
            + "in Default's, which a lookup with no variant may find as another variant's value, or a type whose code "
            + "it could not read. Pass ActualThemeVariant to each:" + Environment.NewLine
            + string.Join(Environment.NewLine, result.Skipped.Select(s => "  " + s)));

        Assert.True(
            result.Inspected >= LookupFloor,
            $"BNXQ1021 inspected {result.Inspected} lookups by name, where the library holds {LookupFloor}: the scan is "
            + "not reading what it should, and with no assemblies it reads no code at all, so a clean result would mean "
            + "nothing.");

        Assert.True(
            result.Findings.Count == 0,
            "Lookups with no theme variant of a key markup defines only in variants' theme dictionaries, which such a "
            + "lookup never searches, so it finds nothing in any variant. Pass ActualThemeVariant:" + Environment.NewLine
            + string.Join(Environment.NewLine, result.Findings.Select(f => "  " + f)));
    }

    [Fact]
    public void No_dictionary_entry_is_a_dynamic_resource()
    {
        XamlRuleResult result = new DynamicResourceEntryRule().Analyze(XamlScanContext.Load(RepoPaths.Source("src")));

        Assert.True(
            result.Inspected >= EntryFloor,
            $"BNXQ1022 inspected {result.Inspected} entries naming another key in the repository's markup, which holds "
            + $"about a thousand in its compat dictionaries, under the floor of {EntryFloor}: the scan is not reading what "
            + "it should, and a clean result would mean nothing.");

        Assert.True(
            result.Findings.Count == 0,
            "Dictionary entries that are a DynamicResource, which build, and which a {DynamicResource} taking them throws "
            + "InvalidCastException for. Write each as a <StaticResource>, which both take:" + Environment.NewLine
            + string.Join(Environment.NewLine, result.Findings.Select(f => "  " + f)));
    }
}
