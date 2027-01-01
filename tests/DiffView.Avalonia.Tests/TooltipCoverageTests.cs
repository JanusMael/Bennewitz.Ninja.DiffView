using Bennewitz.Ninja.XamlQuality;
using Bennewitz.Ninja.XamlQuality.Rules;

namespace Bennewitz.Ninja.DiffView.Tests;

/// <summary>
/// Every button and every other input control the repository writes in markup carries a tooltip: Brian's rule,
/// held here since 2026-11-10, when the review window was found with seven buttons and not one tooltip. And every
/// tooltip the markup places above or below its control sets how far from it the tooltip opens.
/// </summary>
/// <remarks>
/// <para>
/// <c>BNXQ1011</c>, from <c>Bennewitz.Ninja.XamlQuality</c> <c>2026.4.1111</c>, which Inspections shipped on this
/// repository's asking and which took over from this class's own scan of the markup in open item 40. It reads the
/// seventeen input controls that scan read, by local name, and leaves out a <c>MenuItem</c>, whose header is its
/// label. A tooltip counts in any framework's spelling, as an attribute or as a property element that sets
/// something, and a blank one is reported as empty, which the scan it replaced passed. A control in a
/// <c>ControlTheme</c>'s template is checked where it is written, which is where every input control of the
/// library's is.
/// </para>
/// <para>
/// ⭐ <b>A tooltip placed above its control opens over it unless it sets its offset</b>: Avalonia's
/// <c>ToolTip.VerticalOffset</c> is 20 unless set, which is made for a tip at the pointer and moves a tip placed
/// <c>Top</c> down by 20 pixels, over the control, where it takes the press meant for what it covers; one placed
/// <c>Bottom</c> does the same at the window's lower edge, which turns it up. <c>BNXQ1023</c>, from
/// <c>2026.4.1230</c>, a gate by Brian's choice of 2026-12-31, open item 75. No tooltip in the repository's markup is
/// placed at all today, so the gate counts none, and a second test hands the rule markup of its own with one it must
/// find, because a rule that reads nothing here would pass here whatever it had stopped doing.
/// </para>
/// <para>
/// ⛔ <b>Only markup.</b> A control built in code, or a tooltip set or placed in code, is not seen, as it was not
/// before.
/// </para>
/// </remarks>
public sealed class TooltipCoverageTests
{
    /// <summary>
    /// The input controls in the library's markup: its find bar's, its status strip's and each view's banner action.
    /// </summary>
    /// <remarks>
    /// ⛔ <b>A floor at the population, as the scan this class held set it.</b> A control taken away trips it as
    /// surely as markup the scan stopped reaching, so the floor moves in the change that takes one away.
    /// </remarks>
    private const int LibraryFloor = 15;

    /// <summary>
    /// The review window's nine buttons: a floor of the same kind as <see cref="LibraryFloor"/>. Its theme button is a
    /// tenth, AppServices', whose tooltip is set in code and is asserted over the window itself, in
    /// <c>StartupTests</c>.
    /// </summary>
    private const int BaselineFloor = 9;

    /// <summary>
    /// The markup files under <c>src</c>: the library's twelve, the demo's two and the review window's one, on
    /// 2026-12-31. A floor of the same kind as <see cref="LibraryFloor"/>, which is what stands between
    /// <see cref="PlacedTooltips"/>' zero and a scan that reads nothing.
    /// </summary>
    private const int MarkupFiles = 15;

    /// <summary>
    /// The tooltips the repository's markup places, to any side: none. The rule inspects every placement it can
    /// decide and reports one above or below its control that sets no offset.
    /// </summary>
    /// <remarks>
    /// ⚠ <b>The count is pinned, not a floor.</b> A tooltip placed anywhere raises it, and the change that places one
    /// sets its offset where it opens above or below, and the count, together.
    /// </remarks>
    private const int PlacedTooltips = 0;

    /// <summary>
    /// What the rule must find when it is handed a tooltip placed over its control: one placed <c>Top</c> with no
    /// offset, its finding; one placed <c>Bottom</c> with an offset of 0; and one placed to a side, which opens clear of
    /// its control either way. It inspects all three and reports the first.
    /// </summary>
    private const string PlacedMarkup = """
        <UserControl xmlns="https://github.com/avaloniaui">
          <StackPanel>
            <Button Content="over" ToolTip.Tip="Opens over the button" ToolTip.Placement="Top" />
            <Button Content="clear" ToolTip.Tip="Opens clear of the button" ToolTip.Placement="Bottom" ToolTip.VerticalOffset="0" />
            <Button Content="beside" ToolTip.Tip="Opens beside the button" ToolTip.Placement="Right" />
          </StackPanel>
        </UserControl>
        """;

    /// <summary>The line of <see cref="PlacedMarkup"/> holding the tooltip placed over its control.</summary>
    private const int PlacedOverLine = 3;

    [Fact]
    public void Every_input_control_the_repository_writes_in_markup_carries_a_tooltip()
    {
        // ⛔ Each subject is derived from the one root, and the three account for the whole scan, as in
        // AccessibilityCoverageTests: a floor is satisfied by a subject that has swallowed the scan, and the
        // accounting below is false of one.
        XamlScanContext all = XamlScanContext.Load(RepoPaths.Source("src"));
        InputTooltipRule rule = new();
        XamlRuleResult result = rule.Analyze(all);

        // ⛔ Skipped FIRST. A control with no tooltip of its own that a style or a theme in the scan may give one is
        // named there rather than checked, and a tooltip a selector may or may not deliver is not one to count on.
        Assert.True(
            result.Skipped.Count == 0,
            "BNXQ1011 found input controls with no tooltip of their own that a style or a theme may give one, which "
            + "markup cannot decide, so it could not check them. Give each a tooltip of its own:" + Environment.NewLine
            + string.Join(Environment.NewLine, result.Skipped.Select(s => "  " + s)));

        int library = rule.Analyze(XamlScanContext.Load(Path.Combine(all.Root, "DiffView.Avalonia"))).Inspected;
        Assert.True(
            library >= LibraryFloor,
            $"BNXQ1011 inspected {library} input controls in the library's markup, which holds {LibraryFloor}: the scan "
            + "is not reading what it should, and a clean result would mean nothing.");

        int baseline = rule.Analyze(XamlScanContext.Load(Path.Combine(all.Root, "AgentBaseline"))).Inspected;
        Assert.True(
            baseline >= BaselineFloor,
            $"BNXQ1011 inspected {baseline} input controls in the review window's markup, which holds {BaselineFloor}: "
            + "the scan is not reading what it should, and a clean result would mean nothing.");

        int demo = rule.Analyze(XamlScanContext.Load(Path.Combine(all.Root, "DiffView.Demo"))).Inspected;
        Assert.True(
            library + demo + baseline == result.Inspected,
            $"The library's {library} input controls, the demo's {demo} and the review window's {baseline} do not "
            + $"account for the {result.Inspected} the whole scan inspected. More means one subject has swallowed "
            + "another, which no floor can see; fewer means markup under src that no subject holds, which wants a "
            + "subject and a floor of its own.");

        Assert.True(
            result.Findings.Count == 0,
            "Input controls with no tooltip, or an empty one, so nothing tells the person pointing at them what they "
            + "do:" + Environment.NewLine
            + string.Join(Environment.NewLine, result.Findings.Select(f => "  " + f)));
    }

    [Fact]
    public void Every_tooltip_placed_above_or_below_its_control_sets_its_offset()
    {
        XamlScanContext all = XamlScanContext.Load(RepoPaths.Source("src"));
        XamlRuleResult result = new TooltipOffsetRule().Analyze(all);

        Assert.True(
            all.Files.Count >= MarkupFiles,
            $"The scan of src holds {all.Files.Count} markup files, where the repository holds {MarkupFiles}: it is not "
            + "reading what it should, and the count of placed tooltips below would be zero whatever the markup held.");

        // ⛔ Skipped FIRST, as BNXQ1011's. A placement markup does not evaluate, or one whose offset a style elsewhere in
        // the scan may give, is named there rather than checked.
        Assert.True(
            result.Skipped.Count == 0,
            "BNXQ1023 could not decide some tooltips placed above or below their controls: a placement markup does not "
            + "evaluate, or an offset a style may or may not give. Set the placement and ToolTip.VerticalOffset on the "
            + "control itself:" + Environment.NewLine
            + string.Join(Environment.NewLine, result.Skipped.Select(s => "  " + s)));

        Assert.True(
            result.Findings.Count == 0,
            "Tooltips placed above or below their controls with no ToolTip.VerticalOffset, whose default of 20 moves each "
            + "over its control, where it takes the press meant for what it covers. Set ToolTip.VerticalOffset=\"0\":"
            + Environment.NewLine + string.Join(Environment.NewLine, result.Findings.Select(f => "  " + f)));

        Assert.True(
            result.Inspected == PlacedTooltips,
            $"BNXQ1023 inspected {result.Inspected} placed tooltips in the repository's markup, where it places "
            + $"{PlacedTooltips}. One was placed: raise the count with it, and where it opens above or below its control, "
            + "give it its offset.");
    }

    [Fact]
    public void The_offset_rule_finds_a_tooltip_placed_over_its_control()
    {
        DirectoryInfo scan = Directory.CreateTempSubdirectory("diffview-tooltip-offset-");
        try
        {
            File.WriteAllText(Path.Combine(scan.FullName, "Placed.axaml"), PlacedMarkup);
            XamlRuleResult result = new TooltipOffsetRule().Analyze(XamlScanContext.Load(scan.FullName));

            Assert.True(
                result.Inspected == 3,
                $"BNXQ1023 inspected {result.Inspected} of the three tooltips the markup places: it no longer reads the "
                + "placements it was adopted for.");

            Assert.True(
                result.Findings is [{ Line: PlacedOverLine }],
                $"BNXQ1023 should find the one tooltip placed over its button, at line {PlacedOverLine}, and found "
                + $"{result.Findings.Count}:" + Environment.NewLine
                + string.Join(Environment.NewLine, result.Findings.Select(f => "  " + f)));
        }
        finally
        {
            scan.Delete(recursive: true);
        }
    }
}
