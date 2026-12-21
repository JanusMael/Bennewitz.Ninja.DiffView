using System.Globalization;
using System.Text;
using Bennewitz.Ninja.DiffView.Core;

namespace Bennewitz.Ninja.AgentBaseline;

/// <summary>
/// A save refused before a byte was written: the path is a file the corpus read, which decision 9 says
/// this tool never writes over — or the accumulator does not let the save tell what a take became.
/// </summary>
internal sealed class SaveRefusedException(string message) : Exception(message);

/// <summary>Where a save wrote the baseline, its provenance report and its decision file, as full paths.</summary>
internal sealed record SavedBaseline(string BaselinePath, string ReportPath, string DecisionsPath);

/// <summary>
/// Writes the accumulator out as the new baseline, with a provenance report and a decision file beside
/// it — plan 00034 decision 9: as LF, to a new path the operator chooses, by this tool rather than by the
/// view.
/// </summary>
/// <remarks>
/// <para>
/// ⛔ <b>Never over a file the corpus read.</b> The view's own save was ruled out because it writes a side
/// back to its source's path, which for the accumulator would be the seed machine's live file — and a
/// path chosen in a dialog can name that file just as well, so the refusal lives here and not only in
/// what the panes carry. The seed and every queued candidate are refused, for the baseline, its report
/// and its decision file alike, before anything is written. Paths are compared without case: Windows'
/// file systems and macOS's default one ignore it, and refusing a name that differs only in case costs
/// nothing where they do not.
/// </para>
/// <para>
/// The baseline is the accumulator's text as it stands — takes, drops and typing alike — written LF and
/// as UTF-8 without a byte-order mark: one convention for a file distributed to four platforms, whatever
/// each candidate used. ⚠ A first LF baseline lands on a Windows machine as a whole-file change once,
/// which decision 9 accepts.
/// </para>
/// <para>
/// The report is <see cref="ReportPathFor"/>: the seed, the queue in review order, and every durable
/// decision this run made, in the order made — the decision log §1 calls the product. Decisions an earlier
/// run made it counts and does not list: the decision file keeps them. ⭐ A take is listed as the save reads
/// it, decision 9c: one the saved text no longer carries as it was taken is said as edited, or as removed
/// where nothing stands at its path, and never as taken. After the decisions it lists the lines the baseline
/// holds and the lines it lacks that no decision accounts for (<see cref="UnaccountedLines"/>), open item 51, and
/// then the staleness the save went ahead over, each list saying so where it has nothing.
/// </para>
/// <para>
/// ⛔ <b>A review stale where nothing accepted it is refused before a byte is written.</b> Decision 11 warns
/// rather than refuses, and the warning is the window's: the first save over stale candidates says where they
/// are stale, and a second with the same staleness and the same text accepts it. So staleness that reaches
/// this far unaccepted is a caller's mistake, and what was accepted must be exactly what is stale.
/// </para>
/// <para>
/// ⭐ The decision file is <see cref="DecisionsPathFor"/>, step 8's durable store on disk: every run's
/// decisions, each take this run made read against the text being saved
/// (<see cref="DurableStore.Reconcile"/>), the target the queue is for, and nothing of the session store. A take the save cannot read
/// refuses it before anything is written, as a path the corpus read does. A later run begins from that
/// file, so an operator who keeps it beside the baseline keeps every decision behind it.
/// </para>
/// </remarks>
internal static class BaselineOutput
{
    /// <summary>
    /// The report's path for a baseline at <paramref name="baselinePath"/>: beside it, with
    /// <c>.provenance.md</c> for its extension — never a name a walk for the baseline's own target finds.
    /// </summary>
    internal static string ReportPathFor(string baselinePath) => Path.ChangeExtension(baselinePath, ".provenance.md");

    /// <summary>
    /// The decision file's path for a baseline at <paramref name="baselinePath"/>: beside it, with
    /// <c>.decisions.json</c> for its extension.
    /// </summary>
    internal static string DecisionsPathFor(string baselinePath) => Path.ChangeExtension(baselinePath, ".decisions.json");

    /// <summary>
    /// Writes <paramref name="session"/>'s accumulator to <paramref name="path"/> as the baseline, and its
    /// provenance and its decisions beside it.
    /// </summary>
    /// <param name="session">The review whose accumulator is saved.</param>
    /// <param name="path">Where the baseline goes: a new file, never one the corpus read.</param>
    /// <param name="accepted">
    /// The staleness the operator accepted — decision 11 — which must be exactly where
    /// <paramref name="session"/> is stale now; none, for a review stale nowhere.
    /// </param>
    /// <exception cref="SaveRefusedException">
    /// A file would be one the corpus read, the review is stale where nothing accepted it, or a take cannot be
    /// read against the accumulator; nothing was written.
    /// </exception>
    /// <exception cref="IOException">A file could not be written.</exception>
    /// <exception cref="UnauthorizedAccessException">A file may not be written.</exception>
    internal static SavedBaseline Write(ReviewSession session, string path, IReadOnlyList<StaleSection>? accepted = null)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        string baseline = Path.GetFullPath(path);
        string report = ReportPathFor(baseline);
        string decisions = DecisionsPathFor(baseline);
        RefuseAnyFileRead(session.Queue, baseline, "the baseline");
        RefuseAnyFileRead(session.Queue, report, "its provenance report");
        RefuseAnyFileRead(session.Queue, decisions, "its decision file");

        IReadOnlyList<StaleSection> stale = session.Staleness();
        IReadOnlyList<StaleSection> told = accepted ?? [];
        if (!stale.SequenceEqual(told))
        {
            throw new SaveRefusedException(
                $"a save over stale candidates goes ahead only once exactly what is stale is accepted, and stale is {stale.Spoken()} "
                + $"where accepted is {told.Spoken()}");
        }

        IReadOnlyList<SectionDecision> kept = session.Durable.Reconcile(session.Accumulator);

        PaneWriter.Write(baseline, session.Accumulator, encoding: null, LineEnding.Lf);
        PaneWriter.Write(report, Report(session, Path.GetFileName(baseline), [.. kept.Skip(session.Durable.Inherited)], stale), encoding: null, LineEnding.Lf);
        DecisionFile.Write(decisions, session.Queue.Target, kept);
        return new SavedBaseline(baseline, report, decisions);
    }

    /// <summary>
    /// The provenance report for <paramref name="session"/>, for a baseline saved as
    /// <paramref name="baselineName"/>: markdown, one line ending per line.
    /// </summary>
    /// <param name="session">The review saved.</param>
    /// <param name="baselineName">The baseline's file name.</param>
    /// <param name="made">
    /// This run's decisions as the save reads them (<see cref="DurableStore.Reconcile"/>), so a take edited or
    /// removed since says so.
    /// </param>
    /// <param name="accepted">The staleness the save went ahead over.</param>
    internal static string Report(ReviewSession session, string baselineName, IReadOnlyList<SectionDecision> made, IReadOnlyList<StaleSection> accepted)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(made);
        ArgumentNullException.ThrowIfNull(accepted);

        Candidate seed = session.Queue.Seed;
        StringBuilder report = new();
        report.Append("# Provenance of ").Append(baselineName).Append("\n\n");
        report.Append("Seeded from \"").Append(seed.Label).Append("\", `").Append(seed.Path).Append("`.\n\n");

        report.Append("## The queue, in review order\n\n");
        report.Append("| Candidate | File |\n|---|---|\n");
        foreach (QueuedCandidate item in session.Queue.Items)
        {
            report.Append("| ").Append(Cell(item.Candidate.Label)).Append(" | `").Append(Cell(item.Candidate.Path)).Append("` |\n");
        }

        report.Append("\n## Decisions, in the order made\n\n");
        int earlier = session.Durable.Inherited;
        if (earlier > 0)
        {
            report.Append(earlier == 1
                ? "One decision made before this run came with it and is not listed here: the decision file beside this report keeps it.\n\n"
                : $"{earlier} decisions made before this run came with it and are not listed here: the decision file beside this report keeps them.\n\n");
        }

        if (made.Count == 0)
        {
            report.Append("None: no section was taken, left or dropped.\n");
        }
        else
        {
            report.Append("| # | Decision | Section | From |\n|---|---|---|---|\n");
            for (int i = 0; i < made.Count; i++)
            {
                SectionDecision decision = made[i];
                report.Append("| ").Append(i + 1)
                    .Append(" | ").Append(Spoken(decision))
                    .Append(" | ").Append(SectionCell(decision.Section.HeadingPath))
                    .Append(" | ").Append(decision.Source is { } source ? Cell(source) : "—")
                    .Append(" |\n");
            }
        }

        AppendUnaccounted(report, UnaccountedLines.In(session.Accumulator, seed.Document.Text, made));

        report.Append("\n## Staleness accepted\n\n");
        if (accepted.Count == 0)
        {
            report.Append("None: no candidate was stale when this baseline was saved.\n");
            return report.ToString();
        }

        report.Append("The baseline gained or changed each section below after the candidate beside it was reviewed, and that ")
            .Append("candidate carries a version of its own; the save went ahead once that was accepted.\n\n");
        report.Append("| Candidate | Section |\n|---|---|\n");
        foreach (StaleSection stale in accepted)
        {
            report.Append("| ").Append(Cell(stale.Source)).Append(" | ").Append(SectionCell(stale.HeadingPath)).Append(" |\n");
        }

        return report.ToString();
    }

    /// <summary>
    /// Writes what reached the baseline, or left it, by no decision (<see cref="UnaccountedLines"/>) into
    /// <paramref name="report"/>: the lines it holds, each with its number, then the lines it lacks, each in a block for
    /// each section with any. A block, and not the table the decisions are in, so a line reads as it stands, a pipe or a
    /// backtick in it included.
    /// </summary>
    private static void AppendUnaccounted(StringBuilder report, UnaccountedLines unaccounted)
    {
        report.Append("\n## Lines no decision accounts for\n\n");
        if (unaccounted.Gained.Count == 0 && unaccounted.Lost.Count == 0)
        {
            report.Append("None: this baseline holds what the seed with this run's decisions made to it holds, and nothing else.\n");
            return;
        }

        report.Append("Each list reads this baseline against the seed with this run's decisions made to it. A line typed, ")
            .Append("deleted, copied from the right pane or put back by an undo is recorded as no decision. Blank lines are ")
            .Append("not listed, and nor is a paragraph that only breaks its lines otherwise.\n");

        int width = unaccounted.Gained.Count == 0
            ? 0
            : unaccounted.Gained[^1].Number.ToString(CultureInfo.InvariantCulture).Length;
        report.Append("\n### What the baseline holds and no decision put there\n\n");
        AppendBlocks(report, [.. unaccounted.Gained.Select(l => (l.HeadingPath, Numbered(l, width)))]);
        report.Append("\n### What the baseline lacks and no decision took out\n\n");
        AppendBlocks(report, [.. unaccounted.Lost.Select(l => (l.HeadingPath, l.Text))]);
    }

    /// <summary><paramref name="line"/> after its number, set right in <paramref name="width"/> columns.</summary>
    private static string Numbered(GainedLine line, int width) =>
        $"{line.Number.ToString(CultureInfo.InvariantCulture).PadLeft(width)}  {line.Text}";

    /// <summary>
    /// <paramref name="lines"/> in a block for each run of them under one heading path, or <c>None.</c> for none.
    /// </summary>
    private static void AppendBlocks(StringBuilder report, IReadOnlyList<(string? HeadingPath, string Line)> lines)
    {
        if (lines.Count == 0)
        {
            report.Append("None.\n");
            return;
        }

        // Longer than any run of backticks in the lines, so none of them ends a block.
        string fence = new('`', Math.Max(3, lines.Max(l => LongestRunOfBackticks(l.Line)) + 1));
        for (int i = 0; i < lines.Count; i++)
        {
            (string? headingPath, string line) = lines[i];
            if (i == 0 || !string.Equals(headingPath, lines[i - 1].HeadingPath, StringComparison.Ordinal))
            {
                report.Append(i == 0 ? string.Empty : $"{fence}\n\n")
                    .Append(headingPath is { } path ? $"In {MarkdownOutline.Spoken(path)}:" : "Above the first heading:")
                    .Append("\n\n").Append(fence).Append("text\n");
            }

            report.Append(line).Append('\n');
        }

        report.Append(fence).Append('\n');
    }

    /// <summary>The length of the longest run of backticks in <paramref name="text"/>: 0 for none.</summary>
    private static int LongestRunOfBackticks(string text)
    {
        int longest = 0;
        int run = 0;
        foreach (char c in text)
        {
            run = c == '`' ? run + 1 : 0;
            longest = Math.Max(longest, run);
        }

        return longest;
    }

    /// <summary>
    /// What <paramref name="decision"/> was, as the report says it. ⭐ Decision 9c: a take the saved text no
    /// longer carries as it was taken is said as edited — or as removed, where the baseline holds no section
    /// at its path — and never as taken, which would be the one line of the report that lies.
    /// </summary>
    private static string Spoken(SectionDecision decision) => decision switch
    {
        { Kind: DecisionKind.Taken, Edited: true, Result: null } => "taken, then removed",
        { Kind: DecisionKind.Taken, Edited: true } => "taken, then edited",
        _ => decision.Kind.Spoken(),
    };

    /// <summary>Refuses <paramref name="written"/> when it is the seed's file or a queued candidate's.</summary>
    private static void RefuseAnyFileRead(ReviewQueue queue, string written, string what)
    {
        foreach (Candidate read in (Candidate[])[queue.Seed, .. queue.Items.Select(i => i.Candidate)])
        {
            if (string.Equals(Path.GetFullPath(read.Path), written, StringComparison.OrdinalIgnoreCase))
            {
                string whose = ReferenceEquals(read, queue.Seed) ? "the seed" : "the candidate";
                throw new SaveRefusedException(
                    $"{what} would be written over {written}, which is {whose} \"{read.Label}\" — a save never writes "
                    + "over a file the corpus read, so choose a new path");
            }
        }
    }

    /// <summary>A section in the report's table: its heading path, or the title, whose path is empty.</summary>
    private static string SectionCell(string headingPath) => headingPath.Length == 0 ? "*the title*" : Cell(headingPath);

    /// <summary><paramref name="text"/> as a table cell holds it: a pipe would end the cell.</summary>
    private static string Cell(string text) => text.Replace("|", "\\|", StringComparison.Ordinal);
}
