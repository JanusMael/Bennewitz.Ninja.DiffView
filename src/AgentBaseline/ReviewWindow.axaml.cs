using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Threading;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;
using Bennewitz.Ninja.DiffView;
using Bennewitz.Ninja.DiffView.Core;

namespace Bennewitz.Ninja.AgentBaseline;

/// <summary>
/// The review as the operator drives it: the accumulator and a candidate side by side, and the commands
/// that move through the queue, decide a section and save — plan 00034 step 7, the loop end to end.
/// </summary>
/// <remarks>
/// <para>
/// ⭐ <b>The next command is F8, and Shift+F8 the previous one</b>: one key along from the F7 that walks a
/// candidate's changes, so moving through the changes and moving through the candidates sit side by side.
/// Neither the view's key map nor AvaloniaEdit binds F8. The bindings are the window's, and a window is
/// an ancestor of both panes, so they fire while either pane has the keyboard, as the view's own F7 does.
/// At either end the command says so in the window and moves nothing, as F7 stops at the last change.
/// </para>
/// <para>
/// ⭐ <b>Ctrl+N goes to the next section that differs, and Ctrl+P to the previous one</b> — plan 00038, Brian's of
/// 2026-11-19, Beyond Compare's next and previous difference — as do the two section buttons. A press lands on the
/// section's heading in the pane that has it, the right when both do, with the keyboard there and the heading's row
/// at the top of the view, and the mark and the line follow the caret as they follow a click. It counts from the
/// caret of the pane that has the keyboard, or last had it while a button has it, from the top until a caret
/// moves on the candidate shown, and after a drop from where the section it removed was;
/// <see cref="WrapSectionWalk"/> says whether a press past an end comes round. <see cref="SectionWalk"/> says which
/// sections differ and in what order.
/// </para>
/// <para>
/// ⭐ <b>A verb acts on the section the window names, and on no other</b> — Brian's of 2026-12-14. The window names one
/// section at a time, the one it marks: the section at the caret that moved last, or at the caret of the pane that took
/// the keyboard since. Take, leave and defer act while that is the candidate's and drop while it is the accumulator's;
/// otherwise the verb does nothing and says which pane to put the caret in. A take leaves its own section named and a
/// drop leaves none, whichever section their edits leave the left's caret in, and a move to another candidate leaves
/// none either. A caret above a pane's first heading is in no section, and names none.
/// </para>
/// <para>
/// Every outcome is said in the window, a refusal included: <see cref="DecisionRefusedException"/> and
/// <see cref="SaveRefusedException"/> name what they refuse, and the window shows that rather than
/// dropping it.
/// </para>
/// <para>
/// ⭐ <b>The line under the panes says what the durable store knows about the section at the right pane's
/// caret</b> — <i>not decided yet</i>, <i>already left, from "janusser6"</i>, or an edited take's <i>your
/// edit stands</i> or <i>re-review</i> — so a run that began from a decision file shows which sections are
/// new. It is said as the caret enters a section and not as it moves within one, so a verb's outcome stays
/// until the operator moves on. Saying it is Brian's choice of 2026-10-29: the library folds matching rows
/// and nothing else, so hiding a decided section is not available to this app.
/// </para>
/// <para>
/// ⭐ <b>A save over stale candidates is made twice</b> — Brian's choice of 2026-10-29 for decision 11, which
/// warns rather than refuses. The first writes nothing and says which candidates are stale where; the second,
/// over the same staleness and the same text, opens the dialog and saves, and the provenance lists what was
/// accepted. Anything changed in between is asked about again, and a save with nothing stale is made once.
/// </para>
/// <para>
/// ⭐ <b>Every act the operator makes here is a line of the review's log</b>, plan 00037 decision 8: each move, with
/// the candidate it showed and whether F8 or a button made it; each press of the section walk, with the section and
/// the pane it landed on or why it went nowhere, and whether Ctrl+N, Ctrl+P or a button made it; each verb, with the
/// section's heading path and what it did, a refusal included, or with what the window named instead; each save's
/// outcome; the theme switch; and the window's size as it opens and once a resize has rested. <see cref="ReviewLog"/> formats
/// each. A caret's move writes nothing. The view is handed <see cref="ReviewLogging.Factory"/>, so its panes' clicks
/// and selections land in the same log.
/// </para>
/// <para>
/// <see cref="Startup.Open"/> starts the review the command line names in this window.
/// </para>
/// </remarks>
internal sealed partial class ReviewWindow : Window
{
    /// <summary>The next command's gesture.</summary>
    internal static readonly KeyGesture NextGesture = new(Key.F8);

    /// <summary>The previous command's gesture.</summary>
    internal static readonly KeyGesture PreviousGesture = new(Key.F8, KeyModifiers.Shift);

    /// <summary>The next section command's gesture: Beyond Compare's next difference.</summary>
    internal static readonly KeyGesture NextSectionGesture = new(Key.N, KeyModifiers.Control);

    /// <summary>The previous section command's gesture: Beyond Compare's previous difference.</summary>
    internal static readonly KeyGesture PreviousSectionGesture = new(Key.P, KeyModifiers.Control);

    /// <summary>Identifies the <see cref="WrapSectionWalk"/> property.</summary>
    internal static readonly StyledProperty<bool> WrapSectionWalkProperty =
        AvaloniaProperty.Register<ReviewWindow, bool>(nameof(WrapSectionWalk), defaultValue: true);

    /// <summary>How long a resize must rest before the window's new size is written, as the demo's waits.</summary>
    internal static readonly TimeSpan ResizeRest = TimeSpan.FromMilliseconds(500);

    private readonly ReviewCommand[] commands;
    private ReviewSession? session;

    /// <summary>
    /// The section the window names and the pane it is in: the one it marks, and the only one a verb acts on. It is
    /// <see langword="null"/> while the window names none: as a review opens, after a move and after a drop, until a caret
    /// moves or a pane takes the keyboard, and while the caret that moved last is in no section.
    /// </summary>
    private (DiffSide Side, MarkdownSection Section)? named;

    /// <summary>
    /// Whether the line under the panes is naming that section rather than saying what a command did: a line that names
    /// one goes as the caret leaves every section, and a command's words stand.
    /// </summary>
    private bool lineNames;

    /// <summary>
    /// The staleness the last save warned of and the accumulator it warned over — a save finding both
    /// unchanged is decision 11's acknowledgement — or <see langword="null"/> while no warning stands.
    /// </summary>
    private (IReadOnlyList<StaleSection> Stale, string Accumulator)? warned;

    /// <summary>The left pane, once the view's template has made it: the section walk moves its caret.</summary>
    private DiffPanePresenter? leftPane;

    /// <summary>The right pane, once the view's template has made it.</summary>
    private DiffPanePresenter? rightPane;

    /// <summary>Where the left pane's caret was last seen, which is what tells a move from a caret that stayed.</summary>
    private TextLocation leftCaretAt;

    /// <summary>Where the right pane's caret was last seen.</summary>
    private TextLocation rightCaretAt;

    /// <summary>
    /// The pane that has the keyboard, or last had it while something else has it now: the one whose caret a press of
    /// the section walk counts from (plan 00038 decision 4), F6 included.
    /// </summary>
    private DiffSide? keyboardPane;

    /// <summary>
    /// Whether a caret has moved since the candidate on the right was shown: until one has, a press of the section walk
    /// counts from the top.
    /// </summary>
    private bool caretPlaced;

    /// <summary>
    /// Where the section a drop removed was, which a press of the section walk counts from in place of a caret, or
    /// <see langword="null"/>. It stands until a caret moves, a pane takes the keyboard or another candidate is shown: the
    /// drop leaves the caret in a section the window has not named, and a press counted from there would pass it over.
    /// </summary>
    private WalkPlace? dropped;

    /// <summary>The resize waiting to rest, or <see langword="null"/> while none is.</summary>
    private ITimer? resizing;

    /// <summary>The size and scaling last written, so a layout that moved nothing writes nothing.</summary>
    private (int Width, int Height, double Scaling)? sizeWritten;

    /// <summary>Builds the window with no review in it; <see cref="Review"/> starts one.</summary>
    public ReviewWindow()
    {
        InitializeComponent();

        // A move knows what ran it: a key binding hands its command the keyboard as its parameter, and a button hands
        // none (ReviewCommand).
        ReviewCommand next = new(source => Move(forward: true, source), HasReview);
        ReviewCommand previous = new(source => Move(forward: false, source), HasReview);
        ReviewCommand nextSection = new(source => WalkSections(forward: true, source), HasReview);
        ReviewCommand previousSection = new(source => WalkSections(forward: false, source), HasReview);
        ReviewCommand take = new(_ => OnTake(), HasReview);
        ReviewCommand leave = new(_ => OnLeave(), HasReview);
        ReviewCommand defer = new(_ => OnDefer(), HasReview);
        ReviewCommand drop = new(_ => OnDrop(), HasReview);
        ReviewCommand save = new(_ => OnSave(), HasReview);
        commands = [next, previous, nextSection, previousSection, take, leave, defer, drop, save];

        NextButton.Command = next;
        PreviousButton.Command = previous;
        NextSectionButton.Command = nextSection;
        PreviousSectionButton.Command = previousSection;
        TakeButton.Command = take;
        LeaveButton.Command = leave;
        DeferButton.Command = defer;
        DropButton.Command = drop;
        SaveButton.Command = save;

        KeyBindings.Add(new KeyBinding { Gesture = NextGesture, Command = next, CommandParameter = ReviewLog.Keyboard });
        KeyBindings.Add(new KeyBinding { Gesture = PreviousGesture, Command = previous, CommandParameter = ReviewLog.Keyboard });
        KeyBindings.Add(new KeyBinding { Gesture = NextSectionGesture, Command = nextSection, CommandParameter = ReviewLog.Keyboard });
        KeyBindings.Add(new KeyBinding { Gesture = PreviousSectionGesture, Command = previousSection, CommandParameter = ReviewLog.Keyboard });

        ThemeButton.Click += OnThemeButtonClick;
        ActualThemeVariantChanged += OnActualThemeVariantChanged;
        ShowThemeLabel();

        ChooseSavePath = ChooseInDialogAsync;
        View.TemplateApplied += OnViewTemplateApplied;

        // Plan 00037 decision 8: the view writes its panes' acts into the review's log, raised to the level the log
        // keeps, and the window writes its size as it opens and once a resize has rested.
        View.LoggerFactory = ReviewLogging.Factory;
        Opened += (_, _) => WriteSize();
        ScalingChanged += (_, _) => ScheduleSize();
        Closed += (_, _) => resizing?.Dispose();
    }

    /// <summary>
    /// Asks the operator for the baseline's path, or answers <see langword="null"/> when they choose none —
    /// the platform's save dialog unless a test puts something else here.
    /// </summary>
    internal Func<Task<string?>> ChooseSavePath { get; set; }

    /// <summary>The review this window holds, once <see cref="Review"/> has started one.</summary>
    internal ReviewSession? Session => session;

    /// <summary>
    /// Whether a press of the section walk with nothing further that way comes round to the other end — plan 00038
    /// decision 5, Brian's of 2026-11-19: <see langword="true"/> by default, and a styled property that a setting or a
    /// style may bind, though nothing binds it yet. Set <see langword="false"/>, a press at an end says so and moves
    /// nothing, as F8 does at the last candidate.
    /// </summary>
    internal bool WrapSectionWalk
    {
        get => GetValue(WrapSectionWalkProperty);
        set => SetValue(WrapSectionWalkProperty, value);
    }

    /// <summary>
    /// Starts reviewing <paramref name="queue"/>: its seed on the left as the accumulator, its first
    /// candidate on the right, and <paramref name="earlier"/> — the decisions earlier runs made, read back
    /// from the decision file a save wrote — in its durable store. A window holds one review.
    /// </summary>
    /// <exception cref="InvalidOperationException">This window already holds a review.</exception>
    /// <exception cref="CorpusRefusedException">The queue holds nothing to review; the window is untouched.</exception>
    internal ReviewSession Review(ReviewQueue queue, IReadOnlyList<SectionDecision>? earlier = null)
    {
        if (session is not null)
        {
            throw new InvalidOperationException("this window already holds a review, and a second one is a second window");
        }

        session = new ReviewSession(queue, View, earlier);
        ShowPosition();
        foreach (ReviewCommand command in commands)
        {
            command.RaiseCanExecuteChanged();
        }

        return session;
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        // A resize is written once it rests, and the layout that opens the window is not a resize.
        if (change.Property == ClientSizeProperty && IsVisible)
        {
            ScheduleSize();
        }
    }

    /// <summary>
    /// Switches the whole application to the theme <see cref="ThemeButton"/> names, so the window's chrome and the view's
    /// tokens move together. Until the first click the application's requested theme is its default, which follows the
    /// system's; a click sets one, and the system is followed no longer.
    /// </summary>
    /// <remarks>
    /// Brian's of 2026-11-16, in the shape of ClaudeForge's theme button, which AppKit was asked the same day to publish
    /// for every app; this gives way to that one once it is out.
    /// </remarks>
    private void OnThemeButtonClick(object? sender, RoutedEventArgs e)
    {
        if (Application.Current is { } app)
        {
            app.RequestedThemeVariant = ActualThemeVariant == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
            ReviewLog.Theme(ReviewLogging.Review, app.RequestedThemeVariant == ThemeVariant.Dark ? "dark" : "light");
        }
    }

    private void OnActualThemeVariantChanged(object? sender, EventArgs e) => ShowThemeLabel();

    /// <summary>
    /// Labels <see cref="ThemeButton"/> with the theme a click switches to, never the one shown: a switch labelled with
    /// the theme on screen reads as the other one the moment it is used, which is what Brian found of its first cut.
    /// </summary>
    private void ShowThemeLabel() =>
        ThemeButton.Content = ActualThemeVariant == ThemeVariant.Dark ? "☀ Light" : "☾ Dark";

    private bool HasReview() => session is not null;

    private void Move(bool forward, string source)
    {
        ReviewSession review = session!;
        if (forward ? review.Next() : review.Previous())
        {
            // The right shows another candidate, whose lines a mark there never named, and nobody has pointed at a
            // section of it yet: the window names none, on either side, until a caret moves.
            NameNothing();
            ShowPosition();
            Say(string.Empty);
            ReviewLog.Moved(ReviewLogging.Review, review, forward, moved: true, source);

            // The section walk counts from the top of the candidate now shown until a caret moves on it, and the
            // reset of the right's caret that showing it made is not such a move.
            caretPlaced = false;
            return;
        }

        ReviewLog.Moved(ReviewLogging.Review, review, forward, moved: false, source);
        Say($"\"{review.Current.Candidate.Label}\" is the {(forward ? "last" : "first")} candidate, so there is no {(forward ? "next" : "previous")} one.");
    }

    /// <summary>
    /// Goes to the next or the previous section that differs — plan 00038 — or says why there is none to go to. The
    /// press is written before the landing, so a landing that never returns still leaves its press in the log.
    /// </summary>
    private void WalkSections(bool forward, string source)
    {
        ReviewSession review = session!;
        DiffSide? from = caretPlaced ? keyboardPane : null;
        int line = from is { } side ? PaneOf(side)?.TextArea.Caret.Line ?? 0 : 0;
        WalkStep step = forward
            ? review.SectionAfter(from, line, WrapSectionWalk, dropped)
            : review.SectionBefore(from, line, WrapSectionWalk, dropped);
        ReviewLog.Walked(ReviewLogging.Review, review, forward, step, source);
        string label = review.Current.Candidate.Label;
        switch (step.Outcome)
        {
            case WalkOutcome.Found or WalkOutcome.CameRound:
                Land(step, forward);
                break;
            case WalkOutcome.AtEnd:
                Say($"No section of \"{label}\" {(forward ? "after" : "before")} this point differs from the baseline.");
                break;
            case WalkOutcome.NoneDiffers:
                Say($"No section of \"{label}\" differs from the baseline.");
                break;
            default:
                Say($"Not yet: \"{label}\" is still being compared with the baseline.");
                break;
        }
    }

    /// <summary>
    /// Puts the keyboard in the pane <paramref name="step"/> goes to and its caret at the start of the section's
    /// heading, with nothing selected, and scrolls the heading's row to the top of the view — plan 00038 decisions 2,
    /// 7 and 8. The mark and the line follow the caret, as for a click.
    /// </summary>
    private void Land(WalkStep step, bool forward)
    {
        if (PaneOf(step.Side) is not { } pane || step.Section is not { } section)
        {
            return;
        }

        // A landing says its section whether or not the window named it already.
        NameNothing();
        pane.TextArea.Focus();
        pane.TextArea.ClearSelection();
        Caret caret = pane.TextArea.Caret;
        if (caret.Line != section.FirstLine || caret.Column != 1)
        {
            caret.Position = new TextViewPosition(section.FirstLine, 1);
        }

        // A caret already at the heading does not move, and its pane may have the keyboard already: neither names it then.
        NameAtCaret(step.Side);
        caretPlaced = true;

        // The heading's own row, below any padding the other pane's lines put above it.
        pane.ScrollTo(section.FirstLine, 1, VisualYPosition.TextTop, 0, 0);
        if (step.Outcome == WalkOutcome.CameRound)
        {
            Say($"{OutcomeText.Text} Came round to the {(forward ? "first" : "last")} section that differs.", names: true);
        }
    }

    /// <summary>The pane on <paramref name="side"/>, once the view's template has made it.</summary>
    private DiffPanePresenter? PaneOf(DiffSide side) => side == DiffSide.Left ? leftPane : rightPane;

    private void OnTake()
    {
        ReviewSession review = session!;
        if (SectionFor(review, ReviewVerb.Take) is not { } section)
        {
            return;
        }

        string from = review.Current.Candidate.Label;
        Decide(
            () =>
            {
                TakeResult result = review.Take(section);

                // Its edit may have moved the left's caret, which named a section nobody pointed at.
                NameSection(DiffSide.Right, section);
                ReviewLog.Took(ReviewLogging.Review, section.HeadingPath, from, result);
                return result switch
                {
                    TakeResult.Unchanged => $"Nothing changed: {MarkdownOutline.Spoken(section.HeadingPath)} from \"{from}\" is already the baseline's version.",
                    TakeResult.Inserted => $"Took {MarkdownOutline.Spoken(section.HeadingPath)} from \"{from}\", new to the baseline.",
                    _ => $"Took {MarkdownOutline.Spoken(section.HeadingPath)} from \"{from}\" in place of the baseline's version.",
                };
            },
            reason => ReviewLog.Refused(ReviewLogging.Review, ReviewVerb.Take, section.HeadingPath, from, reason));
    }

    private void OnLeave()
    {
        ReviewSession review = session!;
        if (SectionFor(review, ReviewVerb.Leave) is not { } section)
        {
            return;
        }

        string from = review.Current.Candidate.Label;
        Decide(
            () =>
            {
                review.Leave(section);
                ReviewLog.Left(ReviewLogging.Review, section.HeadingPath, from);
                return $"Left {MarkdownOutline.Spoken(section.HeadingPath)} from \"{review.Current.Candidate.Label}\" out of the baseline.";
            },
            reason => ReviewLog.Refused(ReviewLogging.Review, ReviewVerb.Leave, section.HeadingPath, from, reason));
    }

    private void OnDefer()
    {
        ReviewSession review = session!;
        if (SectionFor(review, ReviewVerb.Defer) is not { } section)
        {
            return;
        }

        string from = review.Current.Candidate.Label;
        Decide(
            () =>
            {
                review.Defer(section);
                ReviewLog.Deferred(ReviewLogging.Review, section.HeadingPath, from);
                return $"Put {MarkdownOutline.Spoken(section.HeadingPath)} from \"{review.Current.Candidate.Label}\" off for this session.";
            },
            reason => ReviewLog.Refused(ReviewLogging.Review, ReviewVerb.Defer, section.HeadingPath, from, reason));
    }

    private void OnDrop()
    {
        ReviewSession review = session!;
        if (SectionFor(review, ReviewVerb.Drop)?.HeadingPath is not { } path)
        {
            return;
        }

        Decide(
            () =>
            {
                WalkPlace place = review.Drop(path);

                // Its edit left the caret in a section beside the one it removed, which nobody pointed at: the window
                // names none, and the section walk goes on from where the section was, to that one.
                NameNothing();
                dropped = place;
                ReviewLog.Dropped(ReviewLogging.Review, path);
                return $"Dropped {MarkdownOutline.Spoken(path)} from the baseline.";
            },
            reason => ReviewLog.Refused(ReviewLogging.Review, ReviewVerb.Drop, path, candidate: null, reason));
    }

    private async void OnSave()
    {
        // ⚠ async void, as a click handler is: a command returns nothing to await. Each way a save is
        // expected to fail is caught and said in the window; anything else is a defect, and reaches the
        // dispatcher as an exception from any other click would.
        ReviewSession review = session!;

        // ⭐ Decision 11 warns rather than refuses. A save over stale candidates says where they are stale and
        // writes nothing; saved again over the same staleness and the same text, it goes ahead, and anything
        // changed in between is asked about again.
        IReadOnlyList<StaleSection> stale = review.Staleness();
        string accumulator = review.Accumulator;
        bool acknowledged = warned is { } warning
            && string.Equals(warning.Accumulator, accumulator, StringComparison.Ordinal)
            && warning.Stale.SequenceEqual(stale);
        if (stale.Count > 0 && !acknowledged)
        {
            warned = (stale, accumulator);
            ReviewLog.SaveWarned(ReviewLogging.Review, stale.Count);
            Say($"Not saved yet: the baseline changed after these were reviewed, where each carries its own version — {stale.Spoken()}. "
                + "Save again to accept that, or review them first.");
            return;
        }

        string? path;
        try
        {
            path = await ChooseSavePath();
        }
        catch (Exception ex) when (ex is InvalidOperationException or PlatformNotSupportedException)
        {
            ReviewLog.SaveNoDialog(ReviewLogging.Review, ex);
            Say("Not saved: there is no file dialog here.");
            return;
        }

        if (path is null)
        {
            ReviewLog.SaveCancelled(ReviewLogging.Review);
            Say("Not saved: no file was chosen.");
            return;
        }

        try
        {
            SavedBaseline saved = BaselineOutput.Write(review, path, stale);
            warned = null;
            ReviewLog.Saved(ReviewLogging.Review, saved.BaselinePath, stale.Count);
            Say($"Saved the baseline to {saved.BaselinePath}, its provenance to {saved.ReportPath}, and its decisions to {saved.DecisionsPath}."
                + (stale.Count > 0 ? " Its provenance lists the staleness accepted." : string.Empty));
        }
        catch (Exception ex) when (ex is SaveRefusedException or IOException or UnauthorizedAccessException)
        {
            if (ex is SaveRefusedException)
            {
                ReviewLog.SaveRefused(ReviewLogging.Review, ex.Message);
            }
            else
            {
                ReviewLog.SaveFailed(ReviewLogging.Review, ex);
            }

            Say($"Not saved: {ex.Message}");
        }
    }

    /// <summary>Asks where the baseline goes, in the platform's save dialog.</summary>
    private async Task<string?> ChooseInDialogAsync()
    {
        IStorageFile? file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save the baseline",
            SuggestedFileName = session is { } review ? System.IO.Path.GetFileName(review.Queue.Seed.Path) : null,
        });

        return file?.TryGetLocalPath();
    }

    /// <summary>
    /// Runs a decision and says what it did, or says the refusal that stopped it and hands the refusal's words to
    /// <paramref name="refusal"/>, which writes it to the review's log; a decision that runs writes its own line.
    /// </summary>
    private void Decide(Func<string> decision, Action<string> refusal)
    {
        try
        {
            Say(decision());
        }
        catch (DecisionRefusedException refused)
        {
            refusal(refused.Message);
            Say($"Not done: {refused.Message}");
        }
    }

    /// <summary>
    /// The section <paramref name="verb"/> acts on: the one the window names, while that is in the verb's own pane, the
    /// left for a drop and the right for the rest. Otherwise none, and the window says what it names instead and which
    /// pane to put the caret in, or that the pane's caret is in no section at all, and the press is written to the log.
    /// </summary>
    private MarkdownSection? SectionFor(ReviewSession review, ReviewVerb verb)
    {
        DiffSide side = verb == ReviewVerb.Drop ? DiffSide.Left : DiffSide.Right;
        if (named is { } own && own.Side == side)
        {
            return own.Section;
        }

        string act = verb.ToString().ToLowerInvariant();
        if (named is null && SectionAtCaret(review, side) is null)
        {
            ReviewLog.NoSection(ReviewLogging.Review, verb);
            Say($"Nothing to {act}: the caret in the {Spoken(side)} pane is above its first heading, in no section.");
            return null;
        }

        ReviewLog.NotMarked(ReviewLogging.Review, verb, named?.Side, named?.Section.HeadingPath ?? string.Empty);
        string instead = named is { } other
            ? $"{MarkdownOutline.Spoken(other.Section.HeadingPath)} is marked in the {Spoken(other.Side)} pane"
            : "no section is marked";
        Say($"Nothing to {act}: {instead}. Put the caret in the {Spoken(side)} pane, in the section to {act}.");
        return null;
    }

    /// <summary>What the window calls <paramref name="side"/>'s pane.</summary>
    private static string Spoken(DiffSide side) => side == DiffSide.Left ? "left" : "right";

    /// <summary>
    /// Follows both panes' carets, which the view's template makes: this window applies no theme of
    /// its own, so the template is applied once, and a pane a later one replaced would move no caret.
    /// It follows the panes' keyboard focus too, and keeps the panes, whose carets it reads and the section
    /// walk moves.
    /// </summary>
    private void OnViewTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        if (e.NameScope.Find<DiffPanePresenter>(SideBySideDiffView.RightPanePart) is { } right)
        {
            right.TextArea.Caret.PositionChanged += OnRightCaretMoved;
            right.TextArea.GotFocus += OnRightPaneFocused;
            rightPane = right;
            rightCaretAt = right.TextArea.Caret.Location;
        }

        if (e.NameScope.Find<DiffPanePresenter>(SideBySideDiffView.LeftPanePart) is { } left)
        {
            left.TextArea.Caret.PositionChanged += OnLeftCaretMoved;
            left.TextArea.GotFocus += OnLeftPaneFocused;
            left.TextChanged += OnLeftTextChanged;
            leftPane = left;
            leftCaretAt = left.TextArea.Caret.Location;
        }
    }

    /// <summary>
    /// The left pane has the keyboard, so a press of the section walk counts from its caret, and the window names the
    /// section there: a click where that caret already is, and F6, take the keyboard and move no caret.
    /// </summary>
    private void OnLeftPaneFocused(object? sender, RoutedEventArgs e)
    {
        keyboardPane = DiffSide.Left;
        NameAtCaret(DiffSide.Left);
    }

    /// <summary>The right pane has the keyboard, as <see cref="OnLeftPaneFocused"/> for the left.</summary>
    private void OnRightPaneFocused(object? sender, RoutedEventArgs e)
    {
        keyboardPane = DiffSide.Right;
        NameAtCaret(DiffSide.Right);
    }

    /// <summary>The left pane's caret raised a move, typing included.</summary>
    private void OnLeftCaretMoved(object? sender, EventArgs e) => FollowCaret(DiffSide.Left, ref leftCaretAt);

    /// <summary>The right pane's caret raised a move.</summary>
    private void OnRightCaretMoved(object? sender, EventArgs e) => FollowCaret(DiffSide.Right, ref rightCaretAt);

    /// <summary>
    /// Follows the caret in <paramref name="side"/>'s pane from <paramref name="at"/>, where it was last seen: the window
    /// names the section it is in now, and a press of the section walk counts from a caret from here on.
    /// ⛔ <b>A caret still at its line and column has not moved, whatever it raised.</b> The pane that has the keyboard
    /// settles its caret's visual column once a build puts padding above the caret's line, as after F8 onto a candidate
    /// with no line above its title, and a window that took that for a move would name a section nobody pointed at.
    /// </summary>
    private void FollowCaret(DiffSide side, ref TextLocation at)
    {
        if (PaneOf(side)?.TextArea.Caret.Location is not { } now || now == at)
        {
            return;
        }

        at = now;
        caretPlaced = true;
        NameAtCaret(side);
    }

    /// <summary>
    /// The accumulator's text changed. A section of it the window names is named again as the text has it now, since an
    /// edit can change its heading or its end under a caret that stays, as the Delete key does. An edit that took the
    /// caret with it raises that move as it ends, and <see cref="FollowCaret"/> reads it, so each key parses the
    /// accumulator once.
    /// </summary>
    private void OnLeftTextChanged(object? sender, EventArgs e)
    {
        if (named is { Side: DiffSide.Left } && leftPane?.TextArea.Caret.Location == leftCaretAt)
        {
            NameAtCaret(DiffSide.Left);
        }
    }

    /// <summary>
    /// The section at <paramref name="side"/>'s caret, or <see langword="null"/> where it is in none: the candidate's, or
    /// the accumulator's as a parse of the left's live text has it.
    /// </summary>
    private MarkdownSection? SectionAtCaret(ReviewSession review, DiffSide side)
    {
        int line = PaneOf(side)?.TextArea.Caret.Line ?? 0;
        return side == DiffSide.Left ? review.AccumulatorSectionAt(line) : review.CandidateSectionAt(line);
    }

    /// <summary>
    /// Names the section at <paramref name="side"/>'s caret, and says it on the line under the panes: for the candidate's
    /// what the durable store knows of it, and for the accumulator's that a drop removes it. A section named already is
    /// not said again, so a verb's outcome stands while the caret stays in the section it was left in. A caret in no
    /// section names none, and a line that was naming one goes with it.
    /// </summary>
    private void NameAtCaret(DiffSide side)
    {
        if (session is not { } review)
        {
            return;
        }

        (DiffSide Side, MarkdownSection Section)? before = named;
        MarkdownSection? section = SectionAtCaret(review, side);
        NameSection(side, section);
        if (section is null)
        {
            if (lineNames)
            {
                Say(string.Empty);
            }

            return;
        }

        // The accumulator is parsed afresh at each move, so one section is known by its pane, its heading and its line:
        // two sections under one heading path are two.
        if (before is { } last
            && last.Side == side
            && last.Section.FirstLine == section.FirstLine
            && string.Equals(last.Section.HeadingPath, section.HeadingPath, StringComparison.Ordinal))
        {
            return;
        }

        Say(
            side == DiffSide.Left
                ? $"{MarkdownOutline.Spoken(section.HeadingPath)} — in the baseline; Drop removes it."
                : $"{MarkdownOutline.Spoken(section.HeadingPath)} — {review.StandingOf(section).Spoken}.",
            names: true);
    }

    /// <summary>
    /// Makes <paramref name="section"/> the one the window names, and marks it in <paramref name="side"/>'s pane from its
    /// heading to its last line of text, the other pane's mark cleared; or names and marks none. It is called for every
    /// move of a caret and every edit of a section named in the accumulator, because an edit can move a section's end
    /// under the same heading.
    /// </summary>
    private void NameSection(DiffSide side, MarkdownSection? section)
    {
        dropped = null;
        named = section is null ? null : (side, section);
        LineRange? range = section is null ? null : new LineRange(section.FirstLine - 1, section.ContentLastLine - section.FirstLine + 1);
        View.LeftEmphasis = side == DiffSide.Left ? range : null;
        View.RightEmphasis = side == DiffSide.Right ? range : null;
    }

    /// <summary>Leaves the window naming no section, in neither pane, until a caret moves or a pane takes the keyboard.</summary>
    private void NameNothing()
    {
        dropped = null;
        named = null;
        View.LeftEmphasis = null;
        View.RightEmphasis = null;
    }

    /// <summary>Where the right pane is in the queue, and how far its candidate is from the seed.</summary>
    private void ShowPosition()
    {
        ReviewSession review = session!;
        QueuedCandidate current = review.Current;
        PositionText.Text =
            $"Candidate {review.Position + 1} of {review.Queue.Items.Count}: \"{current.Candidate.Label}\", "
            + $"{current.Changes} {(current.Changes == 1 ? "change" : "changes")} against the seed \"{review.Queue.Seed.Label}\"";
    }

    /// <summary>
    /// Says <paramref name="line"/> under the panes: what a command did, unless <paramref name="names"/> says it names
    /// the section the window names.
    /// </summary>
    private void Say(string line, bool names = false)
    {
        OutcomeText.Text = line;
        lineNames = names;
    }

    /// <summary>Waits for a resize to rest, on the view's clock — the system's here, a test's hand-advanced one under test.</summary>
    private void ScheduleSize()
    {
        resizing?.Dispose();
        resizing = View.TimeProvider.CreateTimer(
            _ => Dispatcher.UIThread.Post(() =>
            {
                resizing?.Dispose();
                resizing = null;
                WriteSize();
            }),
            state: null,
            ResizeRest,
            Timeout.InfiniteTimeSpan);
    }

    /// <summary>Writes the window's size and scaling, when they differ from the last written.</summary>
    private void WriteSize()
    {
        (int Width, int Height, double Scaling) now = (
            (int)Math.Round(ClientSize.Width),
            (int)Math.Round(ClientSize.Height),
            RenderScaling);
        if (now == sizeWritten)
        {
            return;
        }

        sizeWritten = now;
        ReviewLog.WindowSize(ReviewLogging.Review, now.Width, now.Height, now.Scaling);
    }

    /// <summary>
    /// The window's own command type; the library's is internal, as a host's would be its own. A key binding hands
    /// its command <see cref="ReviewLog.Keyboard"/> as its parameter and a button hands none, so the command knows
    /// what ran it.
    /// </summary>
    private sealed class ReviewCommand(Action<string> execute, Func<bool> canExecute) : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => canExecute();

        public void Execute(object? parameter)
        {
            if (canExecute())
            {
                execute(parameter as string ?? ReviewLog.Button);
            }
        }

        internal void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
