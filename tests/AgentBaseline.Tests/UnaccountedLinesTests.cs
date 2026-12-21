namespace Bennewitz.Ninja.AgentBaseline.Tests;

/// <summary>
/// Open item 51: the lines a baseline holds that the seed with this run's decisions made to it does not, and the lines
/// that holds and the baseline does not, which a save reports because an edit by hand, or a copy made with the view's
/// arrows, records nothing.
/// </summary>
/// <remarks>
/// Each test that asserts a line is <i>not</i> listed has another asserting that the reading lists something, in the
/// same test or beside it: a reading that lists nothing would pass every one of the first kind.
/// </remarks>
public sealed class UnaccountedLinesTests
{
    private const string One = "## One\n\nAlpha and beta,\nas the seed wraps them.";

    private const string Two = "## Two\n\nBeta.";

    private const string Closer = "### Closer\n\nGamma.";

    private const string Three = "## Three\n\nDelta.";

    private const string TwoTaken = "## Two\n\nBeta, as machine 1 has it.\n\nAnd a second rule.";

    /// <summary>The seed: One's heading at line 3, Two's at 8, Two / Closer's at 12 and Three's at 16.</summary>
    private static readonly string Seed = Doc("# Rules", One, Two, Closer, Three);

    /// <summary><paramref name="passages"/> with a blank line between each two, and a line ending last.</summary>
    private static string Doc(params string[] passages) => string.Join("\n\n", passages) + "\n";

    private static SectionDecision Decided(DecisionKind kind, string path, string content) =>
        new(kind, new SectionIdentity(path, SectionIdentity.HashOf(content)), kind == DecisionKind.Dropped ? null : "machine 1", kind == DecisionKind.Taken ? content : null);

    /// <summary>The lines gained, each as its number, its section and its text, so a failure reads as the report would.</summary>
    private static string[] Listed(string baseline, params SectionDecision[] made) => ListedOver(Seed, baseline, made);

    private static string[] ListedOver(string seed, string baseline, params SectionDecision[] made) =>
        [.. UnaccountedLines.In(baseline, seed, made).Gained.Select(l => $"{l.Number} {l.HeadingPath ?? "(above)"}: {l.Text}")];

    /// <summary>The lines lost, each as its section and its text.</summary>
    private static string[] Lost(string baseline, params SectionDecision[] made) => LostOver(Seed, baseline, made);

    private static string[] LostOver(string seed, string baseline, params SectionDecision[] made) =>
        [.. UnaccountedLines.In(baseline, seed, made).Lost.Select(l => $"{l.HeadingPath ?? "(above)"}: {l.Text}")];

    [Fact]
    public void A_line_put_into_a_section_is_listed_with_its_number_and_its_section_and_no_other_is()
    {
        Assert.Empty(Listed(Seed));

        string baseline = Doc("# Rules", One, Two + "\n\nTyped.", Closer + "\n\nTyped as well.", Three);
        Assert.Equal(["12 Two: Typed.", "18 Two / Closer: Typed as well."], Listed(baseline));
        Assert.Empty(Lost(baseline));
    }

    [Fact]
    public void A_line_deleted_from_a_section_is_listed_as_lost_under_it_and_nothing_as_gained()
    {
        Assert.Empty(Lost(Seed));

        string baseline = Doc("# Rules", One, Two, Closer, "## Three");
        Assert.Equal(["Three: Delta."], Lost(baseline));
        Assert.Empty(Listed(baseline));
    }

    [Fact]
    public void A_line_changed_by_a_word_is_listed_both_ways()
    {
        string baseline = Doc("# Rules", One, "## Two\n\nBeta, changed.", Closer, Three);

        Assert.Equal(["10 Two: Beta, changed."], Listed(baseline));
        Assert.Equal(["Two: Beta."], Lost(baseline));
    }

    [Fact]
    public void A_take_accounts_for_the_lines_it_brought_and_not_for_one_typed_among_them()
    {
        string taken = Doc("# Rules", One, TwoTaken, Closer, Three);
        SectionDecision take = Decided(DecisionKind.Taken, "Two", TwoTaken);

        // The same text with no decision behind it, as an arrow would have copied it.
        Assert.Equal(["10 Two: Beta, as machine 1 has it.", "12 Two: And a second rule."], Listed(taken));
        Assert.Equal(["Two: Beta."], Lost(taken));
        Assert.Empty(Listed(taken, take));
        Assert.Empty(Lost(taken, take));

        Assert.Equal(
            ["12 Two: And a second rule, edited."],
            Listed(taken.Replace("a second rule.", "a second rule, edited.", StringComparison.Ordinal), take));
    }

    [Fact]
    public void A_section_taken_that_the_seed_lacks_is_accounted_for()
    {
        const string four = "## Four\n\nEpsilon.";
        string baseline = Doc("# Rules", One, Two, Closer, Three, four);

        Assert.Equal(["20 Four: ## Four", "22 Four: Epsilon."], Listed(baseline));
        Assert.Empty(Listed(baseline, Decided(DecisionKind.Taken, "Four", four)));
        Assert.Empty(Lost(baseline, Decided(DecisionKind.Taken, "Four", four)));
    }

    [Fact]
    public void Of_two_takes_of_one_section_the_later_accounts_for_what_stands()
    {
        const string second = "## Two\n\nBeta, as machine 2 has it.";
        SectionDecision[] made = [Decided(DecisionKind.Taken, "Two", TwoTaken), Decided(DecisionKind.Taken, "Two", second)];

        Assert.Empty(Listed(Doc("# Rules", One, second, Closer, Three), made));
        Assert.Equal(
            ["10 Two: Beta, as machine 1 has it.", "12 Two: And a second rule."],
            Listed(Doc("# Rules", One, TwoTaken, Closer, Three), made));
    }

    [Fact]
    public void A_take_undone_lists_what_it_had_replaced_as_gained_and_what_it_brought_as_lost()
    {
        SectionDecision take = Decided(DecisionKind.Taken, "Two", TwoTaken);

        Assert.Equal(["10 Two: Beta."], Listed(Seed, take));
        Assert.Equal(["Two: Beta, as machine 1 has it.", "Two: And a second rule."], Lost(Seed, take));
    }

    [Fact]
    public void A_version_left_accounts_for_nothing_so_its_lines_copied_in_are_listed()
    {
        string baseline = Doc("# Rules", One, TwoTaken, Closer, Three);
        SectionDecision left = Decided(DecisionKind.Rejected, "Two", TwoTaken);

        Assert.Equal(["10 Two: Beta, as machine 1 has it.", "12 Two: And a second rule."], Listed(baseline, left));
        Assert.Equal(["Two: Beta."], Lost(baseline, left));
    }

    [Fact]
    public void A_section_dropped_and_typed_back_is_listed_whole()
    {
        SectionDecision dropped = Decided(DecisionKind.Dropped, "Three", Three);

        Assert.Empty(Listed(Doc("# Rules", One, Two, Closer), dropped));
        Assert.Equal(["16 Three: ## Three", "18 Three: Delta."], Listed(Seed, dropped));
        Assert.Empty(Lost(Seed, dropped));
    }

    [Fact]
    public void A_section_deleted_with_no_drop_is_listed_whole_as_lost_and_with_a_drop_nothing_is()
    {
        string baseline = Doc("# Rules", One, Two, Closer);

        Assert.Equal(["Three: ## Three", "Three: Delta."], Lost(baseline));
        Assert.Empty(Listed(baseline));
        Assert.Empty(Lost(baseline, Decided(DecisionKind.Dropped, "Three", Three)));
    }

    [Fact]
    public void A_paragraph_whose_lines_break_otherwise_is_not_listed_even_beside_one_that_is_new()
    {
        const string joined = "## One\n\nAlpha and beta, as the seed wraps them.";

        // Joined alone, One is the version it was and is not compared at all; with a line typed under it, it is
        // compared, each way.
        string typed = Doc("# Rules", joined + "\n\nTyped.", Two, Closer, Three);
        Assert.Empty(Listed(Doc("# Rules", joined, Two, Closer, Three)));
        Assert.Equal(["7 One: Typed."], Listed(typed));
        Assert.Empty(Lost(typed));
    }

    [Fact]
    public void A_list_items_second_line_set_in_otherwise_is_the_version_it_was()
    {
        string seed = Doc("# Rules", "## Two\n\n- Beta and\n  gamma.");

        Assert.Empty(ListedOver(seed, Doc("# Rules", "## Two\n\n- Beta and\ngamma.")));
        Assert.Equal(["6 Two: delta."], ListedOver(seed, Doc("# Rules", "## Two\n\n- Beta and\ndelta.")));
    }

    [Fact]
    public void A_heading_renamed_by_hand_is_one_line_each_way_and_the_section_under_it_none()
    {
        string baseline = Doc("# Rules", One, "## Two, renamed\n\nBeta.", Closer, Three);

        Assert.Equal(["8 Two, renamed: ## Two, renamed"], Listed(baseline));
        Assert.Equal(["Two: ## Two"], Lost(baseline));
    }

    [Fact]
    public void A_section_moved_by_hand_is_the_section_it_was()
    {
        string baseline = Doc("# Rules", Three, Two, Closer, One);

        Assert.Empty(Listed(baseline));
        Assert.Empty(Lost(baseline));
    }

    [Fact]
    public void The_lines_are_listed_in_the_baselines_order()
    {
        // A section of no decision's ahead of a line typed into one of the seed's.
        Assert.Equal(
            ["3 Zero: ## Zero", "5 Zero: Nought.", "24 Three: Typed."],
            Listed(Doc("# Rules", "## Zero\n\nNought.", One, Two, Closer, Three + "\n\nTyped.")));
    }

    [Fact]
    public void The_lost_lines_are_listed_in_the_order_they_stood_a_takes_among_them()
    {
        // Three moved ahead of One, which is read first, and Three as the seed has it over a take of it.
        SectionDecision take = Decided(DecisionKind.Taken, "Three", "## Three\n\nDelta, taken.");

        Assert.Equal(
            ["One: Alpha and beta,", "One: as the seed wraps them.", "Three: Delta, taken."],
            Lost(Doc("# Rules", Three, "## One", Two, Closer), take));
    }

    [Fact]
    public void A_line_above_the_first_heading_is_listed_in_no_section()
    {
        Assert.Equal(["1 (above): Typed first."], Listed("Typed first.\n\n" + Seed));
        Assert.Equal(["(above): Written first."], LostOver("Written first.\n\n" + Seed, Seed));
    }

    [Fact]
    public void Two_sections_at_one_heading_path_are_each_held_to_the_seeds_own()
    {
        string seed = Doc("# Rules", "## Two\n\nFirst.", "## Two\n\nSecond.");
        string baseline = seed.Replace("Second.", "Second, changed.", StringComparison.Ordinal);

        Assert.Empty(ListedOver(seed, seed));
        Assert.Equal(["9 Two: Second, changed."], ListedOver(seed, baseline));
        Assert.Equal(["Two: Second."], LostOver(seed, baseline));
    }
}
