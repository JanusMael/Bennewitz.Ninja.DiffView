# AGENTS.md — `tests/DiffView.Avalonia.Tests/`

The controls' tests, headless, with the gates over both shipped assemblies, the documents and the scripts.
`tests/AGENTS.md` holds what both test projects share. Each heading below names the section of the root `AGENTS.md`
its rules came from, whose number the plans cite.

## Tests

- **Two controls read by one scan are anchored by their qualified names.** A finding's `Subject` is
  text and an anchor is a substring of it, so a control whose name contains another's stands in for
  it: `LeakControl` and `StockLeakControl` share `BNAQ1002`'s control scan, and while the first was
  anchored by `nameof`, a `LeakControl` that had stopped leaking passed on the stock one's finding —
  the mutation *BNAQ1002's DiffPlex control stops leaking* survived until both were anchored by
  `typeof(…).FullName`, in
  `AssemblyQualityTests.The_model_does_not_expose_the_diff_engine_on_its_public_surface`.
- **A guard is an assertion, so a gate file holds no `throw`.** A `?? throw` or a throwing switch arm is tripped by
  mutations and credited to nothing, which would put a guard beyond the check `scripts/AGENTS.md` makes of which
  assertion fails first; the harness refuses to start while any gate-file line throws. Setup that must fail — the
  runtime walk's failing build — lives outside the gate files, in `CompositeHost.FailingBuilder`.
- **An assertion that cannot fail at the current pin is marked, not claimed.** The line above it reads
  `// inert-at-pin: <package> <version>`, which excuses that one guard only while
  `Directory.Packages.props` pins the package at that version. A moved pin, or a mutation that trips the
  guard anyway, fails the run. No marker stands in the gate files at the current pins: the last one, on
  `BNXQ1004`'s `Skipped` guard, came off when `2026.3.925` made that guard able to fail and a mutation
  proved it.
- `PresenterHost` under `tests/DiffView.Avalonia.Tests/Presenter` is the fixture for presenter
  tests; `ThemeSwap` and `ThemeTargets` cover the ten theme targets.
- **A gesture that can run away is driven under `ScrollTripwire`**, so a regression fails its test rather
  than overflowing the stack and aborting the host. It listens through AvaloniaEdit's weak event manager,
  whose one subscription to a view is made in `TextArea`'s constructor, ahead of the selection handler's:
  so it runs first at every level of a recursion, and its throw unwinds one. Subscribed to the event
  directly, it would run after the handler that never returns. `CaretTripwire` is the same for a caret
  moved again by its own move's handler, where nothing scrolls: it counts what AvaloniaEdit's handler
  of that move, added ahead of the pane's, asks to be brought into view.
- `CompositeHost` keeps syntax highlighting **off** unless a test passes `syntax: true`, for the
  reason it keeps the caret from blinking: TextMateSharp tokenizes on its own thread, so a frame
  captured without waiting is a coin toss. A test that wants colour waits on
  `CompositeHost.PumpUntilAsync` with a `SyntaxProbe` condition — the built runs' foregrounds,
  which are readable the moment the line is rebuilt — never on a sleep. ⛔ **A test that captures a
  whole frame waits for every line, not one**: `DiffPanePresenter.SyntaxTokenized` on each pane, then a
  `Redraw()` of each. The colouring transformer colours a line from the tokens it has when the line is
  built and skips the redraw for a line outside the range it last saw, so one line's colours say
  nothing about the next: `SyntaxSnapshotTests` captured lines of both panes plain that way on a loaded box.
- ⛔ **A build is awaited, never pumped for.** `DiffBuildController.RunBuildAsync` runs the diff on the
  thread pool and posts its outcome to the dispatcher, so one `CompositeHost.Layout()` lands a build
  only when the pool happened to finish first: green on a fast desk, intermittently red on a slower
  runner, at the same commit. `CompositeHost.WaitForBuildAsync` is the wait, and `View.CurrentBuild`
  says whether there is one — a test asserting a state *before* a re-diff pins `Assert.Null` on it, so
  the premise cannot quietly stop holding when a verb starts re-diffing at once. `SideBySideDiffView.Revert`
  is that verb: it re-diffs through `ReDiffNow` rather than the debounce the hand-advanced clock never
  fires, and it replaces the whole text, so AvaloniaEdit keeps the pane's `CollapsedLineSection`s while
  every line they covered has gone — `DiffPanePresenter.CollapsedSectionCount` still counts them with
  the height tree holding nothing collapsed at all, which is why the count is no evidence that a fold
  is in place. The folds come back from the re-diff's `RefreshFolds` and from nothing else. Test
  `EditUnderFoldTests.A_revert_after_a_same_line_edit_leaves_each_fold_over_the_lines_it_covered`, which
  holds its own build on a gate so that middle state can be read at all.
- ⛔ **And a state a build has not reached yet is read with the build held on a gate.** `RunBuildAsync` awaits
  its build's task with `ConfigureAwait(false)`, and an await of a task already finished continues where it
  is: on the UI thread that is inline, so a build can complete before the assignment that started it
  returns, and a small fixture's does when the runner descheduled the thread between the two. `main`'s
  Culture Leg went red that way on 2026-11-10, and the three tests that read `Building` straight after an
  assignment now hold their builds until they have read it, as the test above does. Test
  `ViewerStateTests.All_three_views_carry_the_same_pseudo_classes_through_the_same_states`; `DECISIONS.md`,
  *A state before a build lands is read with the build held*. **`CurrentBuild` and `CurrentFind` are `null` once
  the work has landed, inside its own start too**, which is what lets a test pin `Assert.Null` on one, and the
  view's `Worker` is how a test has a build land there every time. And a test that cancels held work waits
  first for the pool to have started it: cancelled sooner it never runs, and the test passes with nothing
  shown. Tests
  `InFlightTests.A_build_that_lands_before_its_start_returns_leaves_none_in_flight_in_the_side_by_side_view`,
  `InFlightTests.A_source_cleared_as_its_build_ends_leaves_the_side_by_side_view_empty`.
- `InlineHost` under `tests/DiffView.Avalonia.Tests/Inline` is `CompositeHost`'s unified twin —
  the same hand-advanced clock, the same zero-time builder, the same syntax rule. A test that
  reads what a margin or a background renderer *drew* captures a frame (`Capture()`); a layout
  pass alone does not redraw a margin.
- `ViewerHost` under `tests/DiffView.Avalonia.Tests/Viewer` is `CompositeHost`'s twin for
  `DiffViewer` — the same clock, builder and syntax rule. It exists because `CompositeHost.View` is
  typed as the editor, so none of the coverage written against it reaches the viewer. A test that
  shows an editor and a viewer side by side focuses a pane just before pressing keys in its window:
  keyboard focus belongs to one device, and focusing the second window's pane takes it from the first.
- Rendered text must be machine-independent (`SmokeSnapshotTests`, `PresenterSnapshotTests`) — no
  build time, no machine's font. Static seams: `DebugFlags.ResetForTesting`,
  `DiffViewStrings.ResetForTesting`, `DemoLogging.ResetForTesting`.
- **The snapshot comparer tolerates anti-aliasing, not glyphs, and this is the trap that recurs.**
  `VerifySetup.ChannelTolerance` and `VerifySetup.MaxDifferingFraction` exist so a platform's
  anti-aliasing does not fail a frame; the cost is that a change smaller than that fraction passes
  every snapshot *while the frames still depict the old drawing*. A redrawn arrow, a swapped
  marker glyph, a new chip behind one and plan 00008's realigned headers have each done it in this
  repository — every baseline green, every baseline stale. **A snapshot is never the guard for
  anything smaller than a row.**
  Put a pixel assertion beside the capture (`PixelProbe`, `PresenterHost.Near`,
  `PresenterHost.Token`) and let the PNG be what a reviewer looks at.
- To find what a small change actually moved: set `VerifySetup.MaxDifferingFraction` to zero,
  **leaving `ChannelTolerance` at 8**, run once, regenerate exactly the baselines that fail,
  restore the constant. Promoting every `.received.png` blindly is not the same thing — it
  rewrites frames a change never touched.
- **Do not zero `ChannelTolerance` as well.** It absorbs sub-perceptual anti-aliasing, and some
  frames carry a few pixels of it that reproduce run to run: zeroing it reported two
  `SyntaxSnapshotTests` frames as moved by a change to the copy arrow, which those frames do not
  even draw. The differences were 3 and 5 of 255 in a single-pixel column; the genuinely changed
  frames differed by 121 to 143. The fraction is what hides a real change, and the fraction alone
  is what the sweep should remove.
- **A captured frame cannot show that a margin was invalidated.**
  `Window.CaptureRenderedFrame` draws only what was invalidated — a control whose brush changed
  with nothing invalidating it keeps its old colour in the next frame, its `Render` not called —
  but a margin is invalidated by more than its own notice. AvaloniaEdit's `AbstractMargin`
  invalidates itself on every `VisualLinesChanged`, and clearing a selection makes the text view
  rebuild its lines, so `CopySelectionTests` pass, the selection arrow's clearing test among them,
  with the number margin's own invalidation taken out. Where a margin's contract is *when* it
  repaints rather than what it paints, assert the notice reaching it
  (`DiffLineNumberMargin.SelectionNotices`), not the pixels afterwards. A control nothing else
  invalidates is another matter: its frame shows a missing invalidation as the pixels it kept.
- **A frame is not evidence for a few pixels either, and the tail bar is the measured case.**
  Removing `CopyArrowGlyph`'s tail bar leaves all twelve `SelectionArrowSnapshotTests` frames
  green; the guard is
  `CopySelectionTests.The_selection_arrow_carries_the_palette_s_share_of_shape`, which reads the
  tail as luminance against the gutter — 9 inked rows of a 12 px zone with the bar, 5 without.
- A reported rectangle cannot show that a drawing is where it should be, because a drawing that
  strays reports where it strayed to. Where position matters, assert it against something the
  decorator does not choose: `DiffLineNumberMargin.LastColumnRight` names the edge the numbers
  were aligned to, which is why a copy arrow shifted four pixels survived every other assertion,
  and `LastColumnLeft` where the widest of them begins, which the headers are held to.
- `AccessibilityCoverageTests` derives its element set from the library — every public `Control` it
  ships, less `Excluded`, plus the framework names in `LiveFrameworkElements` and `ForwardCover` — so
  every pane in a view carries `AutomationProperties.Name` and a new public control is covered the
  moment it exists. Each name is floored on its own: one that covers nothing fails, and so does a
  forward-cover name that starts covering something. Its scan of `src` is accounted for subject by
  subject — the library, the demo and `AgentBaseline`'s review window, each with a floor of its own — so
  a further markup-bearing project under `src` makes the accounting false until it has a subject and a
  floor too, the way `BaselineWithin` came with the review window's first markup.
- **A test that hit-tests draws a frame first.** Avalonia hit-tests the scene the compositor last rendered, not the
  layout, so a control just shown hit-tests to whatever was drawn there before it — the find bar's centre landed on
  the pane below until a frame was drawn. `Window.CaptureRenderedFrame` draws one, and the peer walk in
  `AccessibilityCoverageTests` calls it before each state's hit-tests. The general lesson is XamlQuality's, in
  Inspections' documents.
- **An id a test asserts is read off the attached property first.** Avalonia derives an id from a
  control's `Name` when none is set, so an explicit id equal to the `x:Name` is indistinguishable at run
  time from the derived one, and a lookup alone cannot fail when the explicit id is deleted:
  `DemoViewTests.Each_view_is_found_by_its_own_explicit_id_while_it_is_the_one_on_screen`.
- **A reading that asserts only that nothing wrong was found carries a positive control**, because it
  passes when it reads nothing. Plan 00026's id readings each have one, with a mutation that blinds the
  reading and trips it first: the walk's requirement is refused when empty, the off state must still
  find the parts left on, and every menu that opens must show its entries.
- **A test that asserts English text says so, with `[EnglishChrome]`.** `HeadlessTestApp` pins the
  UI culture to `en-US` and `DIFFVIEW_TEST_UI_CULTURE` flips it; CI's `culture-leg` job flips it to
  `de-DE` over the whole suite. A test that fails only there was asserting English without saying
  it wanted English — invisible on an English runner, red on a German desk. The attribute is the
  claim that this test is about the English words, and it belongs on the **method**; on a class it
  is shorthand for *every test in this class is a frame*, which also silently covers whatever the
  class gains later. A new test carries no pin by default and is therefore in the leg, which is the
  way round it should be.
- **Pin, do not soften.** The cheap repair for an assertion of English text is to resolve the same
  key on both sides of the comparison — `Assert.Equal(DiffViewStrings.Get(key), control.Text)` —
  and it passes in every culture while asserting almost nothing, because a control wired to the
  wrong key moves both sides together. Soften only where the test's subject really is the wiring,
  and say so at the call site. `MinimapLaneTests.The_tooltip_names_the_lane` is the case that shows
  the cost: it asserts one tooltip contains `"left"` and a second does not, and under German the
  second half passed vacuously while the first failed.
- **The pin is a scope, never an assignment.** `EnglishChromeAttribute` opens
  `DiffViewStrings.Override` before each test and disposes it after. Pinning
  `DiffViewStrings.Localization` once at start-up was measured and recovers 16 of 94:
  `LocalizationTests` assigns the seam and calls `ResetForTesting` in a `finally`, both by design,
  and the serial run reverts every test after it to the machine's language.
- **A click a test aims at a part by its place is refused outside the window.** Such a click lands on nothing and
  reads as the part ignoring it. The find bar's row did that while it was one line: in the default font of the Linux
  the culture leg runs German on, its Close button began past the edge of a 900-pixel window, and the same test
  passed on Windows in German and on Linux in English. The row wraps now (§6), and `InteractionLogTests.ClickPart`
  refuses such a point and names where the part was.

## The composite

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| A rendered frame carries no machine-specific text: `CompositeHost.ZeroTimeBuilder` zeroes the build time in the test host, and the demo loads its sides on `Opened` so the smoke test can install it first | Snapshots drift by build time | `CompositeHost`, `MainWindow.OnOpened`, `SmokeSnapshotTests` |
