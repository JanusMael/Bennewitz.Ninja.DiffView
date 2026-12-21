using Bennewitz.Ninja.DiffView.Core;

namespace Bennewitz.Ninja.AgentBaseline;

/// <summary>A line the baseline holds and no decision put there.</summary>
/// <param name="Number">Its number in the baseline, 1-based.</param>
/// <param name="HeadingPath">
/// The heading path of the baseline's section holding it, or <see langword="null"/> above the first heading.
/// </param>
/// <param name="Text">The line as the baseline holds it.</param>
internal sealed record GainedLine(int Number, string? HeadingPath, string Text);

/// <summary>A line the baseline lacks and no decision took out.</summary>
/// <param name="HeadingPath">
/// The heading path of the section it stood in, as the seed with this run's decisions made to it has the section, or
/// <see langword="null"/> above the first heading.
/// </param>
/// <param name="Text">The line as it stood there.</param>
internal sealed record LostLine(string? HeadingPath, string Text);

/// <summary>
/// What a save reports of the text that reached the baseline, or left it, by no decision — open item 51, Brian's choices
/// of 2026-12-16 and 2026-12-21: every line the baseline holds that the seed with this run's decisions made to it does
/// not, and every line that holds and the baseline does not.
/// </summary>
/// <remarks>
/// <para>
/// The baseline is the accumulator as it stands, and a decision is one way text gets into it or out of it. Typing is
/// another, and so are the view's copy arrows, <c>Alt+Left</c> and the copy entries of a pane's menu, which copy by the
/// diff's alignment, deleting where the candidate has no line, and record nothing. The report is the decision log, so it
/// names the lines those left and the lines they took, rather than let either pass for a decision's.
/// </para>
/// <para>
/// ⭐ <b>Read from what a save already holds, not from the edits as they were made.</b> What the decisions leave is the
/// seed's sections, with each take's content in the place of the section at its heading path, or added where there was
/// none, and each dropped section gone. The baseline is held to that. So it does not matter how a line got there or went,
/// and an edit undone leaves nothing to report. A take undone brings back what it replaced, and both are listed: what it
/// replaced as gained and what it brought as lost, because the decision recorded no longer accounts for either.
/// </para>
/// <para>
/// Sections are paired by heading path, as a take and a drop find them, so one moved by hand is the section it was. What
/// is left on either side once every path is paired is read as one text against the other, so a heading renamed by hand
/// is one line each way, and the sections under it, whose paths change with it, are not listed for it.
/// </para>
/// <para>
/// ⭐ <b>A paragraph broken otherwise is the same paragraph</b>, as it is to an identity: each side is re-broken in the
/// other's lines (<see cref="ShownCandidate"/>) before the two are compared, so a line is listed for its words, and in
/// the breaks of the text it stands in. Blank lines are never listed: they say where text sits and nothing else. A line
/// changed by a word is listed both ways, as the baseline holds it and as it stood.
/// </para>
/// </remarks>
/// <param name="Gained">The lines the baseline holds and no decision put there, in the baseline's order.</param>
/// <param name="Lost">
/// The lines the baseline lacks and no decision took out, in the order of the seed with this run's decisions made to it.
/// </param>
internal sealed record UnaccountedLines(IReadOnlyList<GainedLine> Gained, IReadOnlyList<LostLine> Lost)
{
    /// <summary>
    /// <paramref name="baseline"/> read against <paramref name="seed"/> with the decisions <paramref name="made"/> to it,
    /// in the order made.
    /// </summary>
    internal static UnaccountedLines In(string baseline, string seed, IReadOnlyList<SectionDecision> made)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        ArgumentNullException.ThrowIfNull(seed);
        ArgumentNullException.ThrowIfNull(made);

        List<Passage> owed = LeftBy(seed, made);
        List<Passage> unpaired = [];
        List<Line> gained = [];
        List<Line> lost = [];
        foreach (Passage held in PassagesOf(baseline))
        {
            int at = IndexAt(owed, held.HeadingPath);
            if (at < 0)
            {
                unpaired.Add(held);
                continue;
            }

            // One version, so one that differs only in how its lines are broken or set in under a list's marker is not
            // compared line by line at all.
            if (SectionIdentity.HashOf(held.Text) != SectionIdentity.HashOf(owed[at].Text))
            {
                Compare([held], [owed[at]], gained, lost);
            }

            owed.RemoveAt(at);
        }

        Compare(unpaired, owed, gained, lost);
        return new(
            [.. gained.OrderBy(l => l.Number).Select(l => new GainedLine(l.Number, l.HeadingPath, l.Text))],
            [.. lost.OrderBy(l => l.Number).Select(l => new LostLine(l.HeadingPath, l.Text))]);
    }

    /// <summary>
    /// What <paramref name="seed"/> becomes, passage by passage, once each of <paramref name="made"/> is made to it:
    /// each passage numbered as the lines of one text, so a line it loses can be said in the order it stood.
    /// </summary>
    private static List<Passage> LeftBy(string seed, IReadOnlyList<SectionDecision> made)
    {
        List<Passage> left = PassagesOf(seed);
        foreach (SectionDecision decision in made)
        {
            // A leave writes nothing to the accumulator.
            if (decision.Kind == DecisionKind.Rejected)
            {
                continue;
            }

            int at = IndexAt(left, decision.Section.HeadingPath);
            if (at >= 0)
            {
                left.RemoveAt(at);
            }

            if (decision is { Kind: DecisionKind.Taken, Text: { } taken })
            {
                left.Insert(at >= 0 ? at : left.Count, new Passage(decision.Section.HeadingPath, 0, taken));
            }
        }

        int next = 1;
        for (int i = 0; i < left.Count; i++)
        {
            left[i] = left[i] with { FirstLine = next };
            next += LinesIn(left[i].Text) + 1;
        }

        return left;
    }

    /// <summary>
    /// What stands above the first heading of <paramref name="text"/>, then each of its sections, in document order.
    /// </summary>
    private static List<Passage> PassagesOf(string text)
    {
        MarkdownOutline outline = MarkdownOutline.Read(text);
        return
        [
            new Passage(null, 1, outline.Preamble),
            .. outline.Sections.Select(s => new Passage(s.HeadingPath, s.FirstLine, s.Content)),
        ];
    }

    /// <summary>Where the first of <paramref name="passages"/> at <paramref name="headingPath"/> is, or -1 for none.</summary>
    private static int IndexAt(List<Passage> passages, string? headingPath) =>
        passages.FindIndex(p => string.Equals(p.HeadingPath, headingPath, StringComparison.Ordinal));

    /// <summary>
    /// Reads <paramref name="held"/>, the baseline's, as one text against <paramref name="owed"/>, the decisions', as
    /// another: what the first holds beyond the second goes to <paramref name="gained"/>, and what the second holds
    /// beyond the first to <paramref name="lost"/>.
    /// </summary>
    private static void Compare(List<Passage> held, List<Passage> owed, List<Line> gained, List<Line> lost)
    {
        List<Line> now = LinesOf(held);
        List<Line> was = LinesOf(owed);
        gained.AddRange(Beyond(now, was));
        lost.AddRange(Beyond(was, now));
    }

    /// <summary>
    /// Each line of <paramref name="passages"/>, numbered from its passage's first line, with a blank line after each
    /// passage to part it from the next.
    /// </summary>
    private static List<Line> LinesOf(List<Passage> passages) =>
    [
        .. passages.SelectMany(p => p.Text.Split('\n')
            .Select((line, i) => new Line(p.FirstLine + i, p.HeadingPath, line))
            .Append(new Line(0, p.HeadingPath, string.Empty))),
    ];

    /// <summary>The lines of <paramref name="these"/> that <paramref name="those"/> does not hold.</summary>
    private static IEnumerable<Line> Beyond(List<Line> these, List<Line> those)
    {
        if (these.Count == 0)
        {
            // An empty text still splits into one line, which a diff would name and these do not hold.
            return [];
        }

        IEnumerable<Line> beyond;
        if (those.Count == 0)
        {
            // Nothing to re-break and nothing to pair with: every line is beyond it.
            beyond = these;
        }
        else
        {
            string text = string.Join('\n', these.Select(l => l.Text));
            string other = string.Join('\n', those.Select(l => l.Text));

            // ⚠ The other text re-broken in these lines, as a candidate is shown in the accumulator's: plan 00036
            // decision 2 reads a paragraph by its words, and a diff of the two as they stand would list every line one
            // is broken into.
            DiffBuildResult diff = DiffDocumentBuilder.Build(
                new PaneSource(ShownCandidate.Of(other, text).Text), new PaneSource(text), CancellationToken.None);
            beyond = diff.Document.Rows
                .Where(row => row.Kind != DiffLineKind.Unchanged)
                .Select(row => row.RightLine)
                .OfType<int>()
                .Select(line => these[line]);
        }

        return beyond.Where(line => !string.IsNullOrWhiteSpace(line.Text));
    }

    /// <summary>How many lines <paramref name="text"/> is, as <see cref="LinesOf"/> splits it.</summary>
    private static int LinesIn(string text) => text.Count(c => c == '\n') + 1;

    /// <summary>
    /// A run of lines under one heading, or above the first: its heading path, the number of its first line in the text
    /// it is part of, and its text.
    /// </summary>
    private sealed record Passage(string? HeadingPath, int FirstLine, string Text);

    /// <summary>One line of a passage: its number in the text it is part of, its passage's heading path, and its text.</summary>
    private sealed record Line(int Number, string? HeadingPath, string Text);
}
