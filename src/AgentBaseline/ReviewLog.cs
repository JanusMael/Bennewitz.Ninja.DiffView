using System.Globalization;
using Bennewitz.Ninja.DiffView.Core;
using Microsoft.Extensions.Logging;

namespace Bennewitz.Ninja.AgentBaseline;

/// <summary>A verb the review window offers on a section.</summary>
internal enum ReviewVerb
{
    /// <summary>Take the candidate's section into the baseline.</summary>
    Take,

    /// <summary>Leave the candidate's section out of the baseline.</summary>
    Leave,

    /// <summary>Put the candidate's section off for this session.</summary>
    Defer,

    /// <summary>Drop the baseline's own section.</summary>
    Drop,
}

/// <summary>
/// Every line the review writes, and the one place each is formatted — plan 00037 decisions 2, 8 and 9: the
/// start-up's command line, corpus, seed, decision file and what the corpus left out; each move, with the candidate
/// it showed; each press of the section walk, with where it went; each verb, with the section's heading path and what
/// it did, or with what the window marked instead; each save's outcome; the theme switch; and the window's size.
/// </summary>
/// <remarks>
/// <para>
/// ⛔ <b>Never the text under review</b> (decision 9). A section is named by its heading path, <c>section="…"</c>,
/// the title's path being empty, and a candidate by its label. No section's body, no decision's text and nothing a
/// pane holds is written. A refusal's reason is the refusal's own message, which names heading paths, titles and
/// labels and never quotes a body.
/// </para>
/// <para>
/// Where an act came from is <c>source=</c>: a move and a press of the section walk are the keyboard's or a button's,
/// and every verb, the save and the theme switch are buttons' alone, so their lines carry it as written. A caret's
/// move writes nothing, typing included: a line is an act, never an event (decision 1).
/// </para>
/// </remarks>
internal static class ReviewLog
{
    /// <summary>The source a key binding hands its command as the command's parameter.</summary>
    internal const string Keyboard = "keyboard";

    /// <summary>The source a command takes when its trigger hands it none: a button's.</summary>
    internal const string Button = "button";

    /// <summary>The command line, by its shape: which corpus it names, and whether it names a seed and a decision file.</summary>
    internal static void CommandLine(ILogger logger, StartupRequest request) =>
        logger.LogInformation(
            "[App.CommandLine] corpus={Corpus} seed={Seed} decisions={Decisions}",
            request.IsManifest ? "manifest" : "list",
            request.Seed is null ? "none" : "given",
            request.DecisionsPath is null ? "none" : "given");

    /// <summary>The start-up refused, saying why as it says on the console; no review runs.</summary>
    internal static void StartupRefused(ILogger logger, string reason) =>
        logger.LogWarning("[Review.Refused] reason=\"{Reason}\"", reason);

    /// <summary>
    /// What the review opens on: the corpus, the seed and the decision file, and a line for each thing the corpus left
    /// out, as <see cref="Startup.Describe"/> says each on the console.
    /// </summary>
    internal static void Started(ILogger logger, StartupRequest request, StartupPlan plan)
    {
        ReviewQueue queue = plan.Queue;
        logger.LogInformation(
            "[Review.Corpus] target=\"{Target}\" path=\"{Path}\" candidates={Candidates} order={Order}",
            plan.Corpus.Target.ToString(),
            request.CorpusPath,
            queue.Items.Count,
            plan.Corpus.Order == CorpusOrder.Divergence ? "divergence" : "listed");
        logger.LogInformation("[Review.Seed] label=\"{Label}\" path=\"{Path}\"", queue.Seed.Label, queue.Seed.Path);
        if (plan.DecisionsPath is { } decisions)
        {
            logger.LogInformation("[Review.Decisions] earlier={Earlier} path=\"{Path}\"", plan.Earlier.Count, decisions);
        }
        else
        {
            logger.LogInformation("[Review.Decisions] earlier=0 path=none");
        }

        LeftOut(logger, plan.Corpus.Report);
    }

    /// <summary>
    /// A move through the queue, and the candidate the right pane shows after it: the next or the previous one, or at
    /// either end the one it stayed on.
    /// </summary>
    internal static void Moved(ILogger logger, ReviewSession review, bool forward, bool moved, string source) =>
        logger.LogInformation(
            "[Review.Move] direction={Direction} outcome={Outcome} candidate=\"{Candidate}\" position={Position} count={Count} changes={Changes} source={Source}",
            forward ? "next" : "previous",
            moved ? "moved" : "atEnd",
            review.Current.Candidate.Label,
            review.Position + 1,
            review.Queue.Items.Count,
            review.Current.Changes,
            source);

    /// <summary>
    /// A press of the section walk, plan 00038, and where it went: the section it landed on and the pane that has it,
    /// or, where it went nowhere, why.
    /// </summary>
    internal static void Walked(ILogger logger, ReviewSession review, bool forward, WalkStep step, string source)
    {
        string direction = forward ? "next" : "previous";
        string candidate = review.Current.Candidate.Label;
        if (step.Section is { } section && step.Outcome is WalkOutcome.Found or WalkOutcome.CameRound)
        {
            logger.LogInformation(
                "[Review.Walk] direction={Direction} outcome={Outcome} section=\"{Section}\" pane={Pane} candidate=\"{Candidate}\" source={Source}",
                direction,
                OutcomeOf(step.Outcome),
                section.HeadingPath,
                step.Side.ToString(),
                candidate,
                source);
            return;
        }

        logger.LogInformation(
            "[Review.Walk] direction={Direction} outcome={Outcome} candidate=\"{Candidate}\" source={Source}",
            direction,
            OutcomeOf(step.Outcome),
            candidate,
            source);
    }

    /// <summary>A walk's outcome as its line names it.</summary>
    private static string OutcomeOf(WalkOutcome outcome) => outcome switch
    {
        WalkOutcome.Found => "found",
        WalkOutcome.CameRound => "cameRound",
        WalkOutcome.AtEnd => "atEnd",
        WalkOutcome.NoneDiffers => "noneDiffers",
        _ => "notBuilt",
    };

    /// <summary>A take, and what it did to the baseline.</summary>
    internal static void Took(ILogger logger, string section, string candidate, TakeResult result) =>
        logger.LogInformation(
            "[Review.Take] section=\"{Section}\" candidate=\"{Candidate}\" outcome={Outcome} source=button",
            section,
            candidate,
            result switch
            {
                TakeResult.Unchanged => "unchanged",
                TakeResult.Inserted => "inserted",
                _ => "replaced",
            });

    /// <summary>A leave: this version of the section is left out of the baseline, durably.</summary>
    internal static void Left(ILogger logger, string section, string candidate) =>
        logger.LogInformation("[Review.Leave] section=\"{Section}\" candidate=\"{Candidate}\" outcome=left source=button", section, candidate);

    /// <summary>A deferral: the section is put off for this session, nothing decided.</summary>
    internal static void Deferred(ILogger logger, string section, string candidate) =>
        logger.LogInformation("[Review.Defer] section=\"{Section}\" candidate=\"{Candidate}\" outcome=deferred source=button", section, candidate);

    /// <summary>A drop: the baseline's own section is removed from it, durably.</summary>
    internal static void Dropped(ILogger logger, string section) =>
        logger.LogInformation("[Review.Drop] section=\"{Section}\" outcome=dropped source=button", section);

    /// <summary>A verb refused, with the refusal's own words: nothing was written or recorded.</summary>
    internal static void Refused(ILogger logger, ReviewVerb verb, string section, string? candidate, string reason)
    {
        switch (verb)
        {
            case ReviewVerb.Take:
                logger.LogInformation(
                    "[Review.Take] section=\"{Section}\" candidate=\"{Candidate}\" outcome=refused source=button reason=\"{Reason}\"",
                    section,
                    candidate,
                    reason);
                break;
            case ReviewVerb.Leave:
                logger.LogInformation(
                    "[Review.Leave] section=\"{Section}\" candidate=\"{Candidate}\" outcome=refused source=button reason=\"{Reason}\"",
                    section,
                    candidate,
                    reason);
                break;
            case ReviewVerb.Defer:
                logger.LogInformation(
                    "[Review.Defer] section=\"{Section}\" candidate=\"{Candidate}\" outcome=refused source=button reason=\"{Reason}\"",
                    section,
                    candidate,
                    reason);
                break;
            case ReviewVerb.Drop:
                logger.LogInformation("[Review.Drop] section=\"{Section}\" outcome=refused source=button reason=\"{Reason}\"", section, reason);
                break;
        }
    }

    /// <summary>
    /// A verb pressed while the window marks no section and the verb's own pane has none to mark, its caret above the
    /// first heading: nothing was done.
    /// </summary>
    internal static void NoSection(ILogger logger, ReviewVerb verb)
    {
        switch (verb)
        {
            case ReviewVerb.Take:
                logger.LogInformation("[Review.Take] outcome=noSection source=button");
                break;
            case ReviewVerb.Leave:
                logger.LogInformation("[Review.Leave] outcome=noSection source=button");
                break;
            case ReviewVerb.Defer:
                logger.LogInformation("[Review.Defer] outcome=noSection source=button");
                break;
            case ReviewVerb.Drop:
                logger.LogInformation("[Review.Drop] outcome=noSection source=button");
                break;
        }
    }

    /// <summary>
    /// A verb pressed while the window marks no section in the verb's own pane: nothing was done. What it marks instead
    /// is <c>marked=</c>, a heading path, in <c>pane=</c>, which is <c>none</c> while it marks nothing.
    /// </summary>
    internal static void NotMarked(ILogger logger, ReviewVerb verb, DiffSide? pane, string marked)
    {
        string where = pane?.ToString() ?? "none";
        switch (verb)
        {
            case ReviewVerb.Take:
                logger.LogInformation("[Review.Take] outcome=notMarked marked=\"{Marked}\" pane={Pane} source=button", marked, where);
                break;
            case ReviewVerb.Leave:
                logger.LogInformation("[Review.Leave] outcome=notMarked marked=\"{Marked}\" pane={Pane} source=button", marked, where);
                break;
            case ReviewVerb.Defer:
                logger.LogInformation("[Review.Defer] outcome=notMarked marked=\"{Marked}\" pane={Pane} source=button", marked, where);
                break;
            case ReviewVerb.Drop:
                logger.LogInformation("[Review.Drop] outcome=notMarked marked=\"{Marked}\" pane={Pane} source=button", marked, where);
                break;
        }
    }

    /// <summary>A first save over stale candidates: nothing was written, and the window says where they are stale.</summary>
    internal static void SaveWarned(ILogger logger, int staleSections) =>
        logger.LogInformation("[Review.Save] outcome=warned staleSections={StaleSections} source=button", staleSections);

    /// <summary>A save with nowhere to ask for a path: nothing was written.</summary>
    internal static void SaveNoDialog(ILogger logger, Exception exception) =>
        logger.LogWarning(exception, "[Review.Save] outcome=noDialog source=button reason=\"there is no file dialog here\"");

    /// <summary>A save the operator chose no file for: nothing was written.</summary>
    internal static void SaveCancelled(ILogger logger) =>
        logger.LogInformation("[Review.Save] outcome=cancelled source=button");

    /// <summary>A save that wrote the baseline, with how many stale sections it accepted.</summary>
    internal static void Saved(ILogger logger, string path, int staleAccepted) =>
        logger.LogInformation("[Review.Save] outcome=saved path=\"{Path}\" staleAccepted={StaleAccepted} source=button", path, staleAccepted);

    /// <summary>A save the tool refused, with the refusal's own words: nothing was written.</summary>
    internal static void SaveRefused(ILogger logger, string reason) =>
        logger.LogInformation("[Review.Save] outcome=refused source=button reason=\"{Reason}\"", reason);

    /// <summary>A save the file system refused, with why: nothing, or not all of it, was written.</summary>
    internal static void SaveFailed(ILogger logger, Exception exception) =>
        logger.LogWarning(exception, "[Review.Save] outcome=failed source=button reason=\"{Reason}\"", exception.Message);

    /// <summary>The theme the operator switched the application to.</summary>
    internal static void Theme(ILogger logger, string theme) =>
        logger.LogInformation("[Review.Theme] theme={Theme} source=button", theme);

    /// <summary>The window's size and scaling, as it opens and once a resize has rested.</summary>
    internal static void WindowSize(ILogger logger, int width, int height, double scaling) =>
        logger.LogInformation(
            "[App.Window] width={Width} height={Height} scaling={Scaling}",
            width,
            height,
            scaling.ToString("0.##", CultureInfo.InvariantCulture));

    /// <summary>A line for each thing <paramref name="report"/> names, and none for an empty report.</summary>
    private static void LeftOut(ILogger logger, CorpusReport report)
    {
        foreach (MissingCandidate missing in report.Missing)
        {
            if (missing.Label is { } label)
            {
                logger.LogInformation(
                    "[Review.LeftOut] kind=missing path=\"{Path}\" label=\"{Label}\" reason=\"{Reason}\"",
                    missing.Path,
                    label,
                    Clause(missing.Reason));
            }
            else
            {
                logger.LogInformation("[Review.LeftOut] kind=missing path=\"{Path}\" reason=\"{Reason}\"", missing.Path, Clause(missing.Reason));
            }
        }

        foreach (ExcludedFile binary in report.Binary)
        {
            logger.LogInformation("[Review.LeftOut] kind=binary path=\"{Path}\"", binary.Path);
        }

        if (report.Pointers.Count > 0)
        {
            logger.LogInformation("[Review.LeftOut] kind=pointers count={Count}", report.Pointers.Count);
        }

        if (report.Pruned.Count > 0)
        {
            string names = string.Join(
                ", ",
                report.PrunedByName.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase).Select(p => $"{p.Key} {p.Value}"));
            logger.LogInformation("[Review.LeftOut] kind=pruned count={Count} names=\"{Names}\"", report.Pruned.Count, names);
        }

        foreach (UnenteredDirectory unentered in report.Unentered)
        {
            logger.LogInformation("[Review.LeftOut] kind=unentered path=\"{Path}\" reason=\"{Reason}\"", unentered.Path, Clause(unentered.Reason));
        }

        foreach (CopySkip copy in report.Copies)
        {
            if (copy.IsPointer)
            {
                logger.LogInformation("[Review.LeftOut] kind=pointerCopy path=\"{Path}\" holder={Holder}", copy.Path, copy.Holder);
            }
            else if (copy.HeldAs is { } heldAs)
            {
                logger.LogInformation("[Review.LeftOut] kind=copy path=\"{Path}\" holder={Holder} heldAs=\"{HeldAs}\"", copy.Path, copy.Holder, heldAs);
            }
            else
            {
                logger.LogInformation("[Review.LeftOut] kind=copy path=\"{Path}\" holder={Holder} heldAs=none", copy.Path, copy.Holder);
            }
        }

        foreach (string include in report.UnmatchedIncludes)
        {
            logger.LogInformation("[Review.LeftOut] kind=unmatchedInclude include=\"{Include}\"", include);
        }
    }

    /// <summary>A reason as a value: an exception's message brings its own full stop, which a quoted value does without.</summary>
    private static string Clause(string reason) => reason.TrimEnd('.');
}
