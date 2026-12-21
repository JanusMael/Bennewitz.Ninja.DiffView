# AGENTS.md — cross-file contracts for DiffView

> Audience: an agent returning to DiffView cold. Purpose: surface the contracts that are not
> visible from a single-file read, so an invariant is not broken by accident. Narrative context
> lives in [`README.md`](README.md), the plan under `plans/`, [`DECISIONS.md`](DECISIONS.md) and
> [`PROGRESS.md`](PROGRESS.md); this file is the shape ClaudeForge's `AGENTS.md` set.

This file is **fact-shaped**: every claim cites a file, a type, a member or a test name, so
drift surfaces as a missing symbol under `grep`, not as stale prose. No source-line numbers,
no dates, no counts.

## 1. Hard invariants

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| The editor's document is the source text; padding is rendered, never inserted as lines | Offsets between the model and the editor drift; a re-diff destroys caret, selection and the undo stack | `DiffPanePresenter.Document` is assigned by the host only; `PaddingElement` has `documentLength` 0; test `DiffPanePresenterTests.The_document_text_equals_the_source_text_and_the_line_counts_agree` |
| Padding is the first of the text view's element generators, ahead of the single-character generator AvaloniaEdit creates in the `TextView` constructor: where two generators want one offset, the first to build an element with a length takes it and the rest are not asked, and padding has no length | A padded line whose first character that generator draws — a space or a tab while whitespace shows, a control character always — renders without its padding, every row below it slips against the other pane, and a copy arrow drawn in the missing padding lands on the next line's number | `DiffPanePresenter` constructor, `ElementGenerators.Insert(0, …)`; tests `ViewOptionsTests.Showing_whitespace_keeps_the_padding_of_a_line_that_begins_with_it`, `ViewOptionsTests.A_padded_line_keeps_its_padding_whatever_character_it_begins_with` |
| Bringing the caret into view brings its line's own row, with the border asked for, and a rectangle that already covers the viewport from top to bottom leaves it where it is. AvaloniaEdit's caret brings itself in as its whole visual line, a padded line's padding too, and `TextView.MakeVisible` alternates between the edges of a rectangle taller than the viewport. `DiffTextView` changes that and nothing else; it is reached through `DiffTextArea`, which re-adds the two tunnel key handlers AvaloniaEdit's protected constructor leaves out and, like the view, keeps AvaloniaEdit's style key | A drag over a padded line taller than the pane overflows the stack, AvaloniaEdit's selection handler bringing the caret in again on every scroll it causes — AgentBaseline died that way on 2026-11-19; Up onto such a line scrolls its own row out of view; a pane shorter than a row flips the same way with no padding at all | `DiffTextView.MakeVisible`, `DiffTextArea`, the `DiffPanePresenter` constructor; tests `DiffTextViewTests`, whose drags run under `ScrollTripwire` (§5) |
| A rebuild never replaces a `TextDocument`: assigning `DiffPanePresenter.DiffDocument` swaps `PaneMetadata`, redraws and re-primes | Caret, selection, scroll offset and undo lost on every rebuild | `DiffPanePresenter.ApplyMetadata` |
| Metadata access is bounds-checked and version-stamped: an unknown line is `Unchanged` with no padding, and `PaneMetadata.Version` is the model's `SideBySideDocument.Version` | A keystroke between two builds throws from a renderer | `PaneMetadata.KindOf`, `PaneMetadata.PaddingFor`; test `DiffPanePresenterTests.Metadata_for_a_different_document_renders_unknown_lines_as_unchanged_and_never_throws` |
| `PaneMetadata` is the only place the editor's 1-based line numbers meet the model's 0-based lines | Off-by-one kinds or padding on the wrong line | `PaneMetadata` |
| Workers never touch a `TextDocument`; AvaloniaEdit enforces owner-thread access | `InvalidOperationException` from `TextDocument.VerifyAccess` | `DiffDocumentBuilder.Build` takes `PaneSource` text; `DiffSearch.Find` reads `IPaneText`, which the composite supplies as `DocumentPaneText.Capture` — an immutable snapshot plus the line table, both taken on the UI thread |
| `SearchPanel.Uninstall()` runs in `DiffPanePresenter.OnApplyTemplate`, after the base call, because `TextEditor.OnApplyTemplate` installs one on every template application (the panel is null in the constructor) | Ctrl+F opens AvaloniaEdit's panel over the composite's find bar; a null reference in the constructor | `DiffPanePresenter.OnApplyTemplate`; test `DiffPanePresenterTests.No_search_panel_is_installed` |
| Every decorator is a fault boundary: it catches, reports once through `DiffPanePresenter.ReportFault`, and disables itself; the text layer always renders | A throwing renderer takes down every frame | `GuardedBackgroundRenderer.Draw`, `DiffMargin.Render`, `PaddingElementGenerator`, `DiffPanePresenter.PrimeNow`, `DiffPanePresenter.OnCaretPositionChanged`; tests `A_throwing_renderer_raises_RenderFault_once_disables_itself_and_the_text_still_renders`, `A_throwing_generator_raises_RenderFault_once_and_the_lines_render_without_padding` |
| A new model re-enables every decorator | A decorator stays dark after the input that broke it is gone | `DiffPanePresenter.ResetFaults`, called from `ApplyMetadata` |
| No renderer or margin reads `TextView.VisualLines` while `TextView.VisualLinesValid` is false | `VisualLinesInvalidException` during layout | `GuardedBackgroundRenderer.Draw`, `DiffMargin.Render` |
| Line splitting agrees three ways: `LineSplitter`, DiffPlex `LineChunker`, AvaloniaEdit `NewLineFinder` | Kinds and padding land on the wrong lines for CR or mixed input | `DiffPane.Lines` count equals `TextDocument.LineCount`; test `DiffPanePresenterTests.The_model_and_the_editor_count_the_same_lines_on_mixed_line_endings` |
| Document text is never logged | A secret under comparison lands in a log file | `DiffPanePresenter.ReportFault` goes through `DiffViewLog.RenderFault`, which logs decorator, side, line number and — for a grammar — its language, never text |
| The interaction lines are `DiffViewLogCategories.Interaction` at `Debug`, and that category's level is the whole switch — there is no property beside it. They are every act on the library's own surfaces: a pane's clicks, selections and folds, and since plan 00037 the key map's commands, the menus' choices, the find bar's acts, the copies, the edits once they rest, a save's outcome, the connector's and the map's clicks and drags, the chrome's buttons, and where a navigation landed | A host at the usual `Information` is shown every click and every command; or a second switch disagrees with the first | `DiffViewLog`'s interaction methods, `PaneClick` through `MapDrag`; test `InteractionLogTests.A_host_logging_at_Information_is_told_nothing` |
| Every line is the family's form: a tag, `[Area.Kind]`, then `key=value` pairs and nothing else; free text quoted by the template, `path="{Path}"`; no hole carrying `:l` or any other format; a warning or an error saying why in `reason="…"`; and every value handed to a hole a string or a number — an enum by its name, a flag as `true` or `false` | A line that reads one way in a family sink and another in the library's tests: a family sink renders `{Message:lj}`, which writes an enum handed over as itself quoted, `button="Left"`, and a flag `true`, where `Microsoft.Extensions.Logging`'s own formatter writes the enum bare and the flag `True`; and `:l` on an enum makes `Enum` throw a `FormatException` from inside the log call | `DiffViewLog`; tests `LogFormTests.Every_template_a_project_under_src_hands_a_log_call_is_in_the_familys_form`, `LogFormTests.Every_line_the_library_writes_reads_the_same_in_a_family_sink_as_under_Microsoft_Extensions_Logging` and `DemoActionLogTests.The_library_s_interaction_lines_reach_the_demo_s_log_at_the_level_it_keeps`, each reading a line as `FamilySink.Render` writes it — never through `LogEvent.RenderMessage`, which quotes every string itself |
| The unified view's pane document is the exception to the rule above, and the only one: `InlineDiffView` composes it from both sides and rewrites it when the model changes, which is why that pane is read-only and why its sides' documents stay off screen | An edit lands in a document that is half one file and half the other, or the composed text stops matching the unified table | `InlineDiffView.ComposeUnifiedText`; §7 |
| Syntax highlighting is a foreground: TextMate colours the tokens and nothing else, so the row fills, the word pieces, the match highlights and the selection all compose over it | Colours fight, or a grammar hides the diff | `SyntaxHighlighting` installs `AvaloniaEdit.TextMate` and sets a grammar and a theme only; test `SyntaxSnapshotTests.Syntax_colour_and_the_inserted_fill_compose_on_the_same_row` |
| A grammar is chosen from `DiffPanePresenter.SyntaxFileName`'s extension; no extension, or one no grammar claims, is plain text and **not** a fault | A `.txt` pair puts the control in `Degraded`, or an unknown file throws | `SyntaxHighlighting.GrammarFor`; tests `SyntaxTests.An_extension_no_grammar_claims_leaves_plain_text_and_the_state_stays_ready`, `SyntaxTests.A_source_with_no_name_at_all_stays_plain_text` |
| No namespace this repository authors carries a segment matching the root namespace of an assembly it references | C# walks enclosing namespaces before global, so `Avalonia.Media.Color` resolves to *our* `…DiffView.Avalonia.Media.Color` and fails with CS0234; every use needs `global::` until the segment is renamed | `BNCQ1004`, which refuses such a segment at the build in every project and script, `ShadowControl.cs` suppressing it at its one line because the shadow is that file's point; `BNAQ1004` with `IncludingInternalTypes()` over both shipped assemblies, test `AssemblyQualityTests.No_shipped_namespace_shadows_a_referenced_root`, which replaced plan 00017's hand-rolled test in plan 00028, for what a suppression would let through; and `DiffCommand`'s cref, which stops compiling |
| The release pushes the packages it names, never a `*.nupkg` glob | A glob publishes whatever the solution happens to produce, irreversibly, on the first release that adds a packable project — `src/ThemeAudit` was that project until the analysis moved to `Bennewitz.Ninja.XamlQuality` | `.github/workflows/release.yml`; test `PackagingTests.The_release_workflow_names_the_packages_it_pushes` |
| `packages.push` names exactly what the solution packs and what each of the release's two publishing steps names | A project made packable and never classified is found on nuget.org, where an id cannot be withdrawn; or a step publishes less than the file says | `packages.push`, `.github/workflows/release.yml`; test `PackagesPushTests.The_file_names_exactly_what_the_solution_packs_and_the_release_publishes`; and `scripts/assert-packages.cs`, which the release runs over what it packed |
| The package version is the git tag, resolved by `scripts/release-target.cs` and carried by `/p:Version=` into **both** build and pack | `dotnet pack --no-build` reuses the build's output, so a version given to one and not the other packs the wrong thing silently; with neither, a release publishes `1.0.0` at a version that can never be reused; and a version whose quarter is not its date's, or one below the newest nuget.org lists, nuget.org takes for good | `.github/workflows/release.yml`, `scripts/release-target.cs`; test `PackagingTests.The_release_workflow_carries_the_tag_version_into_build_and_pack` |
| Every packable project carries a licence, an author, both URLs and tags | Each defaults to something wrong rather than failing: `Authors` and `PackageId` fall back to the assembly name, and a package with no licence expression passes nobody's compliance review | `Directory.Build.props` and each `.csproj`; test `PackagingTests.Every_packable_project_carries_the_metadata_a_consumer_needs` |
| Every control this library defines has an automation peer of its own — internal, beside its control, reached through an `OnCreateAutomationPeer` override — which is a control element of the type the control is to a person and advertises no pattern: the three views `Group`, the pane `Edit`, the header `Header`, the find bar `ToolBar`, the strip `StatusBar`, the map `ScrollBar`, the gutter and both margins `Custom`. **Save the inside of a pane**, `DiffTextArea` and `DiffTextView`, AvaloniaEdit's text area and text view subclassed: each keeps the stock peer, no control element, and the pane's peer stands for it | A search of UI Automation's control view finds no part of DiffView, because the stock `NoneAutomationPeer` is not a control element; or a checker reports a pattern a peer does not honour; or a control element at the text area sits between a pane and its margins | `DiffViewAutomationPeer`, `DiffPanePresenterAutomationPeer`, `DiffPaneHeaderAutomationPeer`, `DiffFindBarAutomationPeer`, `DiffStatusStripAutomationPeer`, `DiffMinimapAutomationPeer`, `ChangeConnectorGutterAutomationPeer`, `DiffMarginAutomationPeer`; `BNXQ1006` in test `AccessibilityCoverageTests.Every_themed_control_has_a_peer_of_its_own`, and test `AccessibilityCoverageTests.Every_control_of_ours_on_screen_is_a_control_element_of_its_type` over every concrete control type — `GetTypes`, so the internal margins count — less a subclass of AvaloniaEdit's `TextArea` or `TextView`, which test `AccessibilityCoverageTests.The_inside_of_a_pane_is_left_to_the_pane_in_the_control_view` holds to what a pane is built from |
| The pane's peer answers `HasKeyboardFocus`, `IsKeyboardFocusable` and `SetFocus` for its text area, because AvaloniaEdit's `TextEditor` is not focusable and the stock peer reads its owner's own focus | A harness asks a pane being typed into whether it has the keyboard and is told no, or `SetFocus` leaves the keyboard where it was | `DiffPanePresenterAutomationPeer`; test `PanePeerFocusTests.SetFocus_on_a_panes_peer_puts_the_keyboard_in_its_text_area_and_the_peer_says_so` |
| Every part carries an explicit `AutomationId`, unique within the part that owns it — a view's parts within the view, a pane's two margins within the pane, a menu entry within its menu. The templates declare theirs beside each part's `Name`; code declares the margins', in `DiffMargin`'s constructor, and the menu entries', through `DiffMenuItem.AutomationId`, which defaults to the verb's name and which `DiffPaneMenu.Build` sets on the `MenuItem`. The values are pinned in `fixtures/automation-ids.txt`, which a rename, an addition or a removal edits in the same change. No harness searches by a name | A search by name finds nothing in `de-DE`, the names being translated; an id derived from a `Name` moves when the part is renamed; two parts answer one search; a renamed id passes every other gate while every harness searching for the old one finds nothing | the control themes under `Themes/`, `DiffMargin`, `DiffMenuItem.AutomationId`, `DiffPaneMenu.Build`, `fixtures/automation-ids.txt`; tests `AccessibilityCoverageTests.Every_part_the_library_places_carries_an_explicit_automation_id` (`BNXQ1007`), `AccessibilityCoverageTests.Every_id_the_library_declares_is_found_once_within_the_part_that_owns_it`, `AccessibilityCoverageTests.Every_entry_of_every_menu_a_surface_opens_carries_an_id_unique_within_it`, `AccessibilityCoverageTests.Every_id_a_harness_searches_for_is_the_one_the_fixture_pins`; and `HostingGuideTests.The_guides_id_table_names_exactly_the_ids_the_fixture_pins`, which holds the hosting guide's table to the fixture both ways and its menu row to the rule the row states |
| The text area's margin host, an `ItemsControl` in `Themes/DiffPanePresenter.axaml`, is `AutomationProperties.AccessibilityView="Raw"`, so a margin's parent in the control view is its pane | Both margins sit under an unnamed `List` in every pane, which is what a harness walking the tree reports as their parent | `Themes/DiffPanePresenter.axaml`; test `AccessibilityCoverageTests.Every_control_of_ours_on_screen_is_a_control_element_of_its_type` |
| A part shown only on request — the map, the headers, the strip, the banner's action, the find bar — is hidden through `IsVisible`, never by a slot of no size or a width of zero | A harness finds a part nobody can see: a control merely shrunk stays effectively visible, and its peer stays in the tree | `BNXQ1008` in test `GridSlotTests.No_control_is_hidden_by_a_slot_of_no_size_alone`; the off state of test `AccessibilityCoverageTests.Every_id_the_library_declares_is_found_once_within_the_part_that_owns_it` |

## 2. Height priming

- **Triggers.** `DiffPanePresenter.RequestPrime` runs from `ApplyMetadata` (model or side changed)
  and `OnDocumentSwapped`. It primes at once when `CanPrimeNow` — the presenter `IsLoaded` and the
  text view's measure is valid, so the styled font has reached the text view — and otherwise
  leaves the prime pending for `DiffPanePresenter.OnLoaded` or the next `LayoutUpdated`,
  whichever comes first. `Loaded` is dispatched after the first layout pass and after that
  pass's `LayoutUpdated`, which is why `OnLoaded` is a trigger: without it only the padded lines
  inside the first viewport reach the height tree, and the extents are equal by luck when every
  padded line is visible (test `After_a_load_both_extents_are_equal_before_scrolling_and_the_renderer_sees_each_lines_kind`
  keeps one below the viewport). `OnLayoutUpdated` also re-primes when
  `PaddingHeightPrimer.LineHeightChanged` reports a moved default line height (a font change
  rebases plain lines only).
- **Redraw first.** `ApplyMetadata` calls `TextView.Redraw()` before priming so built lines
  carrying the old padding are dropped and the generator runs again.
- **Union rule.** `PaddingHeightPrimer.Prime` rebuilds the previous padded set together with the
  new one for the same `TextDocument`, because a line that lost its padding keeps its stale
  height until rebuilt. A document swap calls `PaddingHeightPrimer.Forget`.
- **Batches.** `PaddingHeightPrimer.BatchSize` carries the Phase 1 measurement; a `Redraw`
  separates batches, `InvalidateMeasure` closes the prime.
- **Extent equality** also relies on `TextEditorOptions.AllowScrollBelowDocument` being false,
  set in the presenter's constructor.
- Tests: `DiffPanePresenterTests.After_a_load_both_extents_are_equal_before_scrolling_and_the_renderer_sees_each_lines_kind`,
  `DiffPanePresenterTests.Assigning_a_new_model_reprimes_so_lines_that_lost_their_padding_return_to_one_row`.

## 3. Padding geometry

- `PaddingRun.Baseline` and `PaddingRun.Size` are the spike's formulas over `PaddingMetrics`;
  `PaddingElement` sits at the line start with `HandlesLineBorders` true and supplies a caret
  stop only when alone on the line.
- `DiffLineBackgroundRenderer.PaddingOf(VisualLine)` reads the padding a visual line actually
  carries from its element, never from the metadata, so a disabled generator leaves no phantom
  fills.
- **Caret column.** Visual column 0 of a padded line is the padding element's and holds no caret
  stop, so AvaloniaEdit moves a caret there to the text's first column, 1, when its position is next
  read; `DiffPanePresenter.NormaliseCaretColumn` reads it as the caret lands on a line the model
  pads, so that comes with the move that landed it and not as a second one later. ⛔ **It reads the
  column and never sets it.** The model can pad a line that was built without padding — one an edit
  moved to that number, until its re-diff lands, and every line once the generator has faulted — and
  a column set there is put back by the next read and set again until the stack overflows. Tests
  `CaretColumnTests`, under `CaretTripwire` (§5), and
  `PresenterPixelTests.Home_pressed_twice_on_a_padded_line_keeps_the_caret_on_the_first_text_column`.
- **Drawing the caret.** ⛔ **A frame never reads the caret's visual column**, nor its `Position`, which
  reads it too. Over a line a landing model has just padded that read moves the caret, its event has the
  pane ask for a repaint, and Avalonia refuses one during a render pass: the caret's renderer reports a
  fault, the view is `Degraded` and no caret is drawn until the next model. `TextBands.ForCaret` takes a
  position instead, the caret's `Location`, and in a box selection alone the visual column of the caret's
  last move, which is all that says how far past the end of its line the caret is; `DiffCaretRenderer`
  lets that column go as the box selection ends. Tests
  `CaretColumnTests.A_model_that_pads_the_carets_line_in_the_frame_its_blink_falls_in_leaves_the_caret_drawn`,
  `CaretColumnTests.A_caret_a_box_selection_takes_past_the_end_of_its_line_is_drawn_at_the_selections_corner`,
  `CaretColumnTests.A_box_selection_begun_where_an_earlier_one_was_cleared_draws_the_caret_where_it_is_now`.
- **Selection and caret.** The constructor makes `TextArea.SelectionBrush` transparent,
  `TextArea.SelectionBorder` null and `Caret.CaretBrush` transparent; `DiffSelectionRenderer` and
  `DiffCaretRenderer` draw from `TextBands` (`TextTop` to `TextBottom`). Test
  `PresenterPixelTests.A_selection_across_a_padded_line_paints_only_text_bands_and_the_caret_is_one_text_line_tall`.
- **Bringing into view.** The caret's rectangle on a padded line becomes the line's own row,
  `VisualTop + Above × DefaultLineHeight` and a line height tall, as `EmphasisRenderer` reads it,
  inflated by the border the caret was. Only a rectangle that is exactly the caret's visual line
  inflated by some border is the caret's; any other is brought in whole. Tests
  `DiffTextViewTests.Pressing_Up_onto_a_padded_line_taller_than_the_pane_keeps_its_own_row_in_view`,
  `DiffTextViewTests.A_rectangle_other_than_the_carets_is_brought_into_view_whole`.

## 4. Theming

- The control themes live in `Themes/DiffPanePresenter.axaml`, compiled as
  `DiffPanePresenterTheme`; the presenter's constructor merges that class into its own
  `Resources` and applies `DiffPanePresenter.TextAreaThemeKey` to its text area. A runtime
  `ResourceInclude` in code is IL2026 under the trim-check; the `x:Class` dictionary is not. The `DiffView.*` tokens come from the host's `DiffViewResources.ThemeUri`
  include; `DiffBrushes.Resolve` reads them on attach, `ResourcesChanged` and
  `ActualThemeVariantChanged`, with a hard fallback per token. ⚠ **A key the table misspells falls back to the Light
  palette's colour without a word**, so `BrushKeyTests.Every_key_of_the_brush_table_is_one_both_variants_of_the_palette_define`
  holds every key `DiffBrushes.KeyOf` gives to both variants of `DiffView.Tokens.axaml`: the table's keys among the
  palette's, never the palette's whole set, which the chrome's own keys widen. That test is why `Resolve`'s lookup
  carries `BNCQ3003`'s suppression, as the presenter's lookup of `TextAreaThemeKey` does because it throws on a key it
  does not find.
- **Each control of this library has its theme in a compiled dictionary of its own, merged by that
  control and holding nothing else**: `SideBySideDiffViewTheme`, `InlineDiffViewTheme`,
  `DiffViewerTheme`, `DiffPaneHeaderTheme`, `DiffStatusStripTheme` and `DiffFindBarTheme`, each
  compiled from the `Themes/` file named after its control — as the presenter's is, which holds the
  theme it applies to its text area beside its own. So no theme of ours is found twice on the way
  up from any element, and a view carries no theme for a part it does not host — the viewer, which
  has no find bar, holds no `DiffFindBarTheme`. ⚠ **The rule is about the
  resource path, not the files.** Before plan 00021 phase 3 every key already sat in one
  dictionary, and the path still found each twice: the headers, the strip and the find bar each
  merged the editor's whole dictionary beneath an editor that had merged it too. Tests
  `ControlThemeTests.No_theme_of_ours_is_found_twice_on_the_way_up_from_any_element`,
  `ControlThemeTests.The_viewer_carries_no_theme_for_the_find_bar_it_does_not_have`.
- `InlineDiffView`'s template is the editor's with one pane and no connector or map, and
  `DiffViewer`'s is the editor's without the find bar's row. The three view themes were written as
  copies of one another, so a pseudo-class one of them styles, all three style — test
  `ControlThemeTests.Every_pseudo_class_one_view_theme_styles_every_view_theme_styles`, which asks
  agreement and not coverage: most of the pseudo-classes the views publish are styled by none.
- `DiffLineNumberMargin` draws one column of the document's own numbers for a side's pane and two
  columns of the *sides'* numbers for a unified one, a context line filling both; each column is
  measured against its own side's line count (§7).
- Nothing under `src/DiffView.Avalonia/Themes` references a host theme key: `theme-audit report`
  scans that directory as the "DiffView" consumer and `ReferenceAuditTests` fails on drift.
- **A XamlQuality bump may move the compat dictionaries under `Themes/Compat` and `docs/theme-audit.md`**, which
  `ReferenceAuditTests` compares with a fresh run, writing each fresh file beside its stale one as `.received`. ⚠ The
  report's digest covers the dictionaries, so a report taken before a dictionary moved is stale again: take the
  dictionaries first and the report from a run after theirs, the order the test's own message gives.
- **A template edit regenerates `docs/template-parts.md`, and so may an AvaloniaEdit or XamlQuality bump**, the
  same edits `theme-audit report` asks after: `TemplatePartReferenceTests.The_committed_reference_equals_a_fresh_reading`
  fails on drift and writes the fresh reference beside the committed one, and `scripts/gen-template-parts` takes it.
  The test has no write mode, and its check runs first and writes nothing. It reads the gates' own control set,
  peer table and scan, and `BNXQ1003`'s reading through `TemplatePartRule.ReadParts`, and nothing of its own: since
  XamlQuality `2026.4.1109` the reading has an entry for `DiffStatusStrip` and `DiffPaneHeader` too, whose code
  declares no part, and a reading without those entries fails the check rather than leave the two out, as
  `tests/DiffView.Avalonia.Tests/Mutations/template-part-reference.json` proves.
- A new colour token goes into `DiffView.Tokens.axaml`, `DiffView.Tokens.ColorBlind.axaml` and
  `contrast-pairs.json` together; `ThemeResolutionTests.Every_DiffView_token_resolves_in_both_palettes`
  asserts the two palettes define the same keys.
- **A decorator that draws a ground *under* a glyph needs a `contrast-pairs.json` pair of its
  own.** The contract scored a marker against the plain gutter and the host page and nothing
  else, so a chip drawn behind one was outside what it could see, and a chip that failed the 3.0
  floor was designed, rendered and reviewed before anything measured it. The pairs holding
  `DiffView.Marker*Brush` against `DiffView.MarkerChip*Brush` are what closes that; anything new
  drawn behind a glyph adds its own.
- **An outline is scored against the ground; a fill is scored against its outline.** A closed
  glyph's outline carries the silhouette, so it is what makes the shape visible and it takes the
  3.0 floor against the gutter. Its fill is interior to the shape, and what has to hold of it is
  that it reads apart from the outline — 1.5, per the `DiffView.*ArrowFillBrush` pairs. Scoring a
  fill against the ground instead is a category error with teeth: it ruled every yellow out of the
  light gutter and so ruled out the hue that separates the two copy arrows, until the pairs were
  re-aimed. `DiffView.SelectionArrowFillBrush` sits at 1.51 in Dark, so that one is a real edge.
- The `DiffView.MarkerChip*Brush` tokens are **opaque**, and each is its marker composited over
  that variant's `DiffView.PaneBackgroundBrush` — not over the gutter it is painted on. Over the
  pane because that is the lighter of the two, which is what keeps a marker above its floor; a
  blend into the gutter darkens the ground towards the glyph and cannot reach 3.0 for
  `DiffView.MarkerModifiedBrush` at any alpha. Opaque because a colour computed over one surface
  and painted on another is not expressible as a translucent brush with an `over` key, and
  because `theme-audit` scores an opaque token directly. `DiffBrushes.MarkerChipFor` reads them.
- The **emphasis** a host marks, `LeftEmphasis` and `RightEmphasis`, is shaded by `EmphasisRenderer` on
  `KnownLayer.Background`, added right after `DiffLineBackgroundRenderer`: over the row tints and the current
  block's border, under the find matches, the selection and the text. A shaded row is the line's own, one line
  height below the padding its `PaddingElement` carries, read as `DiffLineBackgroundRenderer.PaddingOf` reads it, so
  padding is never shaded. `DiffView.EmphasisBrush` is translucent and its pair scores it over the pane alone, all one
  `over` key allows; `DECISIONS.md`, *A range a host marks is shaded indigo*, tables text in every other layering the
  shade sits in, so a change to a row tint, a word piece, the selection or a find highlight measures that table
  again. `ChangeMarkerMargin` runs a 2 px bar of `DiffView.EmphasisBarBrush` down the glyph column's outer edge
  beside the same rows, `EmphasisRenderer.Marks` deciding which for both: over a tinted row the shade only shifts the
  tint, so the bar is what shows the range's extent; `DECISIONS.md`, *A marked range has a bar in the glyph column*.
  Tests `EmphasisTests.The_shade_covers_exactly_the_marked_lines_rows_and_no_padding_row`, which reads the drawing
  order where it is kept, a few levels a channel being all a pixel could tell it by,
  `EmphasisTests.A_fold_reaching_into_the_range_shades_its_placeholders_row` and
  `EmphasisTests.The_bar_runs_down_the_glyph_columns_outer_edge_beside_the_marked_rows_alone`.
- The **view options** — `ShowWhitespace` (which covers spaces *and* tabs), `ShowLineEndings` and
  `TabWidth` (`IndentationSize`, coerced to at least 1) — are written onto the editor's
  `TextEditorOptions` by `DiffPanePresenter.ApplyDisplayOptions`, which also runs when a host
  replaces `Options` wholesale. None of them changes a row's height, so none re-primes; anything
  added here that *would* change a row's height must (test
  `ViewOptionsTests.A_tab_width_change_moves_text_sideways_and_leaves_the_rows_and_the_extents_alone`).
- The **pane font** is `SideBySideDiffView.PaneFontSize` / `PaneFontFamily`, and `double.NaN` /
  `null` mean "leave the pane theme's own": `ApplyPaneFont` clears the local value rather than
  writing a default over it. Inheriting `FontSize` into the panes does not work — the presenter's
  `ControlTheme` setter beats an inherited value. A size change re-primes through
  `PaddingHeightPrimer.LineHeightChanged`; test
  `ViewOptionsTests.A_font_size_change_re_primes_both_panes_and_leaves_their_extents_equal`.
- The **focus accent** is a collapsed overlay in the header's template (`PART_FocusAccent`, the
  `:pane-focused` pseudo-class, `DiffView.FocusAccentBrush`), never a border thickness: an
  unfocused header must lay out exactly as it did before it existed, so focus moves no row.
  `DiffBuildController.UpdateCaret` and `UpdateHeader` are the two places that set it.
- **A header's title and its focus accent start at its pane's first digit**, 6 px in: the header theme's `Padding`
  and `PART_FocusAccent`'s `Margin` each repeat `DiffLineNumberMargin`'s `HorizontalPadding`, which the theme cannot
  read. Nothing binds the three, so a change to one is a change to all three; the tests of `HeaderAlignmentTests`
  read `DiffLineNumberMargin.LastColumnLeft` and fail on whichever moves alone.
- The **syntax** theme follows `ActualThemeVariant` and nothing else: `ThemeName.DarkPlus` under
  Dark, `ThemeName.LightPlus` otherwise (`SyntaxHighlighting.ThemeNameFor`), re-applied from
  `DiffPanePresenter.OnThemeVariantChanged`. The colour-blind palette is a `DiffView.*` matter and
  does not reach it. The `RegistryOptions` is per pane, built on the first file with an extension,
  because TextMateSharp tokenizes on its own thread and reaches back into the registry.
- `DiffViewResources.MonospaceFontFamilyKey` is defined in `DiffView.axaml`;
  `HeadlessTestApp.Initialize` overrides it with the bundled font, which is what keeps the
  rendered snapshots machine-independent.
- `IsReadOnly` defaults to true through a local value in the presenter's constructor, because
  `TextEditor.OnIsReadOnlyChanged` applies the flag to the text area only when the property
  changes.
- `WordWrap` is forced off in `DiffPanePresenter.OnPropertyChanged`.

## 5. Tests

- Avalonia tests run serially (`xunit.runner.json`); a test that renders calls
  `TestLogSink.AssertNoWarnings` afterwards; a new headless test is proven able to fail before
  it is committed; `Perf` tests are excluded by default and `Reference` tests need the checkouts
  the `EnsureReferenceSources` target fetches.
- **Both headless test assemblies state the isolation they run under**, `[assembly: AvaloniaTestIsolation(AvaloniaTestIsolationLevel.PerTest)]`
  beside `AvaloniaTestApplication` in `HeadlessTestApp.cs` and `BaselineTestApp.cs`, because `BNCQ3004` asks that the
  choice be written. `PerTest` is the level both always ran under: ordinary tests share each assembly with the
  headless ones, and `PerAssembly` would hand them all one application.
- ⛔ **Under `PerTest` a headless test can be lost, and xunit 3.2.2 says nothing of it.** The session lets go of the UI
  thread as each test starts, and a thread that reads `Dispatcher.UIThread` or makes an Avalonia object before that
  test's setup takes it again owns it. The setup then throws before xunit has said that the test starts, and the test is
  missing from a run that passes, as every headless test is where the test application cannot be set up at all.
  `UiThreadClaim`, the last call of each test application's builder, takes the thread as the setup's first step and
  names a thread that got there first. It leaves under a microsecond of that moment and not none, so what notices is the
  count below. It goes once AvaloniaUI/Avalonia#22021 is mended, which the comment on the headless package's pin says to
  look for. Tests `HeadlessSetupTests.The_test_application_can_be_set_up`, an ordinary test because the error of one is
  kept, `HeadlessSetupTests.The_setup_of_a_headless_test_claims_the_UI_thread`,
  `HeadlessSetupTests.The_claim_comes_before_the_first_step_of_the_setup` and
  `HeadlessSetupTests.A_setup_that_finds_the_UI_thread_taken_names_the_thread_that_took_it`; `DECISIONS.md`, *A headless
  test that goes missing fails the run*.
- ⛔ **A test that awaits a dispatch to the headless session yields after it**, `await Task.Yield()`, whatever the
  dispatch did: its task completes on the session's thread and the test goes on there, and the next `[AvaloniaFact]`
  blocks that thread waiting for itself. `ConfigureAwait`, `ForceYielding` among its options, does not leave it.
- **The static-analysis gates' mutations are committed, not scratch: `scripts/mutate-gates.sh`.**
  Each mutation declares what must happen to it — a **named test** must fail, the **build** must
  reject it with a **named diagnostic**, or it must stay **green** because it encodes a gate's blind
  spot — and the harness compares its verdict against that declaration. `--list` names them,
  `--guards` lists the guards they must cover, `--only <text>` runs a subset. A gate whose mutation
  merely survives reports clean over a codebase that is not, which reads as coverage.
- **Three verdicts look like success and are not**, which is why `Expect` is compared rather than
  printed: a kill by a *different* test in the filtered class (`wrong-killer`), a kill by the
  *compiler* before the gate ran — or, for a mutation that exists to be a build kill, a failure without
  its diagnostic (`killed-by-the-build`; `AddPublicMember`'s comment records how easily an edit slips
  into that) — and a **test-host abort**, no summary outcome or `Failed!` with no failing test, per the
  bullet below (`aborted`). Each fails the run; an uncompared expectation would make `killed` mean only
  "the filtered class went not-`Passed!`".
- **A rule the compiler applies is proven by a build kill naming its id.** The XAML compiler's `AVLN1001` is
  what the accessibility gate's decision to assert no parse rests on; CodeQuality's rules that can fire in a
  project of this solution each plant their shape where the test project's build compiles it, so a release that
  silenced one shows as a survivor rather than as a build that stayed quiet. A rule for test code is planted in the
  test project and the rest in a shipped assembly, the UI assembly for a rule that is inert wherever xunit is
  referenced, as `BNCQ1014` and `BNCQ3003` are. A kill aimed at a suppression or an attribute the rule asks for
  plants by taking it away, as `BNCQ3003`'s and `BNCQ3004`'s do. A rule with nothing here to read has no kill, and
  `scripts/mutate-gates.cs` says beside the kills what each would need. Where a rule has a counterpart a gate applies
  to the compiled assembly, `BNCQ1004` beside `BNAQ1004` and `BNCQ1001` beside `BNAQ1001`, the plain shape is the
  build's kill and the same shape behind a `#pragma` that suppresses the rule is the gate's, because a suppression
  is how one would ship.
- ⭐ **A guard is proven only when a mutation makes it the FIRST assertion to fail**, because a test
  stops there and "killed by the test it names" says nothing about the assertions after that one. The
  harness derives every assertion in the gate files (`GateFiles`, plus the nuspec gate's method),
  attributes each failure to the gate-file line its trace stops on — mapped back through any edit the
  mutation made to that file — and a full run fails every assertion no mutation reached first. A
  `--only` run proves only what it reached and judges nothing. ⚠ **It cannot see an assertion that was
  never written**: a gate with no floor has no floor to trip, so a new or changed guard gets its
  blinding mutation in the same change.
- **Two controls read by one scan are anchored by their qualified names.** A finding's `Subject` is
  text and an anchor is a substring of it, so a control whose name contains another's stands in for
  it: `LeakControl` and `StockLeakControl` share `BNAQ1002`'s control scan, and while the first was
  anchored by `nameof`, a `LeakControl` that had stopped leaking passed on the stock one's finding —
  the mutation *BNAQ1002's DiffPlex control stops leaking* survived until both were anchored by
  `typeof(…).FullName`, in
  `AssemblyQualityTests.The_model_does_not_expose_the_diff_engine_on_its_public_surface`.
- **A guard is an assertion, so a gate file holds no `throw`.** A `?? throw` or a throwing switch arm
  is tripped by mutations and credited to nothing, which would put a guard beyond the check above; the
  harness refuses to start while any gate-file line throws. Setup that must fail — the runtime walk's
  failing build — lives outside the gate files, in `CompositeHost.FailingBuilder`.
- **An assertion that cannot fail at the current pin is marked, not claimed.** The line above it reads
  `// inert-at-pin: <package> <version>`, which excuses that one guard only while
  `Directory.Packages.props` pins the package at that version. A moved pin, or a mutation that trips the
  guard anyway, fails the run. No marker stands in the gate files at the current pins: the last one, on
  `BNXQ1004`'s `Skipped` guard, came off when `2026.3.925` made that guard able to fail and a mutation
  proved it.
- **The proof is point-in-time: a full run is owed after any change to a gate file, a gated subject or
  a pin.** A full run takes minutes and CI does not make one. What CI runs is `--guards`, on Linux in
  `build-and-test` — the standing half, in seconds: it lists the derived guards, judges each marker
  against the current pin, and exits non-zero on an expired marker or a gate-file `throw`. It proves no
  guard. Beside it CI runs `--check`, below, which proves none either.
- ⚠ **`MSB4236`, *The SDK 'Microsoft.NET.Sdk' specified could not be found*, part-way through a run is the .NET SDK
  being serviced under it, not a verdict.** On a Patch Tuesday Microsoft Update replaced SDK `10.0.403` by
  `10.0.404` while `mutate-behaviour --parallel 4` ran: every build started during the swap failed in a fraction of
  a second, which read as mutations not as declared and as shards that left no result, and builds started after it
  worked again. The installer's events in the Application log say when; run again what the window reached.
- **Two mutations must stay green, and that is asserted**: `PrivateAssets="all"` hides a used type
  from the nuspec gate, and Roslyn emits no reference for an unused package, so `BNAQ1003` and the
  nuspec gate are each blind to exactly what the other catches. A red there is `unexpected-red` and
  fails — the complementarity claim is the whole reason both are adopted.
- **`scripts/mutate-gates.sh` refuses to start on a dirty `src` or `tests`** unless `--force`,
  because it reverts both before every mutation and an earlier generation of these harnesses
  repeatedly destroyed uncommitted work that way. It also checks the revert *worked* afterwards, and
  reads `--untracked-files=all` so a `status.showUntrackedFiles=no` config cannot hide the file
  `git clean` is about to delete. What a mutation may touch is **derived**, not listed: the whole
  repository's status is compared before and after every edit, and anything written outside the
  reverted scope is put back and stops the run — it would otherwise be reported as a no-op, survive the
  revert, and contaminate every mutation after it. ⚠ **Edit nothing in the worktree while a run is in
  progress**: an edit outside `src` and `tests` reads as a mutation's stray, and is put back.
- ⭐ **`--parallel <n>` runs the whole set in `n` worktrees at once, and judges it as one run.** It cuts `n`
  detached worktrees from this checkout's state under the temp directory, runs a shard in each — every `n`th mutation,
  dealt round so the slow accessibility ones at the head of the list spread — has each write its verdicts
  and the guard lines it tripped first (`--emit`), and merges them into the judgement a sequential run
  makes. ⛔ **The merge refuses anything but every declared mutation exactly once**, from shards `k/n` of
  one `n` over one commit: a partial set proves only the guards it reached, so a lost shard fails the run
  rather than shrinking it, and a `--merge` run by hand refuses unless this checkout's state is the tree the
  shards ran over. **It never edits this checkout**, so the rule above does not bind it — edit while it
  runs. What it tests is what is here, uncommitted work included: the state goes through a temporary index
  into a tree and, where that is not `HEAD`'s, a commit no ref names, so a worktree reads as clean at the
  state it tests and no ref moves. Its shards skip `fetch-reference`, which no gate reads, and with
  `--throwaway` the closing rebuild, each worktree going with the run.
  Measured on the Windows box over 112 mutations: **27.8 min** sequential in this checkout, **26.6** in
  one worktree, **11.5** in four and **9.9** in eight, so four is where most of the gain is — and the
  four- and eight-worktree runs identical to the one-worktree run over the same commit in every verdict
  and every trip. `--shard k/n`, `--emit <file>` and `--merge <file>` are its parts, and each runs alone.
- **A `no-op` means the mutation matched nothing, and it fails the run.** It is *not* a surviving
  mutation and not a pass: the gate was never exercised. The code moved and the mutation needs
  re-pointing. When a construct is deliberately designed out of existence, its mutation is **deleted**
  and the plan records why — a permanently unappliable mutation is not evidence.
- ⭐ **Both harnesses keep their builds to themselves.** Each sets three things over the environment of
  every build and test run it starts. Avalonia's telemetry off and MSBuild's node reuse off: a reused worker node is handed to
  whichever build asks next, in any session, so anything that ends it ends the build holding it, and one run lost
  three mutations to `MSB4166` that way. And one `BuildTimestamp` for the run, which `Bennewitz.Ninja.AutoVersioning`
  hands to the compiler: before `2026.4.1116` it took one afresh at each evaluation, so no two builds of a project
  agreed and every build recompiled every project however little changed. Since then a Debug build holds its stamp to
  the day, and the harnesses' builds are Debug builds, but a run that crosses midnight would still spread it and every
  other configuration still takes one per evaluation. A stamp passed explicitly overrides the hold, so at `2026.4.1202`
  the harnesses keep theirs, their builds are as they were, and the figures below stand as measured. ⛔ **That last one
  makes their builds truly incremental**, which `mutate-gates`' never were, so a stale output could change a verdict
  where recompiling everything used to hide it: a full run compared against its declarations is what says none does.
- **A gate mutation builds the test project, not the solution**, because every gate is a class of it and it takes
  in each assembly a gate reads, and it restores only where a restore is owed: when the edit lands in a file
  restore reads, and on the mutation after it, because a revert leaves `obj/` describing the project as mutated,
  which is how the first build of a run is treated too. What the edit touched is read from the tree, as what a
  mutation may touch is, rather than declared beside it.
- **What a mutation's build pays for was measured on the quiet Windows box rather than assumed**, each figure the
  median of one build timed alone, on an edit to a gate file or on one to a theme, the demo's markup or the model:

  | A mutation's build | On a gate file | On any other edit |
  |---|---|---|
  | The solution, restored, a stamp per evaluation, as it was | **9.8 s** | **9.3 s** |
  | One stamp for the run | **4.1 s** | **8.3 s** |
  | And the test project rather than the solution | **4.3 s** | **8.2 s** |
  | And no restore where none is owed | **3.2 s** | **7.2 s** |

  A full run in four worktrees went from **12.8 min** to **8.8**, its shards also skipping a closing rebuild, with its
  123 verdicts and 165 first trips identical line for line, which is the test a trim here is held to. ⚠ **The largest
  single cost was the one nobody had named**: one stamp takes **5.7 s** off a gate-file edit and about **1 s** off any
  other, and a skipped restore about **1 s** off either. The test project saves **0.3 s** of 7.2 with no restore either
  way, and nothing on a gate file, and the analyzers cost **0.3 s** of 7.7, so they stay and a mutation's build stays
  the build CI makes. Node reuse off is the price of the rest: the first row is **6.4 s** and **6.1 s** with it on.
  `DECISIONS.md`, *What a mutation's build pays for*.
- **`--check` applies and reverts each gate mutation and builds nothing**, as `mutate-behaviour`'s does for a set,
  so a construct that moved is found in under a minute on a quiet box and two on a busy one, rather than as a failed
  `no-op` at the end of a full run. CI runs both on Linux after `--guards`, `mutate-behaviour`'s over every committed
  set and its built-in one, so a change that moves the code a mutation edits fails its own pull request.
- ⛔ **Reverting a mutation does not unbuild it, so the harness rebuilds on every exit it controls**
  once mutations have started, from a `finally`. A run killed outright cannot, and a
  `dotnet test --no-build` straight after one is worthless: the last mutation's assemblies sit in
  `bin/` while the source is reverted, so the run tests mutated code against clean markup — measured,
  `GridSlotTests` reported **nothing inspected** where it inspects its whole population, and the gate
  was briefly suspected of the harness's defect. Rebuild first.
- ⭐ **A behaviour test is proven by `scripts/mutate-behaviour.cs`, from a set committed beside it** —
  `tests/<project>/Mutations/<subject>.json`, read with `--set`; `docs/mutation-proofs.md` describes the
  method. A set names its test project, the test files it holds to account, and for each mutation the
  edit, the test that must fail under it (`killer`) and the words that failure must carry (`says`) — or
  `expect: green` and why it should not matter. A full run fails while any declared test was killed by
  no mutation; a kill by another test is `wrong-killer`, the declared test failing on other words
  `wrong-assertion`, a host that died with no test failed `aborted`, and a key the set's types do not
  know is refused rather than skipped, `"kiler"` read as nothing being a check silently dropped. Each
  edit is reverted from a snapshot of the file's bytes, so a set runs over uncommitted work, and
  `--check` proves every edit applies once and every killer is declared while running nothing. **A test
  no mutation of ours can reach carries the gates' marker**, `// inert-at-pin: <package> <version>`, in
  its body — `MarkdownOutlineTests` asks two questions of Markdig's CommonMark compliance rather than of
  our code — and is excused while the set's pins hold that version: `Directory.Packages.props`, or the
  `pins` file a set names, which is how the harness's own fixtures stay off the real pins. A moved pin,
  a marker in no test the reader found and a test file in which it finds no test are setup faults, and a
  marked test a mutation killed anyway fails the run and names the mutation; `--kills` judges recorded
  kills in place of runs, which is how that judgement is proven. ⛔ **The harness's own set,
  `tests/DiffView.Avalonia.Tests/Mutations/mutate-behaviour.json`, never runs from
  `scripts/mutate-behaviour.cs` itself, and nor does `restore-after-revert.json` beside it**: the tests
  each judges run `dotnet run` on that file, which rebuilds the binary a harness started from it is
  running from — locked on Windows — so every test would go red and every mutation read as killed. A dry
  run notes it and a run refuses it; run either set with `--parallel` or from a copy of the script.
  ⛔ **And no test of the harness reads that set**: while
  one of its mutations is in place that mutation's own edit no longer applies, so a check of the set
  fails and a test reading it is killed by every mutation of it, its declared kill proving nothing.
  `MutateBehaviourTests` reads no committed set, only `fixtures/mutations/` and the script's built-in
  one — `set-edits-its-runner.json` is the shape of the harness's own set without its edits — and it was
  the set's one green mutation, going red, that found the test which did not. `RestoreAfterRevertTests`
  reads no committed set either, only `restore-after-revert/` there and its set. ⭐ **Every committed set
  carries a green mutation**, an edit equivalent by a stated law — addition or `Math.Max` commuting, an
  interpolation as the concatenation it is — in the file most of the set's mutations edit, because a
  green run is the only one in which a test failing under every mutation shows — **and the harness
  refuses a set holding red mutations and no green one**, a setup fault judged on the whole set, never
  on the part `--only` or `--shard` chose
  (`MutateBehaviourTests.A_set_with_red_mutations_and_no_green_one_is_refused_before_anything_runs`,
  `MutateBehaviourTests.A_shard_dealt_no_green_mutation_is_not_refused_for_it`). A check for a test
  killed by every mutation was weighed and left out: as a fault it misfires on a small set aimed at one
  test, which every mutation kills legitimately, and beside a green control a warning would say nothing
  the control does not.
- ⭐ **`--parallel <n>` runs every mutation of the sets it is given in `n` worktrees at once, uncommitted
  work included.** It writes this checkout's state as a git tree through a temporary index — no commit
  and no ref moved — cuts `n` detached worktrees from `HEAD`, loads that tree into each and checks each
  holds it before anything builds; every worktree runs every `n`th mutation of each set (`--shard k/n
  --emit <file>`) from the binary that started the run, so the harness's own set needs no copy there;
  and `--merge` judges each set exactly as a sequential run does, refusing anything but every declared
  mutation exactly once from shards of one `n` over that one tree. It never edits this checkout. Every
  build and test run the harness starts is given `AVALONIA_TELEMETRY_OPTOUT=1`
  (`Dotnet.BuildEnvironment`,
  `MutateBehaviourTests.Every_build_and_test_run_the_harness_starts_has_Avalonias_telemetry_off`): the
  collector Avalonia's build task starts before each compile once kept a worktree for three quarters of
  an hour after its build. Anything else a build starts that holds a worktree, the harness names, with
  how to remove it. **`--owed <ref>` runs only the sets a change owes** — one whose own file, test files
  or a file one of its mutations edits changed since the ref, committed or not, or whose pins moved a
  package its project's restore resolves or a marker in its tests names — among those named, or else every
  `tests/*/Mutations/*.json`. A pins file that does not parse, or a project nothing has restored, owes the
  run (`MutateBehaviourTests.A_moved_pin_owes_only_the_sets_it_reaches`). ⚠ It reads files rather than
  dependencies, so a change to code no mutation edits can still owe a set a run it does not name, and it
  narrows the runs between full ones without replacing any. ⛔ **And it runs them, one after another in this checkout
  unless `--parallel` is given.** A run killed partway leaves its edit in the tree until the next run, which reads the
  note a run keeps of the checkout before it builds anything: it puts back an edit a dead run left, from its snapshot,
  and refuses to start while another run holds the checkout (`Journal`,
  `MutateBehaviourTests.A_run_killed_mid_mutation_has_its_edit_put_back_by_the_next_run`). Two trims, each measured
  before it was made: a
  mutation's build skips the restore (6.4 s to 4.5) unless its edit, or that of the mutation applied before
  it, is to what restore reads, and a mutation naming its killer runs only the classes of the
  set's test files (6.0 s to 1.7 for one class), a green one and a red one naming no killer keeping the
  set's whole filter so that narrowing can relabel a failure and never pass one; `--list` prints what
  each run filters to and whether its build restores, which is how both rules are held
  (`MutateBehaviourTests.A_listed_mutation_says_what_its_run_filters_to_and_whether_its_build_restores`).
  ⛔ **A listing cannot hold the run that asks the rule**, so
  `RestoreAfterRevertTests.After_a_mutation_that_moved_a_pin_the_next_build_restores_against_the_pin_again` runs the
  harness end to end over `fixtures/mutations/restore-after-revert/`, a test project pinning a package of its own,
  in a copy made a checkout of its own: one mutation moves the pin, and the next fails in words naming the version
  the build compiled against, which is the pinned one only when the build after the pin's revert restored.
  Measured on the Windows box over the five AgentBaseline sets, the same 176 mutations each time: **40.2
  min** one at a time in this checkout before the trims, **32.8** in one worktree with them and **16.5**
  in four, every run's verdicts the sequential run's mutation for mutation — the trims worth about a
  fifth, and four worktrees about twice as fast as one rather than four times, each shard's builds
  sharing the CPU with the other three's.
- `PresenterHost` under `tests/DiffView.Avalonia.Tests/Presenter` is the fixture for presenter
  tests; `ThemeSwap` and `ThemeTargets` cover the ten theme targets.
- **A test-host abort reads as a pass to any grep, so judge the whole summary.** When the host dies
  mid-run the runner prints **`Test run summary: Failed!` with `failed: 0`** and a total short of the
  suite — `failed: 0` is true and meaningless, and `succeeded:` matches the tests that did run. The
  one abort this repository has diagnosed was root-caused and repaired (`DECISIONS.md`, plan 00020's
  `StatusController` clock), so this is a guard against misreading rather than a live defect.
  `scripts/catch-crash.sh` is the guard: `--check <log>` judges a captured run, and with no argument
  it re-runs the suite until it catches one and keeps that log. Its load-bearing clause is that the
  summary outcome must say `Passed!` — no arithmetic over the counts can see an abort, because
  412 + 0 + 0 closes perfectly. Pass **`--expect auto`** to make a short total a failure too: it
  reads the suite's size from `dotnet test --list-tests` against the current build. ⛔ **Never write the
  number down.** `Judge` compares with `!=`, so a stale count is wrong in both directions at once —
  every clean run reports a false abort, and the one-test-short run the flag exists to catch passes.
  With `--check`, discovery reads the build that is here now, so judge a log from the build that made it.
- ⛔ **`Passed!` is not enough either: every run of the suite a workflow takes the word of is counted in the step that
  makes it.** A lost test leaves the outcome `Passed!`, none failed and the exit code 0, and only the total is short. So
  each such step pipes its run into `suite.log` and goes on to `catch-crash --check suite.log --expect auto` in the
  run's own configuration, under a `shell: bash` of its own, since GitHub runs a step that names no shell without
  `pipefail`. Test `SuiteCountTests.Every_run_of_the_suite_is_counted_in_the_step_that_makes_it`, which reads the
  workflows' text: a suite run from a script or by a test project's path, and a step told to carry on past a failure,
  are left to review. **Which tests are missing, and why, is in xunit's own report alone**, `--report-xunit`, under
  `//errors/error`: CI keeps it beside the trx, and the release when a step of it fails.
- **Every row of a theory is one xunit can write down** — strings, numbers, enums and the like. A theory with a row it
  cannot write down is listed as one test and runs as one for each row, so the count refuses a whole run in which
  nothing is wrong. `catch-crash` says to look there when more tests ran than were listed. Test
  `CatchCrashTests.A_run_of_more_tests_than_were_listed_is_refused_for_what_can_cause_it`.
- ⛔ **A run on a CI runner is coloured, and no run an agent makes is.** With `GITHUB_ACTIONS` or `TF_BUILD` set to
  `true`, `dotnet test` writes colour codes into a pipe as well as onto a screen, starting each line it colours with
  one and the line after with the reset; under `--no-ansi`, and wherever it finds an AI agent's variables,
  `CLAUDECODE` among them, it writes plain text. So a reading anchored at a line's start passes on every desk and
  fails on every runner, and each tool here that reads a run takes the escapes out first, once, ahead of every
  reading: `mutate-behaviour`'s `Judge.Read`, `mutate-gates`' `ReadRun` and `catch-crash`'s `Judge`, with the same
  pattern in each. Tests
  `MutateBehaviourTests.A_run_a_CI_runner_coloured_is_read_as_the_same_run_without_its_colour`,
  `MutateGatesTests.A_gate_run_a_CI_runner_coloured_trips_the_guard_it_trips_without_its_colour`,
  `CatchCrashTests.A_passing_run_a_CI_runner_coloured_is_healthy`. To see a runner's output here, clear
  `CLAUDECODE`, `CLAUDE_CODE_ENTRYPOINT` and `AI_AGENT`, and set `GITHUB_ACTIONS` and `CI` to `true`; PowerShell's
  `*>` keeps the escapes, so a redirected log shows them. `mutate-gates --read <log>` says what it reads in such a
  log, and `catch-crash --check <log>` what it makes of one.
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
- ⛔ **A test that opens a window of its own puts every view in it on the hand-advanced clock before the
  window shows**, as `CompositeHost`, `InlineHost`, `ViewerHost` and AgentBaseline's `ReviewHost` do. A
  view's `StatusController` takes the view's `TimeProvider` when it is built, a finished build arms a
  success's auto-clear on it, and a build that lands after the window closes builds a controller nothing
  will dispose, the residue `DECISIONS.md` accepts. On the real clock that timer comes due on a pool thread,
  and the headless host runs its UI loop on one: when the two coincide, `StatusController.DispatchToUiThread`
  runs the clear inline, `DiffStatusStrip.State` fails `VerifyAccess` and the test host aborts mid-suite,
  which `DemoMenuTests` did while it closed the demo's window with its build in flight. Every test that opens
  the demo's window sets the clock on its views.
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
- ⛔ **A snapshot proves Linux's rendering and nothing else.** Every committed baseline was rendered
  and reviewed on Linux, and rasterization is the platform's: the bundled font fixes which glyphs are
  drawn and nothing about how, so the same frame differs by 10–13% of its pixels on Windows and
  macOS without anything being wrong. Every test that compares a frame therefore carries
  `[LinuxBaseline]`; away from Linux the runner filters it out (`tests/Directory.Build.props`,
  `-p:ExcludeLinuxBaselines=false` to run it anyway), and CI prints how many it left out, because a
  filter is silent in the summary. A new frame test takes the attribute, or it fails two CI legs.
  What looks at rendering on Windows is a by-hand run, not this suite, and nothing looks at it on macOS:
  `DECISIONS.md`, *Nothing looks at macOS rendering by hand*. A pixel assertion
  beside a capture is a property rather than a picture, so it runs everywhere and must hold at every
  platform's rasterization: it reads ink as coverage (`PixelProbe.Coverage`), never as a count of
  pixels past a colour threshold, which measures one rasterizer's rounding. `MarkerChipTests` and
  `MarkerGlyphTests` carry beside their bounds the per-platform readings those were derived from.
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
- **A captured frame cannot show that something was invalidated.**
  `Window.CaptureRenderedFrame` draws the whole visual tree whether or not anything asked it to,
  so a test that renders after a state change passes even with the invalidation removed — the
  selection arrow's clearing test did exactly that. Where a decorator's contract is *when* it
  repaints rather than what it paints, assert the notice reaching it
  (`DiffLineNumberMargin.SelectionNotices`), not the pixels afterwards.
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
- **A test that hit-tests draws a frame first.** Avalonia hit-tests the scene the compositor last
  rendered, not the layout, so a control just shown hit-tests to whatever was drawn there before it —
  the find bar's centre landed on the pane below until a frame was drawn. `Window.CaptureRenderedFrame`
  draws one, and the peer walk in `AccessibilityCoverageTests` calls it before each state's hit-tests.
  The general lesson is XamlQuality's (§8).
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

## 6. The composite

**Since plan 00021 phase 1, the composite is two objects.** `SideBySideDiffView` is the control and
the public API — find, editing, copying, the context menus and the key map. `DiffBuildController` is
everything both a diff editor and a diff viewer do: building, the model, the state machine, the
template parts, the panes, the chrome, folding and navigation. It is internal and it is not a
control, but it reads every option from the control it is handed, so it runs with no window and no
template — never with no control (`ViewerStateTests.A_viewer_that_is_never_shown_builds_to_ready`).

The two meet at `IDiffSurface`, an internal seam the control implements **explicitly**, so none of
it reaches the public surface. Its members re-expose what the framework marks protected (`Control`,
`PseudoClasses`, `SetAndRaise`), answer at the variation points where an editor and a viewer
differ, or raise the events, which only a declaring type may raise. **A change
to shared behaviour belongs in the controller, and a new thing the two surfaces disagree about is a
new member on the seam — not a type check.** The invariants below name whichever of the two holds
each one.

`SideBySideDiffView`'s reachable public surface is gated against `fixtures/api/sidebyside.txt`
(`SurfaceGateTests`); a member added on purpose regenerates that file in the same change. That gate proves nothing leaked out; it does not police the refactor,
because an explicit implementation is private in IL and invisible to it. The behaviour suite is what
does.

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| Assigning `LeftSource` / `RightSource` replaces that side's `TextDocument` and clears the model until the build lands; changing an option rebuilds over the same documents and keeps the model, marked stale | The old kinds paint over new text, or caret, selection, scroll and undo are lost on an option change | `DiffBuildController.TakeSource`, `DiffBuildController.AnnounceBuild`; tests `Changing_an_option_rebuilds_and_preserves_caret_selection_scroll_and_undo_in_both_panes`, `A_slow_build_shows_progress_after_the_threshold_and_the_previous_result_is_marked_stale` |
| **The host's last assignment wins, wherever it was made.** A view says that a build starts, and what it came to, one property change at a time, and a source or an option a host sets from a handler of any of them waits until the view has finished saying it. `BuildRequests`, which both views hold, then takes up everything that waited as one build: both sides' documents first, and the model kept only where no source changed. A build answered before it ran never runs, and one answered as it landed raises neither `BuildCompleted` nor `BuildFailed`, which come after the rest, where a host may ask for the next. So every property change of a build is raised inside `BuildRequests.Land` or the announcement, and never beside them | The host's own assignment throws `ObjectDisposedException`, the build it began having disposed the token the outer one goes on to read; a view says `Ready` with no document while the host's build runs; or a pane is handed the document of the source before | `BuildRequests`, `DiffBuildController.AnnounceBuild`, `DiffBuildController.Complete`, and the unified view's own of each; tests `InFlightTests.A_source_a_host_assigns_as_a_build_is_announced_is_the_one_the_side_by_side_view_builds`, `InFlightTests.A_source_a_host_assigns_as_a_build_lands_has_the_last_word_in_the_side_by_side_view`, each with its unified twin, and `InFlightTests.A_host_that_answers_each_source_taken_up_with_another_has_only_its_last_built` |
| **A side lets go of its old document as its source is assigned, not as the document is replaced.** `IDiffSurface.OnSourceAssigned` drops the edit, the handlers and the file's stamp at once, though the document may wait for the view to finish speaking, and `IDiffSurface.OnDocumentReplaced` puts the handlers on the new one | The side has the new source's path and the old document: a `Save` from the handler that assigned it writes the old text over the new file, wherever the old source came from no file and so left no stamp to compare | `SideBySideDiffView`'s `IDiffSurface.OnSourceAssigned`, `DiffBuildController.OnSourceChanged`; test `InFlightTests.A_save_a_host_makes_as_soon_as_it_has_assigned_a_source_does_not_write_the_old_text_to_the_new_file` |
| Latest wins, and a cancelled one never: a build's outcome is applied only while its generation is the latest and its token is not cancelled, both asked on the UI thread, where every cancel is made; the worker sees captured text, never a `TextDocument` | A stale result overwrites a newer one; a source cleared as its build ends, which cancels that build and starts none, is answered by a `Ready` view comparing a side that is gone; or `TextDocument.VerifyAccess` throws off-thread | `DiffBuildController.RunBuildAsync`, `DiffBuildController.Complete`, and the unified view's own of each; tests `A_change_during_a_build_supersedes_it_and_the_final_state_reflects_the_last_input`, `InFlightTests.A_source_cleared_as_its_build_ends_leaves_the_side_by_side_view_empty`, `InFlightTests.A_source_cleared_as_its_build_ends_leaves_the_unified_view_empty` |
| The control is always in one `DiffViewState`; every transition is logged once at `Information` through `DiffViewLog.StateChanged` | A transition logged twice or not at all | `DiffBuildController.SetStateCore`; test `The_log_never_carries_document_text_and_each_state_transition_appears_exactly_once` |
| `DiffViewLog` is the only place a log line is formatted, and no line carries document text | A secret under comparison reaches a log file | `DiffViewLog`; the sentinel test above |
| `StatusController.Set` is private; only `SetActive`, `SetSuccess`, `SetWarning`, `SetFailure`, `SetState` emit | A failure renders as quiet text | `StatusController`; `StatusControllerTests` |
| `DiffPanePresenter.RenderFault` is raised after the render pass, via the dispatcher | "Visual was invalidated during the render pass" from a listener | `DiffPanePresenter.ReportFault` |
| `ScrollSync` compares before it sets and guards re-entrancy; both panes' horizontal bars are `Visible` or `Hidden` together | A feedback loop, or panes with unequal viewport heights | `ScrollSync.Follow`, `DiffBuildController.UpdateHorizontalScrollBars`; test `Scroll_sync_is_one_to_one_at_top_middle_and_bottom_with_no_feedback_loop` |
| The scroll coupling waits for both panes' templates: `DiffPanePresenter.PaneScrollViewer` is null until `OnApplyTemplate` | Sync silently absent after a template re-application | `DiffBuildController.TryWireScrollSync` on `TemplateApplied` |
| Every user-visible string of the composite, headers and strip goes through `DiffViewStrings` and is computed per instance, never at type initialisation | Swapping `DiffViewStrings.Resolver` before load changes nothing | `DiffBuildController.RefreshStrings`, `UpdateHeaders`, `UpdateStrip`; test `Swapping_the_string_resolver_before_load_changes_the_rendered_strings` |
| The composite, each header, the strip and the find bar merge their own compiled theme — `SideBySideDiffViewTheme`, `DiffPaneHeaderTheme`, `DiffStatusStripTheme`, `DiffFindBarTheme` — into their own resources, and each dictionary holds that one theme (§4) | Invisible controls without a host include, IL2026 under the trim-check, or a theme found twice on the way up and carried by a view with no such part | the four constructors; tests `ControlThemeTests.No_theme_of_ours_is_found_twice_on_the_way_up_from_any_element`, `ControlThemeTests.The_viewer_carries_no_theme_for_the_find_bar_it_does_not_have` |
| A rendered frame carries no machine-specific text: `CompositeHost.ZeroTimeBuilder` zeroes the build time in the test host, and the demo loads its sides on `Opened` so the smoke test can install it first | Snapshots drift by build time | `CompositeHost`, `MainWindow.OnOpened`, `SmokeSnapshotTests` |
| Word-level pieces are read through `WordDiffLookup` over the live documents, one lookup per build result bound to that build's options; the cache is filled only by rows that rendered | Stale pieces after a rebuild, or a keystroke throwing from the renderer | `WordDiffLookup.PiecesFor` (bounds-checked), `DiffBuildController.ApplyModel`; test `WordDiffTests.Word_rectangles_cover_exactly_the_piece_columns_in_both_panes_and_the_cache_holds_only_rendered_rows` |
| A piece rectangle's columns come from `VisualLine.GetVisualColumn`, never from the character index directly | Highlights drift by one column on padded lines and by more over tabs | `DiffLineBackgroundRenderer.DrawWordPieces` |
| A line longer than `MaxWordDiffLineLength` gets no pieces, and the marker margin's tooltip says so | A one-megabyte line stalls the UI in the word diff, or is silently unhighlighted | `WordDiffCache.GetPieces`, `ChangeMarkerMargin.TooltipFor`; test `WordDiffTests.The_one_megabyte_single_line_renders_without_pieces_and_the_marker_tooltip_says_so` |
| Row geometry is uniform once primed: a **visible** row's top is its index times the line height, and the current-block border, the centring scroll, the connector polygons and the minimap viewport all compute from that product. A model row is a visible row only once `RowProjection` has made it one — *A row becomes a pixel in exactly one place*, below — so none of the four multiplies a model row | Borders, connectors and jumps land on the wrong rows when priming is skipped or stale, or as many rows down as a fold above them hides | `DiffLineBackgroundRenderer.DrawCore` (border), `DiffBuildController.ScrollToRows`, `ChangeConnectorGutter.TopOfRow`, `DiffMinimap`; the priming contracts in §2 |
| A connector's left extent is the block's first `ModifiedCount + DeletedCount` rows and its right extent the first `ModifiedCount + InsertedCount`, per the row builder's pairing rule | Wedges point the wrong way or bands are the wrong height | `ChangeConnectorGutter.Render`; test `OverviewTests.Connector_polygons_have_the_expected_extents_a_click_selects_the_block_and_a_drag_resizes_the_panes` |
| The connector draws, and takes clicks, in its own column alone: `ChangeConnectorGutter` clips to its bounds by default, as the templated controls round it do and a plain `Control` does not | A change that begins above the view has a polygon that does too, so the band of a tall one runs up over the find bar and the header as the panes scroll past its start, and a click on either of them there selects the change | `ChangeConnectorGutter`'s static constructor; tests `ConnectorClipTests.Scrolling_into_a_tall_change_draws_nothing_above_the_panes`, `ConnectorClipTests.A_click_on_the_header_is_not_the_connectors_while_a_tall_change_is_half_scrolled_past` |
| `CurrentChangeIndex` is set only through `DiffBuildController.SetCurrentChange`, which clamps, scrolls, and pushes the block to the presenters, the gutter and the minimap together; a new model resets it | One surface shows a different current change than another | `DiffBuildController.SetCurrentChange`, `ApplyModel`; test `NavigationTests.NextChange_from_the_top_lands_on_the_first_block_and_stops_at_the_last_with_the_strip_saying_so` |
| The key bindings are the composite's `KeyBindings`, built from `KeyMap`; Avalonia tries an ancestor's bindings before raising the key event, so they fire while a pane has focus, and a host may rebind, unbind or clear them | Keys stop working after a template change, or a host cannot rebind | `SideBySideDiffView.KeyMap`, `GestureFor`, `CommandFor`; tests `NavigationTests.F7_and_Shift_F7_navigate_and_F6_switches_panes`, `KeyMapTests.*` |
| **Only the bindings the control created are replaced** when the map changes — `KeyBindings` is public, so a host may have added its own. `DiffKeyBindings` is the single implementation of that rule and of the two-commands-on-one-gesture warning, held by both views: a second copy is where they would drift apart | A host's own `KeyBinding` deleted without a word by a rebind, or the two views' rules parting | `DiffKeyBindings.Rebuild`; tests `KeyMapTests.A_binding_the_host_added_survives_a_rebuild`, `InlineKeyMapTests.A_binding_the_host_added_survives_a_rebuild` |
| `CopyToLeft` / `CopyToRight` copy the **selection when there is one and the current block otherwise** — the rule the gutter already applies when a selection arrow takes a block arrow's cell. `CopyBlockToLeft` / `CopyBlockToRight` are the block-always pair, unbound by default so the old behaviour keeps a name | The gutter draws one operation and the chord fires another, which is what plan 00006 left behind | `SideBySideDiffView.CopyToward`, `CanCopyToward`; test `KeyMapTests.The_gutter_and_the_chord_agree_on_the_contested_cell` |
| The pane menu is raised from `ContextRequested`, **not** a `ContextMenu` in a template: the keyboard raises the same event with no position, which resolves to the caret. A right-click **never moves the caret**, and the event is marked handled only when a menu actually opened | Shift+F10 opens a menu built for the wrong place; a right-click discards the selection the menu offers to copy; a `ContextMenu` a host set on the view is eaten in silence | `DiffPanePresenter.OnContextRequested`, `ContextAt`; tests `PaneContextMenuTests.A_right_click_leaves_the_caret_and_the_selection_where_they_were`, `The_keyboard_asks_at_the_caret`, `A_request_the_pane_answers_with_nothing_still_reaches_an_ancestor_menu` |
| The menu's **shape does not move with the state**: every entry is present on every open, enabled or not, so a host's "insert after this item" means the same thing every time. A verb the *view* does not have is **absent** rather than disabled, decided by `CommandOrNull` | A host's insertion wanders as items come and go; or a greyed entry promises a state that does not exist | `SideBySideDiffView.MenuItemsFor`, `DiffPaneMenu.Verb`; tests `PaneContextMenuTests.The_menu_shape_does_not_move_with_the_selection`, `InlinePaneContextMenuTests.A_verb_the_resolver_has_no_command_for_makes_no_item_at_all` |
| `PaneContextMenuOpening` amends the control's items; `PaneContextMenu` replaces the menu and **suppresses that event**. Either way the context reaches the menu as its `DataContext` | A host with its own menu cannot learn what was clicked | `DiffPaneMenu.Request`; test `PaneContextMenuTests.The_replacement_menu_suppresses_the_opening_event` |
| **Every string that names a side is a whole sentence per direction**, never one sentence with the side word substituted in — a translator cannot inflect a word dropped into someone else's sentence. Only runtime values are placeholders; a kind standing alone between separators is a label, not a phrase | A translated build reads as English grammar with foreign words in it | `DiffViewStrings.CopyArrowTooltip`, `LineTooltipAligned`, `MinimapLaneTooltip` and their siblings; test `StringCatalogueTests.No_string_of_the_library_is_built_by_pasting_a_side_word_into_it` |
| Every declared key has English text, reaches the host's resolver, and is named once | A key added without a default renders as its own name and nothing notices | `StringCatalogueTests`, adapted from ClaudeForge's `LocalizationParityTests` |
| Text resolves through the one `DiffViewStrings.Localization` record — a host resolver and a culture together, never two settable statics | A resolver answering for one language while the bundled translations answer for another, which no single-property version can prevent | `DiffViewLocalization`, `DiffViewStrings.Localization`; test `LocalizationTests.Resetting_restores_both_the_resolver_and_the_culture` |
| `Get` reads `Localization` once, resolves one culture, and hands that culture to the resolver | A key answered out of one culture and its fallback out of another; a host that returns null not knowing which language will answer | `DiffViewStrings.Get`; test `LocalizationTests.A_partial_resolver_falls_through_to_the_resolved_culture_not_the_machines` |
| The chain is host resolver, then bundled translation for that culture, then the compiled English table, which cannot fail to load | A trimmed or mispackaged build rendering keys instead of text | `DiffViewStrings.Translation` catches `MissingManifestResourceException`; test `LocalizationTests.A_host_resolver_outranks_the_bundled_translation` |
| The neutral `Strings.resx` is generated from `DiffViewStrings.EnglishDefaults` and never hand-edited; the locale files beside it are authored | The embedded resource and the compiled table disagreeing, which silently changes what every lookup returns | `scripts/gen-strings.cs`; test `LocalizationTests.The_committed_neutral_resx_carries_every_English_default_and_no_others` |
| A shipped locale carries every key, no undeclared key, and English's placeholder set per key; `SatelliteResourceLanguages` names the eight | A locale rendering literal braces or throwing `FormatException`; a ninth locale built and then dropped from a trimmed publish | `LocaleParity`; tests `LocaleParityTests.Every_shipped_locale_passes_every_check` and `The_shipped_locales_are_exactly_the_declared_set` |
| Every key's `<summary>` accounts for the placeholders its string takes **and reads on its own**, without the key above it | A native reviewer judging a translation against context that is false or empty. The review packet shows one key per row, so a summary that says *"The same, rightwards"* resolves to nothing — and accounts for all of its zero placeholders, which is why there are two gates and not one | `DiffViewStrings`; tests `StringCatalogueTests.Every_summary_accounts_for_the_placeholders_its_string_takes` and `StringCatalogueTests.No_summary_leans_on_the_key_above_it` |
| `docs/locale-review/<culture>.md` is generated from the strings and never hand-edited; a correction goes into the `.resx` and the document regenerates | Two spellings of a language with no rule about which wins, and a reviewer signing off on strings that have since moved | `scripts/gen-locale-review.cs` (`--check`); test `LocaleReviewTests.Every_committed_review_document_describes_the_strings_it_claims_to` |
| A string whose leading or trailing space is load-bearing renders that space as `␣` in the review packet | A markdown cell trims, so the reviewer reads a string that is not the string and returns a translation with the padding removed — `Fold.Placeholder` is `" ⋯ {0} matching rows hidden "` and is drawn as a pill | `scripts/gen-locale-review.cs`; tests `LocaleReviewTests.A_string_padded_with_spaces_survives_the_round_trip` and `LocaleReviewTests.A_padded_string_shown_without_its_padding_is_caught` |
| **The locale caveat is stated in eleven places and no shipped or authored text says native review gates the release** — lifted 2026-09-18. The two facts (machine-generated, unreviewed) are asserted in the README, the hosting guide and the eight locale headers; the blurb names the locales. Wording is **not** compared, the eleven spanning three registers. ⛔ `DECISIONS.md`, `PROGRESS.md` and `plans/` are outside the scanned set and cannot be added: each must quote the claim — the superseded markers record the correction by naming it, and plan 00027 quotes the lifted imperative three times while specifying this gate | The README told its public readers for three and a half weeks that review gates the first release, and the eight locale headers ordered it; a consumer meets the caveat nowhere, or meets a constraint that no longer exists. Or the gate fails on the commit that fixes the drift, the corrections reading "does not **gate** the release" where the claim reads "review **gates** it" — matched on the affirmative inflection, with a positive control because a reading that only finds nothing passes when it reads nothing | `src/DiffView.Avalonia/DiffView.Avalonia.csproj`'s `Description`, `README.md`, `docs/hosting-diffview.md`, `src/DiffView.Avalonia/Localization/Strings.<culture>.resx` × 8; tests `LocaleCaveatTests.Every_place_a_consumer_meets_the_caveat_states_it`, `The_package_blurb_names_the_shipped_locales`, `No_shipped_or_authored_text_says_native_review_gates_the_release` — whose normalization strips markdown emphasis as well as collapsing whitespace, the README reading "have `**`not`**` been read by a native speaker" with the markers inside the phrase |
| `SplitRatio` is applied to both the headers grid and the panes grid, which share their star columns | Headers drift from their panes after a gutter drag | `DiffBuildController.ApplySplit`, template parts `PART_Headers` and `PART_Panes` |
| A margin's tooltip is resolved per line under the pointer by `DiffMargin.OnPointerMoved` and cleared on exit; each margin supplies `TooltipFor(lineNumber)` from `PaneMetadata` | A tooltip names the wrong line, or lingers | `DiffMargin`, `DiffLineNumberMargin.TooltipFor`, `ChangeMarkerMargin.TooltipFor`; `TooltipTests` |
| `DiffPanePresenter.CanCopyOut` carries the **other** side's editable flag, not its own: a pane offers to copy a block out when the side that would receive it is editable | Arrows appear on the pane that cannot be copied from, or vanish from the one that can | `DiffBuildController.AttachPane` and the `LeftReadOnlyProperty` / `RightReadOnlyProperty` branches of `OnPropertyChanged` — both paths, because a host that sets the flag in XAML is wired by the first and never reaches the second; test `CopyArrowMarginTests.A_side_editable_before_the_template_applies_is_wired_too` |
| A copy arrow is drawn over the line number of its block's **anchor row** — the block's first row — and a block a side has no lines in draws its arrow in that side's padding, where no number is given up | An arrow on the wrong row, or a block that offers no copy on the side that has nothing to send | `DiffLineNumberMargin.LastCopyArrows` (its `OverLine` is null for a padding arrow), `PaneMetadata.BlockAtRow`, `ChangeBlock.LinesFor`; tests `CopyArrowMarginTests.One_arrow_per_block_on_the_block_s_first_line`, `A_one_sided_block_at_the_very_end_is_reached_in_the_trailing_padding` |
| The number margin shows `StandardCursorType.Hand` over an arrow and clears its `Cursor` off one, so the pointer says which cells are clickable; the margin claims no cursor elsewhere and keeps the pane's | A clickable arrow under a text I-beam | `DiffLineNumberMargin.OnPointerMoved`, `OnPointerExited`; test `CopyArrowMarginTests.The_pointer_says_the_arrow_is_clickable` |
| The number margin hit-tests its arrow before the row it sits in; the composite performs the copy, because a pane knows nothing about the other side | A click on an arrow moves the caret instead of copying, or a pane tries to reach across | `DiffLineNumberMargin.OnPointerPressed`, `DiffPanePresenter.CopyOutRequested`, `SideBySideDiffView.OnPaneCopyOutRequested`; test `CopyArrowMarginTests.A_click_on_a_number_still_only_moves_the_caret` |
| `SideBySideDiffView.CopyBlock` and `CopySelection` write through one `CopyLines`: a block copy and a selection copy differ in the range they name and in nothing else | The terminator rules or the append-past-an-unterminated-last-line rule drift apart between the two copies | `SideBySideDiffView.CopyLines`, `LinesOf`, `RegionOf`; tests `CopyToSideTests.*`, `CopySelectionTests.The_copy_lands_in_the_aligned_rows` |
| A selection copy's target is the other side's lines **in the rows the selection's whole lines occupy** — not the same line numbers; where every one of those rows is padding on that side the copy inserts, at the line after the last one that side has above the run | Copied lines land beside the rows they were aligned with, or an insertion lands a line out | `SideBySideDiffView.AlignedLinesOf` over `SideBySideDocument.Rows` / `LineOf`, positioned the way `DiffDocumentBuilder.NextLine` positions a block's empty range; tests `CopySelectionTests.The_copy_lands_in_the_aligned_rows`, `A_selection_over_padding_inserts` |
| `DiffPanePresenter.SelectedLines` takes whole lines at both ends, and a selection whose end sits on the very start of a line stops at the line above | A three-line drag copies four | `DiffPanePresenter.SelectedLines`; test `CopySelectionTests.A_selection_reaching_the_next_line_s_first_column_stops_above_it` |
| The selection's arrow takes the number cell of the selection's **first** row, and where that row is also a block's anchor the selection's arrow wins it and the block's is not drawn at all | Two arrows in one cell, or a rule that lives only in the order of two `if`s | `DiffLineNumberMargin.RenderCore` (the selection anchor is tested before `AnchorBlockOf`), `LastSelectionArrow`; tests `CopySelectionTests.The_selection_arrow_wins_the_contested_cell`, `SelectionArrowSnapshotTests.The_selection_arrow_takes_the_block_s_cell` |
| `CopySelectionRequested` carries **no** payload: the composite reads the selection back through `SelectedLines` when it acts | A range captured at click time is stale by the time it is used | `DiffPanePresenter.CopySelectionRequested`, `SideBySideDiffView.OnPaneCopySelectionRequested` |
| The two arrows are told apart by colour in the default palette and by colour **and** a tail bar in the colour-blind one; the margin always lays the bar out and paints it in `DiffView.SelectionArrowBarBrush`, which is `Transparent` by default. Nothing branches on the palette, because the palette is a dictionary the host merges and the control never learns it happened | A host merges the colour-blind dictionary and gets no shape cue, or sets a property that disagrees with the dictionary | `CopyArrowGlyph.Draw`'s `tailBar`, `DiffLineNumberMargin.DrawSelectionArrow`, `Themes/DiffView.Tokens.axaml` and its `ColorBlind` sibling; test `CopySelectionTests.The_selection_arrow_carries_the_palette_s_share_of_shape` |
| The number margin is invalidated from `TextArea.SelectionChanged`, so the selection arrow appears and goes with the selection rather than at the next unrelated redraw | An arrow that lags the selection, which looks like a race and is not | `DiffPanePresenter.OnSelectionChanged` → `DiffLineNumberMargin.OnSelectionChanged`; test `CopySelectionTests.Clearing_the_selection_takes_the_arrow_with_it` — and §5 on why the assertion is the notice, not the frame |
| `PART_Headers` and `PART_Panes` share a column layout — `Auto,*,16,*,Auto` — so a header is exactly as wide as its pane **and starts where it starts**. `SplitRatio` is written into columns 1 and 3 of both | A header the right size in the wrong place. This was broken for four plans: the headers' spacers were 24 and 14 against the panes' 16 and 22, two stale numbers that summed to the same 38, so the widths matched and only the boundary between them was 8 px out | `DiffBuildController.ApplySplit`, `ApplyMinimapPlacement`, the two grids in `Themes/SideBySideDiffView.axaml`; test `MinimapLaneTests.Each_header_is_exactly_as_wide_as_its_pane` |
| The overview map docks either side through `MinimapPlacement`, the left unless a host sets `Right`, into an `Auto` slot at each end of both grids; the empty slot takes no width, and the template puts the map in the right-hand one, so the default is `ApplyMinimapPlacement`'s work on the template path. The map's **lanes do not follow the dock** — a lane names a file, not an edge — while the current-block marker and the find ticks do, through the single `DiffMinimap.MirrorEdges` flag | A lane that means the left file on one dock and the right file on the other, or a marker pointing away from the text; or, with the template path applying no placement, the map on the right of a view that set nothing | `DiffBuildController.ApplyMinimapPlacement`, `DiffMinimap.MirrorEdges` and the `LaneLeft` / `MarkerLeft` / `TicksLeft` helpers that read it; tests `MinimapLaneTests.The_map_docks_outside_the_panes_either_way`, `MinimapLaneTests.The_map_docks_outside_the_left_pane_unless_a_host_says_otherwise`, `MinimapSnapshotTests.Docked_left_the_lanes_stay_and_the_edges_mirror` |
| The overview map is **two lanes**, one per side: a bucket inks a lane only where that side has a line in the rows it covers, so a one-sided block inks one lane and notches the other. `KindOfBucket(bucket)` stays the strongest kind on either side and is the stronger of the two lanes, so nothing that asked the old question gets a new answer | A lane claims rows its side does not own, or the single-lane reading changes under a caller that never asked for lanes | `DiffMinimap.BucketKinds(DiffSide)` over `SideBySideDocument.LineOf`; tests `MinimapLaneTests.A_deletion_inks_the_left_lane_and_notches_the_right`, `Every_lane_bucket_is_one_the_model_puts_there` |
| A press **inside** `DiffMinimap.ViewportBounds` drags the viewport; a press outside it jumps. The box is what divides the two gestures, so they cannot contest a pixel | A click scrolls continuously, or a drag only jumps once | `DiffMinimap.OnPointerPressed`, `OnPointerMoved`, `OnPointerReleased`; test `MinimapLaneTests.A_press_outside_the_viewport_jumps_and_a_press_inside_it_drags` |
| `SideBySideDiffView.ShowMinimap` is applied on **both** the template-application path and the property-change path | A host that sets it in XAML is ignored — the same gap `CanCopyOut` had | `SideBySideDiffView.OnApplyTemplate` and the `ShowMinimapProperty` branch of `OnPropertyChanged`; test `MinimapLaneTests.A_host_setting_the_toggle_before_the_template_applies_is_wired_too` |
| `ShowHeaders` and `ShowStatusStrip` are applied on **both** paths too, through one `ApplyChromeVisibility` per view rather than two copies | A host that sets either in XAML is ignored | `DiffBuildController.ApplyChromeVisibility`, `InlineDiffView.ApplyChromeVisibility`, called from `OnApplyTemplate` and from the `ShowHeadersProperty`/`ShowStatusStripProperty` branch; tests `ChromeToggleTests.The_headers_flag_set_before_the_template_applies_still_takes`, `The_status_strip_flag_set_before_the_template_applies_still_takes` |
| **`ShowBanner` is NOT applied that way, and must never be.** The banner's visibility belongs to the `:banner-none` pseudo-class, so the toggle is a disjunct inside `UpdatePseudoClasses` and nothing writes `IsVisible` on `PART_Banner` | A code write lands at `LocalValue`, outranks the style for the life of the control, and strands an empty banner on screen the next time a build has nothing to say | `DiffBuildController.UpdatePseudoClasses`, `InlineDiffView.UpdatePseudoClasses`; test `ChromeToggleTests.A_permitted_banner_with_nothing_to_say_stays_hidden`, which is the only test that separates this from the mechanism it replaced |
| `:banner-none` means **not shown**, which is wider than *nothing to say* | A reader who assumes the narrow meaning concludes the banner is empty when a host has merely switched it off | `UpdatePseudoClasses` is the only writer on both views |
| `LeftEmphasis` and `RightEmphasis` reach their own side's pane on **both** paths, `DiffBuildController.AttachPane` and the two branches of `DiffBuildController.OnPropertyChanged`, on the editor and the viewer alike, and the control writes neither: no edit moves the range and no new source clears it | A range set in XAML never reaches its pane; one pane shades the other side's range; or a range the control rewrote outranks the host's for the life of the control, `ShowBanner`'s lesson | `DiffBuildController.AttachPane`, `DiffBuildController.OnPropertyChanged`; tests `EmphasisViewTests.The_editors_ranges_set_before_the_template_applies_reach_their_own_panes`, `EmphasisViewTests.The_viewers_ranges_set_before_the_template_applies_reach_their_own_panes`, `EmphasisViewTests.The_range_is_the_hosts_so_an_edit_and_a_new_source_leave_it_where_it_was` |
| A marker chip covers a **run** of same-kind rows, not a row, and needs no padding test: adjacent lines of one changed kind are always adjacent rows, because a side's lines inside a block are contiguous and blocks are separated by at least one unchanged row | A band claims rows the side does not own, or a block's extent stops being visible | `ChangeMarkerMargin.RenderChips`, `ChangeMarkerMargin.LastChips`; test `MarkerChipTests.The_chips_are_exactly_the_runs_the_model_describes` |
| A run continuing past the viewport extends a row beyond the edge, so its rounding falls off screen | A scrolled block looks as though it ends where the window does | `ChangeMarkerMargin.RenderChips`; test `MarkerChipSnapshotTests.A_run_scrolled_off_the_top_is_not_rounded_there` |
| The marker margin's chip stops exactly where the modified-since-load bar begins, and both are centred on a line's own **row** rather than its text band or its whole visual box | Chip and bar overlap, or a mark spans the padding rows above a line — which belong to the other side's lines, and which nobody edited | `ChangeMarkerMargin.RenderChips`, `ChangeMarkerMargin.RenderModifiedBar`; tests `MarkerChipTests.The_chip_stops_where_the_modified_since_load_bar_begins`, `EditFeedbackTests.The_bar_covers_the_line_s_own_row_and_not_the_padding_above_it` |
| Find is latest-wins by generation and debounced on `TimeProvider`; a query, an option or a new model cancels the search in flight and re-runs it, an edit and the bar's close cancel it alone, and a cancelled search's matches are dropped however it ended | A stale result paints matches over newer text, over rows a newer model renumbered, or over panes whose find bar has closed | `SideBySideDiffView.RequestFind`, `RunFind`, `CompleteFind`, and its `IDiffSurface.OnModelApplied`, which `DiffBuildController.ApplyModel` calls; tests `InFlightTests.A_find_bar_closed_as_its_search_ends_leaves_no_match_in_the_side_by_side_view`, `InFlightTests.A_find_bar_closed_as_its_search_ends_leaves_no_match_in_the_unified_view` |
| `SearchMatchRenderer` is added to the text view **before** `DiffSelectionRenderer`; both draw on `KnownLayer.Selection`, in list order | The selection vanishes under the match highlight, or matches fall under the row fills | `DiffPanePresenter` constructor; test `FindTests.Match_highlights_sit_above_the_row_fill_and_below_the_selection` |
| A fresh `FindResult` leaves `CurrentFindMatchIndex` at -1; only `FindNext`, `FindPrevious` and the setter reveal a match, and revealing is the only thing that selects, focuses and scrolls | Typing in the query box pulls focus into a pane after every keystroke | `SideBySideDiffView.ApplyFindResult`, `SetCurrentFindMatch`, `RevealMatch`; test `FindTests.In_both_scope_F3_walks_the_matches_in_row_then_side_order_and_the_pane_holding_one_has_it_selected` |
| A query that cannot run is `FindResult.Error` shown inline in the bar; `State` does not change and no match is highlighted | A typo in a regular expression puts the control in `Failed` | `SideBySideDiffView.CompleteFind`, `UpdateFindBar`; test `FindTests.An_invalid_regular_expression_shows_the_error_inline_leaves_no_highlights_and_the_state_stays_ready` |
| **The find bar's row wraps, and its count's place is held by the longest text it can show.** It breaks between its groups, and inside one only where the group is wider than the view, so every control is in the bar and in tab order at any width. `DiffFindBar.LongestCountText` is laid out in the count's place at no opacity and out of the control view; each view sets it beside `CountText`, from its own `FindOptions.MaxMatches` | A control past the edge of a narrow view or behind longer labels, where it can be neither seen nor clicked; the bar going from one line to two, and the panes moving under it, as a query is typed; or a screen reader reading a count nobody asked for | `Themes/DiffFindBar.axaml`, `DiffFindBar.LongestCount`, `SideBySideDiffView.UpdateFindBar`, `InlineDiffView.UpdateFindBar`; tests `FindBarRowTests.Every_control_of_the_bar_is_in_view_at_any_width_and_none_covers_another`, `FindBarRowTests.Typing_moves_no_control_of_the_side_by_side_views_bar`, `FindBarRowTests.Typing_moves_no_control_of_the_unified_views_bar`, `FindBarRowTests.The_text_that_holds_the_counts_place_is_neither_drawn_nor_read_out` |
| A grammar that will not install turns the pane back to plain text, reports one fault naming the language, and is retried only when `SyntaxFileName` or `UseSyntaxHighlighting` changes — never by a rebuild, which would repeat the same failure | The control flickers between `Ready` and `Degraded` on every option change, or a broken grammar is never retried after the file changes | `DiffPanePresenter.DisableSyntax`, `UpdateSyntax`; test `SyntaxTests.A_grammar_that_will_not_install_degrades_the_control_names_it_and_leaves_the_diff_highlighting` |
| `DiffPanePresenter.SyntaxFault` outlives `ResetFaults`, and `DiffBuildController.ApplyResult` reads `PaneFault()` **before** applying the model, so a fault raised while a build ran lands as `Degraded` when the build does | A grammar failure during `Building` is swallowed by the `Ready` that follows | `DiffBuildController.ApplyResult`, `PaneFault`; the test above |
| The find query is never logged — only its length — because Ctrl+F pre-fills it from the pane's selection, so it may be document text | A secret under comparison reaches a log file through the find bar | `DiffViewLog.FindStarted`, `DiffViewLog.FindFailed`; the sentinel test above |
| A pane gesture is read at the **press** and written at the release. The press takes the surface it landed on, and the selection and the caret as it finds them: the text area captures the pointer on a press it takes — a click in the change-marker column among them — and every event after that names the text area as its source. The release writes a selection only when the gesture made or changed it, and a click that moved no caret at the line under the pointer | A click in a margin written as a click in the text; a click on a copy arrow or a fold's placeholder — each takes the press — written as the selection it found, or at a caret it never moved | `DiffPanePresenter.OnPointerPressedForLog`, `DiffPanePresenter.OnPointerReleasedForLog`, `DiffPanePresenter.RegionOf`, `DiffPanePresenter.SpanOf`; tests `InteractionLogTests.A_click_says_which_surface_of_the_pane_it_landed_on`, `InteractionLogTests.A_click_that_leaves_a_selection_as_it_was_is_written_as_the_click`, `InteractionLogTests.A_right_click_is_written_where_the_pointer_was_because_it_leaves_the_caret`, `InteractionLogTests.A_click_on_a_fold_placeholder_is_written_at_its_line_after_the_fold_it_opened` |
| Every fold opening — a placeholder, a command or a find — goes through the one `OpenFold` its view has, which writes the line | A way to open a fold that the log never mentions | `DiffBuildController.OpenFold`, `InlineDiffView.OpenFold`; test `InteractionLogTests.Opening_a_fold_is_logged_with_the_rows_it_gives_back` |
| **An act is written by the surface it was made on, never by the verb it ran**: a binding `DiffKeyBindings` made and an entry of a menu `DiffPaneMenu.Build` built each run a `LoggedCommand`, which writes the command before it runs and, through `DiffViewLog.CommandRan`, a navigation's landing or a find step's match after; the find bar, the copy arrows, the connector, the map and the banner's and the strip's buttons each write from a handler of their own. A menu's entries are wrapped as the menu is built, after every handler of the opening event, so a host's own entry is written too; a verb a host runs itself — `NextChange()`, `CommandFor(…).Execute`, `Save` — writes nothing | A host's own button for a verb written twice, once by the host and once by the library; a host's menu entry left out of the log; or a navigation that moved nothing reading as one never made | `LoggedCommand`, `DiffKeyBindings.Rebuild`, `DiffPaneMenu.Build`, `DiffViewLog.CommandRan`, `DiffBuildController.OnGutterBlockClicked`; tests `InteractionLogTests.A_key_map_command_is_written_by_its_name_and_a_navigation_by_where_it_landed`, `InteractionLogTests.A_choice_from_a_menu_is_written_by_its_verb_or_its_header_and_by_the_menu_it_was_made_in`, `InteractionLogTests.The_unified_view_writes_its_keys_its_menu_and_its_find_bar_as_the_side_by_side_view_does` |
| **A side's edits and a typed query are written once they rest**, `SideBySideDiffView.ActRest`, **and ahead of any other act's line the view writes first**, so the log keeps the order things were done in; a rest that came due as a newer line was armed writes nothing of its own | Three keystrokes and an F7 pressed inside their rest read as the F7 and then an edit to a change the reader had left; or every keystroke a line | `RestingLine`, `SideBySideDiffView.FlushRestingLines`; tests `InteractionLogTests.An_edit_is_written_once_it_rests_and_ahead_of_a_command_made_before_it_rested`, `InteractionLogTests.A_rest_that_came_due_as_a_newer_line_was_armed_writes_nothing_of_its_own` |
| **An edit a host makes inside `SideBySideDiffView.BeginHostEdit` is written as the host's**, `[Pane.Edit] … source=host`, **and never one line with a reader's edit**: opening the outermost scope writes whatever line is still resting, a reader's edit made while the host's line rests writes the host's first, and a scope opened inside another is the outer one's. It is the edit that counts, not the verb: a copy or a revert a host runs inside a scope is the host's | A take's edit read in a host's log as the operator's typing, or a keystroke after it joined to its line; or two of the host's acts written as one edit | `SideBySideDiffView.BeginHostEdit`, `SideBySideDiffView.GatherEdit`, `DiffViewLog.PaneEdited`; test `InteractionLogTests.An_edit_the_host_makes_is_written_as_its_own_and_never_one_line_with_the_readers` |
| **Which surface a menu is about comes from the event's source, not from the pointer's x** — and by identity against the pane's own two margins, not by type. A margin the library did not draw is left alone rather than answered with the text's menu | A menu for the wrong gutter at a boundary pixel, which is plan 00008's 8-px header again; or a host's own margin answered with verbs that are not its | `DiffPanePresenter.OnContextRequested`; tests `PaneContextMenuTests.Each_gutter_reports_its_own_region_and_the_text_still_reports_text`, `A_margin_the_library_did_not_draw_is_left_alone`. Matching by type does not compile here: `DiffPanePresenter` exposes a property named `ChangeMarkerMargin`, which shadows the type of the same name in a pattern and fails as **CS0150, "a constant value is expected"** — which names neither the property nor the shadowing |
| **A right-click navigates nothing.** The connector and the map act on the left button only, and their context handlers *offer* the verb rather than performing it. Off every polygon the connector opens no menu at all: its every entry is about a block, and the empty column is the splitter, whose verb is a drag | A right-click jumps the panes or scrolls them before the menu opens; or a menu of four greyed rows over the splitter, each promising a state in which it would work | `ChangeConnectorGutter.OnPointerPressed`, `DiffMinimap.OnPointerPressed`, `SideBySideDiffView.OnConnectorContextRequested`, `OnMinimapContextRequested`; tests `ConnectorAndMapMenuTests.A_right_click_on_the_connector_names_the_polygons_own_block_and_jumps_nowhere`, `A_right_click_on_the_map_names_the_row_it_reports_and_scrolls_nothing`, `A_right_click_off_every_polygon_is_the_splitter_and_opens_nothing` |
| **A row-shaped context names the line the row has, and the surface says whose.** The connector and the map are not panes, and `AlignedRow` carries a nullable line per side, so a row has up to two lines and at least one. `Side` is the map's lane under the pointer and `null` on the connector; `LineNumber` is the row's line on that side, or the left's then the right's where the surface names none; `SourceSide` says which, and `IsReadOnly` follows it. The connector reports no selection, naming no pane | A synthetic line number a consumer reads as truth; or `Side` read as "the unified view", which it meant until this plan | `SideBySideDiffView.RowContext`; test `ConnectorAndMapMenuTests.The_maps_context_names_the_lane_under_the_pointer_and_the_line_that_row_has`. The map's row is `RowForClick`, the row a *click* goes to, not `RowAtPixel` — and the two agree on any fixture with fewer rows than the map has pixels, so an assertion between them needs a document taller than the map: `The_maps_row_is_the_one_a_click_goes_to_not_the_one_the_pixel_starts_at` |
| **A header carries `DiffHeaderContext`, not a sixth `DiffPaneRegion`.** Its subject is a side and its file with no line at all, and `DiffPaneContext.LineNumber` is a non-nullable `int`. `DiffPaneRegion` therefore has no `Header` member: an enum value its own context type cannot describe is how an enum starts lying | A synthetic line on a header context; or `LineNumber` relaxed to `int?`, charging the five regions that have a line for the one that does not | `DiffHeaderContext`, `DiffPaneRegion`; test `HeaderMenuTests.A_headers_context_names_the_side_and_its_file`. A fixture whose two sides agree cannot tell a context reading the wrong side from one reading the right side — this one differs on every member it asserts |
| **Two context types, one menu.** `DiffPaneMenu.Request` takes the context as `object` and two callbacks the caller closes over its own type with; placement, the disabled-item rule and the replacement rule stay in the one place. `HeaderContextMenu` governs the header and `PaneContextMenu` the rest — neither governs the other | The two contexts taking the menu's behaviour apart with them; or one replacement property quietly making the five surfaces and the header one surface again | `DiffPaneMenu.Request`, `SideBySideDiffView.OpenMenu`; tests `ConnectorAndMapMenuTests.The_replacement_menu_suppresses_the_opening_event_on_both_new_surfaces`, `HeaderMenuTests.The_replacement_menu_suppresses_the_opening_event_on_a_header_too`, `The_two_replacement_properties_govern_their_own_surface_only`. **A header handler is attached to its header, so it has exactly one source and there is no foreign-header guard to write** — unlike the margin handler above, which is attached to the pane and has several. What is worth asserting there is that the event bubbles: `A_click_on_the_title_inside_the_header_is_a_click_on_the_header` |
| **A menu icon is the gutter's own mark, painted from the inherited `TextElement.Foreground`.** The copy entries share `CopyArrowGlyph.Geometry` with the gutter rather than a second set of points; the entries about a change draw the marker margin's `+` `−` `≠` as strokes, because the margin chose those three by weighing ink in the *pane* font and a menu is not drawn in it. Every item gets its **own** control — a visual has one parent, so a shared instance vanishes from the first row that had it | A menu arrow that drifts from the gutter's the first time either is tuned; an icon in `DiffBrushes`' yellows, which mean something against the gutter's background and nothing in a host's menu; or a theme swap the icons do not follow | `CopyArrowGlyph.Geometry`, `DiffMenuIcons`, `SideBySideDiffView.AddBlockVerbs`; tests `MenuIconTests.The_copy_entries_carry_the_gutters_own_arrow_pointing_the_way_the_text_travels`, `The_change_entries_carry_that_changes_own_kind`, `An_icon_follows_the_foreground_rather_than_the_gutters_palette`. `StreamGeometry` is opaque once closed — it enumerates nothing and its `ToString` is the type name — so the operators are a `PathGeometry` and the arrow is asserted by probing a point only one direction contains |
| **A row becomes a pixel in exactly one place.** `RowProjection` maps a model row to a visible row and back; the connector gutter, the overview map, both views' scroll-to **and the current block's border** go through it rather than multiplying a row index by `DefaultLineHeight`. The border is the one in-pane drawing placed from a row index rather than from a visual line — it spans a block's rows whether or not they are on screen — so it reads `DiffPanePresenter.Projection`, which `DiffBuildController.RefreshFolds` and `InlineDiffView.RefreshFolds` assign beside the pane's collapsed lines. The rest of in-pane drawing needs nothing — the two margins, the background renderer's row fills and the search renderer walk `TextView.VisualLines` and read `VisualTop`, which the height tree already answers under a fold | The viewport box on the map pointing where the viewport is not; a scroll-to landing a screenful out; a right-click on the connector naming the wrong block; or the current block's border drawn around unchanged lines, as many rows below the block as the folds above it hide — each of them silent, because `row × lineHeight` is *correct* until something folds | `RowProjection`, `ChangeConnectorGutter.TopOfRow` / `RowAt`, `DiffMinimap.FirstRowOfBucket` / `BucketOfRow`, `DiffBuildController.ScrollToRows`, `InlineDiffView.ScrollToLines`, `DiffLineBackgroundRenderer.DrawCore`, `DiffPanePresenter.Projection`; tests `RowProjectionTests`, `RowProjectionWiringTests` — the border's three, `The_current_blocks_border_is_drawn_at_its_visible_rows_not_its_model_rows`, `The_viewers_border_is_drawn_at_its_visible_rows_not_its_model_rows` and `The_unified_views_border_is_drawn_at_its_visible_lines_not_its_unfolded_ones`, read the expected top off the height tree, per §5. The connector's two **cull** bounds are the subtle pair: the lower one only ever under-culls, but the upper one drives the loop's `break`, so getting it wrong does not misplace a polygon — it silently stops drawing every block below the fold (`The_connector_still_draws_the_blocks_a_fold_brought_into_view`) |
| **A fold is a row range, projected onto each side's lines — never a line range read off a document.** `FoldPlan` computes runs from the model and `FoldPlan.LinesOf` projects one onto a side. The line ranges the panes collapse come from the *projection's* own folds, not from the plan, because a run the projection declined is a run neither pane may collapse | The two panes collapsing different runs, which is the misalignment the whole design exists to prevent | `FoldPlan`, `DiffBuildController.RefreshFolds`; tests `FoldingTests`. The ranges are in **AvaloniaEdit's 1-based** line numbers and an `AlignedRow` holds a **0-based** index, the same offset `PaneMetadata` undoes at its own boundary. A fold shifted by one is nearly invisible — both panes collapse the same *number* of lines, so the extents match and every pair still shares a row top — and `A_fold_leaves_its_first_line_standing_and_takes_every_line_after_it` is what catches it, by asserting which lines are left standing rather than how many |
| **A row is foldable only if collapsing its lines removes that row's height and nothing else.** Padding is height *on* a line, so a line at a run's edge can be carrying rows the fold does not cover — rows the other pane is still drawing. The rule is a property of the fold's neighbours: the first row is foldable when the row above it has a line on both sides, the last when nothing after it rides on a side's final line | The panes diverging by exactly the orphaned padding — equal row counts, unequal heights | `FoldPlan.Take`; tests `FoldingTests.A_fold_never_starts_on_a_line_carrying_padding_for_the_rows_above_it`, `A_fold_never_ends_on_a_sides_last_line_while_that_side_has_a_trailing_gap`. It fires **only** where `UnchangedContextRows` is `0`: with any context the cut has already moved both ends past the boundary rows, and no interior line of an unchanged run can carry padding |
| **Collapsing a line is not hiding it.** `TextView.CollapseLines` writes the height tree; `CreateAndMeasureVisualLines` then walks `LastDocumentLine.NextLine` **without** skipping what is collapsed. The element that makes one visual line span the run is what keeps that walk on a line it can build | `InvalidOperationException: Trying to build visual line from collapsed line`, from the measure pass, the moment a fold comes into view — and not before, which is why a fold that is off screen is not a fold that has been rendered | `FoldPlaceholderGenerator`, `DiffPanePresenter.SetCollapsedLines`; test `FoldPlaceholderTests.The_placeholder_spans_its_run_and_says_how_many_rows_it_hides`. The generator is interested in the **end** offset of the line before a run where `PaddingElementGenerator` is interested in a line's **start**, so the two never compete for an offset — asserted by `The_padding_and_the_placeholder_share_a_document_rather_than_displace_each_other`, because an order that is right by accident is the thing to rule out. `FoldingManager` is not used at all: `Install` would claim a slot in `TextArea.LeftMargins` and generator index 0 |
| **A fold follows its lines, and keeps the name it was collapsed under.** `FoldPlaceholderGenerator` reads the pane's live `CollapsedLineSection`s and keeps no line numbers of its own: AvaloniaEdit moves a section with its lines, shrinks one whose first or last line is deleted and uncollapses one whose lines are all deleted, and the height tree is what the text view checks the generator against. Each fold is a `CollapsedFold` that also carries its identity — its first line as the model had it when the pane collapsed it — which a placeholder reports when clicked (`FoldPlaceholderElement.Identity`), `DiffPanePresenter.FoldIdentityAt` answers for the caret, and `DiffBuildController.FoldNamed` maps to the model's run. A document swap clears the generator's folds, the old sections holding the old document's lines | An edit that moves a line under the folds breaks the layout before its re-diff lands — *Line N was skipped by a VisualLineElementGenerator, but it is not collapsed*; or, with the folds following their lines but named by where they are now, a click or the expand command on a fold that moved opens nothing until the re-diff | `FoldPlaceholderGenerator`, `CollapsedFold`, `DiffPanePresenter.SetCollapsedLines`, `DiffPanePresenter.FoldIdentityAt`, `DiffBuildController.FoldNamed`; tests `EditUnderFoldTests`, which assert that no decorator faulted as well as that nothing was thrown — the generator is a fault boundary, so one that broke shows only in `DiffPanePresenter.Faults`. A removal that starts on a fold's first line keeps that line, AvaloniaEdit giving it what followed, so the fold shrinks onto the line after the removal until the re-diff: `EditUnderFoldTests.A_removal_from_a_folds_first_line_keeps_that_line_so_the_fold_shrinks_onto_the_next` |
| **A collapse leaves the extent stale.** `DocumentHeight` answers at once; the visual lines and the published `ExtentHeight` follow only from a `Redraw()` **and** an `InvalidateMeasure()` — the two steps `PaddingHeightPrimer` already takes for the same reason | An extent assertion passing against a number that never moved, which is how two of the folding spike's own assertions passed before it was found | `DiffPanePresenter.SetCollapsedLines`; tests `FoldingTests`, and `FoldingSpikeTests.Settle` for the same two steps in the spike |

### The viewer

`DiffViewer` is the controller's second host: the editor's template without the find bar's row, and
none of the verbs — no find, no menus, no copy, no save or revert, no key map. Everything in this
section holds for it except where the ledger below says otherwise. Like §7, it is a ledger of
divergences, not a promise that the two controls stay parallel.

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| Every property the viewer carries is the editor's own registration through `AddOwner`: a styled one is the editor's instance, a direct one compares equal and is registered on the viewer | The controller raises and dispatches through the editor's identities, so a property registered afresh compares unequal and its branch never runs — with no error anywhere | `DiffViewer`'s property fields; test `SharedRegistrationTests.Every_property_the_viewer_carries_is_the_editors_own_registration` |
| The viewer registers **no** document or model property, not even internally, and raises nothing for its documents: whatever is registered answers to the editor's **public** identity, and whatever is raised reaches `PropertyChanged` as `NewValue` — XamlQuality's `docs/avalonia-gotchas.md`, *A direct property is never private: one shared with `AddOwner` answers to the original owner's public field*. The controller's `SetAndRaise` through the editor's identity needs no registration | `viewer.GetValue(SideBySideDiffView.LeftDocumentProperty)` returns the live document and an insert through it succeeds — the read-only control made writable in one line | `DiffViewer`; `DiffViewer`'s `IDiffSurface.OnDocumentReplaced` raises nothing; tests `SurfaceGateTests.The_viewer_hands_out_no_TextDocument`, `ViewerStateTests.The_seam_answers_for_its_own_control` |
| The viewer's public surface **equals** `fixtures/api/viewer.txt`; a member added or removed on purpose edits that file in the same change | A member vanishes with the gate green, which after the first publish is the break | test `SurfaceGateTests.DiffViewer_reachable_surface_matches_its_allow_list` |
| No surface of the viewer opens a menu: it wires no context handler on the panes, the connector, the map or the headers, so a right-click anywhere reaches a `ContextMenu` a host put on the view itself | A menu of greyed verbs on a control that has none, or a host's own menu swallowed | `DiffViewer`'s `IDiffSurface.OnPartsAttached` and `OnPaneAttached`; test `ViewerVerbTests.No_surface_opens_a_menu_where_the_editor_opens_one` |
| The viewer binds no key — `KeyBindings` is empty and none of `DiffKeyMap.Default()`'s chords moves state — while an arrow and Page Down stay the pane's | F7 walks, F6 switches panes, Ctrl+F looks for a find bar that is not there | test `ViewerVerbTests.No_key_the_editor_binds_does_anything_and_the_panes_keys_still_scroll` |
| Both panes keep the presenter's defaults: read-only, no copy arrow, and focusable, because that is how keyboard scrolling and select-to-copy work | A keystroke or a paste lands in a viewer, or an arrow offers a copy the control cannot make | `DiffViewer`'s `IDiffSurface.OnPaneAttached`; test `ViewerVerbTests.Each_pane_selects_and_copies_and_neither_takes_a_keystroke_or_a_paste` |
| The viewer draws exactly what the editor draws for the same input, compared as two frames pixel for pixel beside each decorator's own record — never against a stored picture | A visual difference for the same sources, which the plan allows none of; a stored snapshot misses one smaller than a row | test `ViewerDrawingTests.The_viewer_draws_exactly_what_the_editor_draws` |
| Every dual-path contract above holds on the viewer through a test of its own, set after load and set before the template applies — the editor's tests bind to `CompositeHost.View`, and none of their coverage reaches a second control | A host setting a toggle, the placement or the split in XAML is ignored by the viewer | `ViewerChromeTests` |
| All three views carry the same pseudo-classes through the same states | A host's rule on `:degraded` or `:banner-error` styles two of the three | test `ViewerStateTests.All_three_views_carry_the_same_pseudo_classes_through_the_same_states` |
| A rule that styles both controls is a comma-union type selector with an **owner-qualified** setter property — XamlQuality's `docs/avalonia-gotchas.md`, *In a selector with a comma, an unqualified setter property is looked up on the alternatives' common base* — and one setter reaches both only because every property they share is the editor's own registration | A host's rule fails to load; or, were the viewer to register a property of its own, loads and styles one control without a word | test `SharedRegistrationTests.One_comma_union_rule_styles_both_controls_through_one_setter` |

## 7. The unified view

`InlineDiffView` is the same model, builder, renderers, margins, find engine and state machine as
`SideBySideDiffView`, on one pane. Only what differs is listed here; everything in §1–§6 that is
not contradicted below holds unchanged.

**This section is a ledger of divergences, not a requirement that the two views stay parallel.**
A member on one view and not the other is recorded here and is not thereby a defect — the map,
the connector gutter and the per-side read-only switches are all of that kind. Whether a new
member belongs on both is answered by what it is for, not by this section.

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| The pane's document is *composed*, not a source: `InlineDiffView.ComposeUnifiedText` rewrites `PaneDocument` from `InlineDocument.Lines` on every model change, keeping the one `TextDocument` instance and clearing its undo stack | The caret and the scroll jump to the top on every option change, or the editor's line count stops matching the unified table | `InlineDiffView.ComposeUnifiedText`, `ApplyModel`; test `InlineDiffViewTests.The_pane_holds_the_two_sides_unified_and_the_change_counts_match_the_side_by_side_view` |
| The unified pane is read-only, and there is no per-side read-only switch | An edit lands in a document that is half one file and half the other | `InlineDiffView.AttachPane` |
| `LeftDocument` and `RightDocument` are still built and never displayed: the word diff reads a row's two lines from them, and the search runs over `DocumentPaneText` snapshots of them | Word pieces vanish, or the search reads the composed document and finds a context line once where the model has it twice | `InlineDiffView.TakeSource`, `ApplyModel`, `RunFind` |
| A unified pane takes its metadata from `InlineDocument`, and `DiffPanePresenter.IsUnified` is what says so — `PaneMetadata.Unified` rather than `PaneMetadata.For` | The pane renders a side's kinds over unified lines | `DiffPanePresenter.ApplyMetadata`, `PaneMetadata.Unified` |
| There is no padding in a unified reading: `PaneMetadata.PaddedLineNumbers` yields nothing and the primer does no work | The height tree is primed for lines that hold no padding, and rows stop being uniform | `PaneMetadata.PaddingFor`, `PaddedLineNumbers`; test `InlineDiffViewTests.Every_visible_row_is_filled_by_its_own_kind_and_none_of_them_is_padded` |
| Both halves of a modified row carry `DiffLineKind.Modified`, and the renderer picks the side's pieces with `PaneMetadata.SideOf(lineNumber)` — not the pane's `Side`, which is meaningless when unified | A modified pair loses its word-level highlights, or both halves are highlighted from the same side's pieces | `InlineDocument.Build`, `DiffLineBackgroundRenderer.DrawWordPieces`; test `InlineDiffViewTests.A_modified_row_shows_both_of_its_lines_with_the_word_pieces_of_the_side_each_belongs_to` |
| A block's on-screen extent is `PaneMetadata.DisplayRowsOf`: the model's rows for a side, the block's own unified lines when unified, where a modified pair takes two | The current-block border is too short and in the wrong place, and navigation scrolls to the wrong line | `PaneMetadata.DisplayRowsOf`, `InlineDiffView.SetCurrentChange`; test `InlineDiffViewTests.F7_walks_the_blocks_and_the_border_covers_the_block_own_unified_lines` |
| Find maps every match through `InlineDocument.LineOf` and drops the ones the view does not show — the right line of a context row — then re-sorts by unified line and column | A highlight lands on the wrong line, or `SearchMatchRenderer`'s binary search misses matches because they are not in line order | `InlineDiffView.ToUnified`; tests `InlineFindTests.The_matches_are_the_side_by_side_view_own_minus_the_context_lines_it_shows_twice`, `Over_changed_rows_only_the_two_views_find_exactly_the_same_matches` |
| The find scope is always `FindScope.Both`: the setter coerces it and `DiffFindBar.ShowScope` hides the group | A scope of one side hides matches that are on screen | `InlineDiffView.FindOptions`, `OnApplyTemplate`; test `InlineFindTests.The_scope_control_is_gone_and_the_scope_stays_both` |
| The line numbers are the *sides'*, in two columns, and so is the strip's caret lane; the unified document's own numbering is never shown | The gutter names lines of neither file | `DiffLineNumberMargin.RenderCore`, `InlineDiffView.UpdateCaret`; test `InlineDiffViewTests.The_gutter_numbers_each_line_on_its_own_side_and_leaves_the_other_column_empty` |
| A pane that is unified logs as `unified`, never as a side: the three pane-naming log methods take `DiffSide?` and the presenter passes `LogSide` | A log line blames the left pane for a fault in a view that has no sides | `DiffPanePresenter.LogSide`, `DiffViewLog.Pane`; test `InlineDiffViewTests.A_throwing_decorator_degrades_the_control_and_the_text_still_renders` |
| No minimap and no connector gutter — both are two-sided — and `DiffKeyMap.UnifiedDefault()` for the keys: six bindings, with `SwitchPane` and the four copies unbound. A gesture given to one of those five is skipped and logged through `DiffViewLog.KeyCommandUnsupported`, never bound to nothing, and `CommandFor` throws `NotSupportedException` for them — the skip and the throw both read `CommandOrNull`, so they cannot disagree | A template part that cannot be fed, or a key bound to a verb this view does not have and left silently dead | `Themes/InlineDiffView.axaml`, `InlineDiffView.CommandOrNull`, `DiffKeyMap.UnifiedDefault`; test `InlineKeyMapTests.A_two_sided_verb_bound_here_is_skipped_and_logged_not_bound_to_nothing` |
| The pane menu is the same seam with a shorter list: navigate and find, and **no** copy, save or revert — absent, because this view has no such verb, not greyed. `DiffPaneContext.Side` is **null** here, and `SourceSide` / `SourceLine` name the file the line came from | A menu offering a copy over a document that is half one file and half the other, or a context claiming a side the pane does not have | `InlineDiffView.MenuItemsFor`, `DiffPanePresenter.ContextAt`; tests `InlinePaneContextMenuTests.The_unified_context_has_no_side_and_names_the_line_own_file`, `A_verb_this_view_lacks_is_absent_from_the_menu_not_greyed_in_it` |
| **No connector menu, no map menu and no header menu.** The first two controls do not exist here, and `CommandOrNull` answers `null` for `GoToChange` and `SelectBlock` so their entries are absent rather than greyed. The headers *do* exist — two of them, above the one pane — and raise nothing: this view is read-only, so it has neither of the two verbs a header menu is, and an empty list opens nothing | A menu on a control this view does not have; or a header menu offering to save a document that is half one file and half the other | `Themes/InlineDiffView.axaml`, `InlineDiffView.CommandOrNull`; tests `ConnectorAndMapMenuTests.The_unified_view_has_no_connector_and_no_map_to_ask`, `HeaderMenuTests.The_unified_views_headers_raise_no_menu` |
| **Folding is the one plan-00012-era verb this view does have.** `CommandOrNull` answers `null` for `GoToChange` and `SelectBlock` because neither control exists here, but all four folding commands are present: one pane has runs of matching lines like any other and hiding them keeps no alignment between two of anything. Its runs come from `InlineDocument.Lines` with **no boundary rule** — a unified document has no padding to orphan, which `PaneMetadata` already says by yielding no padded lines for one | A boundary rule applied here, costing a row per fold for a reason that does not exist; or folding absent from the view where it is simplest | `FoldPlan.For(InlineDocument, …)`, `InlineDiffView.RefreshFolds`, `InlineDiffView.CommandOrNull`; test `FoldingOptionTests.The_unified_view_folds_its_own_runs` |
| **A rebuild refolds, and refolds last, because here a rebuild rewrites the text.** A build never touches a side-by-side view's documents; here applying a model is what rewrites the pane's text (`ComposeUnifiedText`), and until the folds are computed again the pane's collapsed sections describe the text that was replaced. So `InlineDiffView.ApplyModel` does what `DiffBuildController.ApplyModel` does — forgets the runs the reader opened, resets the projection, calls `RefreshFolds` — with the refold after the text is composed, on every model: new sources and a changed option alike | AvaloniaEdit throws `InvalidOperationException` from the layout pass — *Line N was skipped by a VisualLineElementGenerator, but it is not collapsed* — after any rebuild with folding on, and the pane stops measuring: a stale extent and no current-block border. Or, refolded without forgetting, a run stays open because the reader opened one that began on the same line of the old model | `InlineDiffView.ApplyModel`, `InlineDiffView.ComposeUnifiedText`, `InlineDiffView.RefreshFolds`; test `FoldingOptionTests.A_unified_rebuild_keeps_the_option_and_forgets_the_runs_the_reader_opened`, over new sources and over `IgnoreCase`. The throw comes from a dispatcher job while the test awaits the build, which the runner reports apart from the test as a cleanup failure — so the test collects `Dispatcher.UIThread.UnhandledException` and asserts on it |
| **No emphasis.** `InlineDiffView` has no `LeftEmphasis` or `RightEmphasis`, and its pane's `DiffPanePresenter.Emphasis` is never set | A side's range shaded in one pane that interleaves both files, where the other side's lines split it and a context line it holds appears once, so the shade marks lines the range never named. What to mark here is a question of its own, plan 00035's decision 8 | `InlineDiffView`, `EmphasisRenderer` |

## 8. Contributing back

Anything that belongs in ClaudeForge goes there first, as a branch and pull request in the same
working session; the plan's *Contributing back to ClaudeForge* section and the *Upstreamed to
ClaudeForge* table in `PROGRESS.md` are the record.

### Mechanics, learned the hard way

**Never `git checkout` in the ClaudeForge checkout.** Another session may be working in it. Use a
worktree instead, which leaves that checkout's `HEAD` where it was:

```bash
git -C /home/janus/c/cl/ClaudeForge worktree add <scratch-path> -b <branch> main
```

Announce the intent to the ClaudeForge session first if one is running (`ListAgents`); if none is,
there is nothing to collide with, but the worktree rule still stands.

**Whether an agent session can use SSH depends on the session, so probe it rather than assume.** On
2026-09-08 a sandboxed session's network was host-and-port allowlisted: `github.com:443` and
`api.github.com:443` connected, while `github.com:22`, `ssh.github.com:443` and `1.1.1.1:22` all
timed out, so an SSH remote hung until it was killed and GitHub's port-443 SSH endpoint was no way
around it. On 2026-09-25 a session in the desktop app reached `github.com:22`: `ssh -T` authenticated
and `git fetch` over the `git@` remote worked. The probe bounds itself, so it needs no `timeout`,
which macOS does not ship:

```bash
ssh -T -o BatchMode=yes -o ConnectTimeout=8 git@github.com
```

Exit 1 with *"successfully authenticated"* is a working SSH; a timeout is not. HTTPS works either
way, so it stays the way to push — with `gh` as the credential helper, which is how ClaudeForge
PR #44 landed:

```bash
git -c credential.helper='!gh auth git-credential' push https://github.com/JanusMael/ClaudeForge.git HEAD
```

`gh` itself is authenticated over HTTPS, so `gh pr create` and `gh api` work normally.

**`main` takes a change only through a pull request, and an admin's direct push does not say it skipped
one.** Its ruleset requires a pull request and six checks by name — `ci.yml`'s
`Build & Test (ubuntu-latest)`, `Build & Test (windows-latest)`, `Build & Test (macos-latest)`,
`Culture Leg (de-DE)`, `Trim Check (Release linux-x64)` and `conventions` — up to date with `main`, and
admins bypass it always, so `git push origin main` from an admin's account succeeds without a word. Push a
branch and merge its pull request. Renaming one of those jobs renames a required check, which is a ruleset
edit and Brian's.

**A pull request description ends at its last line** — no AI attribution trailer, the same rule
commits follow. Say so once at the point of use when a session instruction asks for one.

**`cmd | head -n; echo $?` reports `head`'s exit code, not `cmd`'s.** This produced a confidently
wrong conclusion during the work above: an `ssh` probe that had actually failed was read as having
succeeded, because `head` exits 0 regardless. Capture the status without a pipe, or read
`${PIPESTATUS[0]}`. The same trap applies to any pipeline whose last stage always succeeds.

### Avalonia and drivable-UI lessons go to Inspections

`docs/avalonia-gotchas.md` and `docs/ai-drivable-ui.md` in `JanusMael/Bennewitz.Ninja.Inspections` are
the one living copy of each. Inspections is XamlQuality's repository under a new name: the old name
redirects to it, the `Bennewitz.Ninja.XamlQuality` package keeps its id, and `ListAgents` still shows
the session working there as XamlQuality. A new Avalonia foot-gun, a lesson about driving or verifying
a desktop UI by agent, or a correction to either document goes to that session by message, with the
versions and the measurement or source behind it, or as an issue in that repository when no session is
running. Keep no copy here: once a lesson lands there, what stays in this file is a pointer, plus
whatever is specific to DiffView or to this machine. `DECISIONS.md` records why.

## 9. Looking at the running app

> Written when this section was 75 lines of prose about driving the demo on one Linux box, each
> paragraph a recipe someone had rebuilt from scratch. **The instruments are committed now** — plan
> 00023 — so this section names the verbs and keeps only what a verb cannot carry: the traps that
> are about the machine rather than about the driver, and the judgement a frame cannot give.

**`scripts/drive-demo.{sh,ps1}` drives the demo; `scripts/catch-crash.{sh,ps1}` judges a test run.**
Both are thin wrappers over a .NET 10 file-based app, and both run on every platform here. Reach for
them before rebuilding a driver from this prose: they carry the traps below, and `DriveDemoTests`
holds how they read.

| Verb | What it does |
|---|---|
| `launch [demo flags]` | Builds the demo and starts it detached, then waits for its window; prints the pid and where it logs |
| `window` | The demo's main window |
| `geometry <window>` | Position, size and whether it is on screen |
| `key <chord>` | A key chord into the demo, in `xdotool`'s spelling (`ctrl+Down`, `shift+F7`) on both back ends |
| `click <button> <x> <y> [in <window>]` | A click, in window-relative coordinates |
| `click <button> --id <path>` | A click on the part a path of `AutomationId`s names — Windows only |
| `drag <button> <x> <y> to <x> <y> [in <window>]` | Press, travel in steps, release from a `finally` — because a press and a jump are two positions and not a gesture. Both ends are read against the same window |
| `mark` / `popup` | Remember the top-level windows there are, then name the one that appeared |
| `capture <window> <out.png>` | The window's pixels |
| `hover <x> <y>` / `hover --id <path>` | Park the pointer there and wait for a tooltip; it becomes the popup |
| `probe <path>` | What the reader can say about that part — bounds, whether it holds the keyboard, a `RangeValue` where it has one — and **`absent` where it is not in the tree**, which is an answer rather than a failure. Windows only |

Verbs chain with `then`, and what a chain learns — the mark, the popup, the pid — is kept for the
next invocation. `--parse`, `--parse-children`, `--parse-info`, `--parse-chord` and `--parse-element`
run nothing and print what the driver read, which is what makes it testable without a window.

- **Read the demo's log before reproducing anything.** Since plan 00029 it says what was *done*, not
  only what the control did. The demo writes the machine, the window's size and scaling and each
  choice from its menu bar with the state it left; the library, raised to the demo's `Information`,
  writes every act on the views' own surfaces since plan 00037: each command by name and where it came
  from, each choice from a pane's menu, the find bar's acts, each copy a pane asked for, each edit once
  it rests, where each navigation landed, where each click in a pane landed, each selection a pointer
  made and each fold that opened. Positions and counts, never text. `LogPaths.LogsDirectory` is where,
  and *Debug ▸ Open logs folder* opens it.
- ⛔ **An empty log after a driven step means the step did not arrive.** It is a live file — measured
  on Windows, a click was readable from outside the process within a second — so the log not moving
  is the signal and it is the correct one. Reading it as a slow sink cost a session an hour here, and
  the real cause was a click that had gone into another application entirely.
- **A pane menu's entries are written by the library, which wraps them as it builds the menu**, after
  every handler of the opening event, so the demo's own entries are written whatever order its handlers
  were added in. Plan 00029's `ActionLog` wrapped them in that same event and had to be built after the
  window's own subscriptions, which no longer binds it
  (`DemoActionLogTests.A_context_menu_choice_is_written_as_its_verb_and_the_demo_s_own_entry_by_its_header`).
- **A new demo item goes in the submenu of View its subject belongs to, with an `AutomationId` of its
  own.** View's own rows are submenus and *Find…*, which is what keeps it shorter than its popup, every
  row on screen at 200%. An entry's id is what the interactive pass finds it by, a submenu opened by its
  id before an entry in it is clicked, and `DemoMenuTests.Every_entry_of_the_demos_menus_declares_an_id_of_its_own_unique_within_its_menu`
  holds every entry to one.
- **A captured window is a look, not a test.** It is one machine, one variant and one moment. The
  snapshot frames under `Snapshots/` with their pixel assertions stay the evidence, per §5. This is
  for the judgement a frame cannot give — whether a thing reads right at real size, in a real window,
  at the real DPI.
- ⭐ **A step is judged by the state it changed, not by whether its verb threw** — plan 00033.
  `scripts/drive-demo-interactive.ps1` asserts after every step, and the rule for where to read from
  is: **UI Automation where the tree answers, the demo's log where it does not, a frame only where
  neither can.** The tree answers focus, presence and geometry, and — through the stock scroll bars
  inside AvaloniaEdit's template, not through any peer of ours — the scroll offset. It answers nothing
  about values or toggle state, so a menu item's tick and the current change index come from the log.
  ⛔ **A reading that could not be taken is listed as *unread*, never counted as a pass**: three
  separate times in that plan a summary reported success because nothing had been *recorded* as a
  failure, including for a run that died after one frame of thirteen. **Absence of recorded failure is
  not success.**
- ⛔ **Ask before running anything that borrows the desktop, when anyone is at the machine.** The
  driver's refusals stop it doing the *wrong* thing; nothing stops it doing the right thing to the
  wrong person. `scripts/drive-demo-interactive.ps1` launches a window, moves the pointer and presses
  keys, and on 2026-10-09 it did that to someone mid-sentence — four times, because each diagnosis of
  the previous run launched another one. **`capture` needs none of this**: `PrintWindow` draws a
  window that is behind others, so frames can be taken without touching the foreground. Reach for the
  capture half unless the thing under judgement is a gesture.

### What both back ends refuse, and why it is the whole safety story

**A driver that acts where it was not aimed is worse than one that fails**, because it reports
success. Both back ends therefore check before they act, and the two platforms arrived at that rule
from opposite directions:

- **Neither sends a click outside the window it is relative to.** Under X11 that guards a coordinate
  the caller got wrong; on Windows it also guards a window lying *over* the demo, because an injected
  click goes to whatever is topmost at that pixel — measured, every click went into another
  application and the driver reported success.
- **The Windows back end will not type unless the demo actually holds the keyboard**, because an
  injected chord goes to whatever does: `ctrl+f` or `ctrl+s` into the person's own window does
  something real. `SetForegroundWindow` is unreliable, so asking is not evidence of getting — and the
  rule is **input, not incumbency**: XamlQuality measured it refused to a process that had sent no
  input and *granted* to one that just had (2026-10-13, Avalonia 12.1.3), which is narrower than this
  file's earlier "refused for a process that does not already hold the foreground". Either way the
  back end checks `GetForegroundWindow` rather than trusting the call.
- ⛔ **Neither raises the demo to satisfy those checks, and neither should.** Raising it over the
  person's work takes *their* clicks instead — the same defect pointed the other way. ⭐ **And a raise
  is not even useful**: an open menu lasts only while its window holds the **foreground**, so a raise
  that changes the foreground finds the menu already closed, while a window that holds it keeps its
  menu open through every raise there is. A window behind another needs no raise at all — a click on
  its menu header, where the guard above finds that header uncovered, activates it and opens the menu
  in one click. ⚠ **This file said for four plans that the raise light-dismissed the menu, which is
  the wrong mechanism**: XamlQuality measured it (Avalonia 12.1.3) and the entry is theirs, §8.
  Practice: open a menu once its window holds the foreground, then click the item **without raising
  or clicking the window in between** — a click on its own **title bar** closes the menu with no
  change of foreground.
  The TailBlazer port, which runs about thirty of these harnesses on this estate, sends no synthetic
  input on a shared desktop at all for this reason. A by-hand pass here is attended, so the input
  verbs stay and an unobstructed, focused window is a **precondition the driver checks**.

### On Windows

- ⛔ **Every verb takes physical pixels, so a number in a pass is right at one scaling and one dock.** At
  200% a click meant for View's header opened File, and a drag meant for the splitter selected text. A
  part's place is read from UI Automation as the pass runs (`ElementRect`, `ClientOrigin` in
  `scripts/drive-demo-interactive.ps1`), and `-ExpectScaling` fails a pass at any other scaling, reading the
  demo's own `Window:` line, because `AppliedDPI` is written at sign-in and outlives a change in Settings.
- **Parts are addressed by `AutomationId`, never by name** — the names are translated into eight
  locales. `click left --id SideBySide/LeftPane/LineNumbers`: each step is unique within the step
  before it, which is the scope `DECISIONS.md` lays down and `fixtures/automation-ids.txt` pins. The
  reader is `scripts/drive-demo-uia.ps1`, a script of its own because UI Automation's managed client
  lives in the Windows Desktop framework and referencing it would make a portable driver a
  Windows-only one.
- ⛔ **`key` needs a `click` before it on a window nobody has touched.** Holding the foreground is not
  the same as having something focused inside, and a chord sent into that gap reaches **the window's
  own key bindings and not a view's** — XamlQuality's narrowing of what was recorded here as "nothing
  at all" (2026-10-13). For this demo that is the same outcome, every chord worth driving being the
  view's: it reads as "synthetic input does not work here", which is the expensive wrong conclusion.
  `click left --id SideBySide/LeftPane then key ctrl+f` opens the find bar; the chord alone does not.
- ⛔ **A running demo locks its own assemblies**, so the solution cannot rebuild while it is up —
  `dotnet test` fails with MSB3027 naming the process. No Linux equivalent. Close it by the pid the
  launch recorded, never by name.
- **A part switched off is genuinely absent from the automation tree** — the map, the headers, the
  strip, the banner's action and the find bar are hidden through `IsVisible` — so "not found" is
  usually a part that is off rather than a part that is missing, and the driver says so.
- **Synthetic motion raises a tooltip here**, which is what plan 00023 expected of `SendInput` and
  the reason `hover` is a verb rather than a museum piece.
- The capture traps are XamlQuality's now (§8): `PrintWindow` without `PW_RENDERFULLCONTENT` returns
  an entirely black frame for an Avalonia window and reports success, and a process that has not
  declared itself per-monitor DPI aware is answered in virtualised coordinates.

### On Linux, and on this box in particular

What a driver meets under X11 in general lives where §8 sends it, in Inspections'
`docs/avalonia-gotchas.md` under *Linux platform integration*, measured on this box and checked there
against the merged document:

| What | Inspections' entry |
|---|---|
| A menu, a context menu and a tooltip are each a popup of their own, laid out a pass after it opens; mutter's own override windows, and the X keyboard focus a right-click leaves on one of them; accelerators that do not arrive where a click does | *Driving an Avalonia app with `xdotool`: a popup is its own X window, and accelerators do not arrive* |
| A frame grabbed from before the action, and a black frame from a session that is not presenting | *Under X11, a grab cannot say whether an action took* |
| `getwindowgeometry` counting a frame twice, and `xwininfo`'s free-text list of windows | *Under X11, `xdotool getwindowgeometry` counts a window frame twice, and `xwininfo` lists windows in free text* |

What stays here is this machine's and the demo's.

- **The session is Wayland (`XDG_SESSION_TYPE=wayland`) with XWayland at `DISPLAY=:0`, and the demo
  is an XWayland client** — Avalonia's X11 backend — so it has a real X window that can be grabbed.
  So does Beyond Compare, at `/usr/bin/bcompare`, which is the reference a by-hand pass compares
  against. The demo's own window is **1100×720**.
- ⛔ **Nothing can grab the root, and that is XWayland rather than a refusal.** Every client is
  redirected to a Wayland surface, so the X root holds no client pixels: a root or region grab comes
  back **solid black**. Reading that as "the compositor refuses grabs" is the mistake.
- **`ffmpeg`'s `x11grab` by window id is what works here; ImageMagick's `import` does not**, in any
  form, though it is installed. `XAUTHORITY` matters — without it `x11grab` reports *outside the
  screen size 0x0*, which reads like a compositor problem and is an auth one.
- **The main window is the one titled `DiffView Demo`, not the widest** — the F12 live-log window
  shares the class and is wider.
- **The driver carries the entries above.** `popup` takes the viewable window that was not there at
  the `mark` and is more than a pixel each way, which passes over mutter's guard window, there before
  any mark, and its 1×1; a click outside the window it is relative to is refused; positions come from
  `xwininfo`'s absolute upper-left; and `capture` refuses a frame with no pixel brighter than black,
  and keeps the file.
- **A tooltip can be driven here**, whatever this file said from 2026-09-13 until **2026-09-28**,
  when `hover` raised one on every trial; `DECISIONS.md` has the trials. A driven frame judges a
  tooltip's layout at real size and in a locale, and the headless tests that assert its text stay the
  evidence for the text.
- **`xdotool` and `wmctrl` are installed, so the app can be driven and not only looked at.** This
  section claimed the opposite for three plans; check before repeating it.
- **The demo's flags** are `--theme`, `--variant`, `--left`, `--right`, `--unified`, `--viewer`,
  `--edit left|right|both`, `--palette colour-blind|default`, `--culture` and `--log-level`. `--edit`
  and `--palette` each set the same menu item the View menu does, so a flag and the menu cannot
  disagree. `--palette` exists because the capture half drives nothing, so without it the
  colour-blind palette — the one palette whose purpose is that some readers cannot use the other —
  was reachable only by clicking through a menu.

### When the whole session is wedged rather than not presenting

A **black frame** means the session is not presenting. There is a second, worse state that looks
similar from a distance, and on **2026-09-12** it cost a session's afternoon to work out from scratch.

The signature, all four together:

| Symptom | Why it misleads |
|---|---|
| `xdpyinfo` answers, and reports `dimensions: 0x0 pixels` | Display `:0` exists, so the usual "no display" checks all pass |
| `ps` hangs while `cat /proc/loadavg` is instant | It blocks reading one wedged process's `/proc/<pid>/stat`. `/proc/<pid>/comm` still reads |
| Load average climbs past 20 with `procs_running 1` and `procs_blocked 0` | Load counts `TASK_UNINTERRUPTIBLE`; `procs_blocked` counts only **iowait**. Tasks stuck on a `dma_fence` are neither running nor iowait, so they are invisible in the obvious counter |
| SSH accepts the TCP connection and then hangs before the prompt | `sshd` authenticates, then PAM calls `systemd-logind`, which is wedged. "SSH is up" is true and useless |

That is a **GPU hang**, not a display problem. Confirm it with `sudo journalctl -k` — `dmesg` is
refused here, `kernel.dmesg_restrict` is 1 — and look for `ring <engine> timeout` followed by
`GPU reset begin!`. If `MES(...) failed to respond` and `psp gfx command LOAD_IP_FW failed` follow,
the device reset has itself failed and **there is no software recovery**: every outstanding
`dma_fence` is unsignallable, so anything that touches the GPU blocks forever. A power cycle is the
only way out and nothing is lost by taking it — the journal is persistent, so the whole failure can
be reconstructed afterwards from `journalctl -b -1`.

**Do not conclude anything about the app from this.** Its window is gone because the compositor is,
and a run that ends this way has produced no evidence either way.

The two machine-level mitigations that exist as of 2026-09-12 — a udev rule that saves the device
coredump before it expires, and `kernel.hung_task_panic` with `kernel.panic=20` — are configuration
of this host, not of this repository. They are documented in the `lmstudio-opencode` repo.

### Two ways a grab fails that look like the app's fault

Both cost time on **2026-09-13**, and the driver carries both.

- **`xdotool search --class DiffView | head -1` can return an unmapped window.** The demo has two
  matching X windows; the first is `IsUnMapped` and `x11grab` rejects it with `error_code:8` — a
  `BadMatch`, which reads like a geometry or compositor problem and is neither. Filter on map state.
- ⛔ **`pkill -f 'DiffView.Demo'` kills the turn, not the app.** The pattern appears in the agent
  harness's own shell command line, so the shell matches itself and the turn ends at exit 144 — the
  same exit code the harness's own reaping produces, which sends you looking in the wrong place.
  Close the window instead, or kill a pid you recorded at launch.

### Driving a locale

`--culture <name>` sets `DiffViewLocalization.Culture` before the first window, which moves the
library's text without touching the operating system. The demo's own chrome stays English on purpose,
so a frame shows exactly the surface under judgement — and the status strip names the culture, which
is how you confirm the flag took rather than assuming it.

Measure before you look: `scripts/measure-menu-width.{sh,ps1}` reports each locale's widest menu
entry against English's in display columns, a CJK glyph taking two, and the widest locale is not the
one you expect: on 2026-09-13 German measured 100% of English's widest menu entry and Portuguese 117%.

## 10. AgentBaseline

`src/AgentBaseline` is plan 00034's tool, not a package: it reviews many machines' `CLAUDE.md` or `AGENTS.md`
against one seed and saves one baseline. It hosts `SideBySideDiffView` as any host would and changes nothing in
the library. Its window is the third subject of the `src` gates, and each of its steps' tests is held by a
committed proof set under `tests/AgentBaseline.Tests/Mutations` — both §5.

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| The left's source is assigned once, in the session's constructor; cycling assigns the right alone | An equal `PaneSource` is skipped and a differing one replaces the left's `TextDocument`, so the first cycle that changes any member of the left's source loses every edit and the undo stack | `ReviewSession`'s constructor, `ReviewSession.MoveTo`; test `ReviewSessionTests.Editing_the_left_and_cycling_the_right_twice_keeps_the_edit_and_its_undo` |
| Neither pane's source carries a path | The header's menu offers the view's `Save`, which writes a side back to its source's path — the seed machine's live file | `ReviewSession.Show` and the constructor; test `ReviewSessionTests.The_view_cannot_save_the_accumulator_over_the_seeds_own_file` |
| A take or a drop edits the left's own document where a parse of the left's live text puts the section, and is refused unless every section it is not about comes out byte-identical | A take placed by the diff's alignment writes one rule over another, as `CopyToLeft` would over a reordered candidate | `AccumulatorEdits.Take`, `AccumulatorEdits.Drop`; test `SectionDecisionTests.Taking_a_section_from_a_reordered_candidate_leaves_every_other_section_of_the_accumulator_byte_identical` |
| The right pane shows the candidate re-broken against the left as it reads when the candidate is shown: each paragraph in the lines of the left's paragraph holding its words, the one under its own heading path first, or else in those of its counterpart, the paragraph a line diff of the two sides' paragraphs at its heading path pairs it with, a word diff moving each break; every shown text gives the candidate's heading paths and folds to it section by section, or the re-break that fails is not made; the caret's section, the mark, every verb and the queue's order read the shown text | A take writes lines the operator never saw; a break before a dash, a hash or a fence opens a block, and a take writes another rule; or a candidate that only re-wraps the seed is reviewed first | `ShownCandidate.Of`, `ParagraphBreaks.Paragraphs`, `ReviewSession.Shown`, `Corpus.Queue`; tests `ShownCandidateTests.Every_block_equal_in_words_to_one_of_the_accumulators_shows_in_its_lines`, `ShownCandidateTests.A_paragraph_differing_in_one_word_shows_every_other_line_as_the_accumulator_does_and_that_word_in_a_line_pair_of_its_own`, `ShownCandidateTests.A_paragraph_whose_re_break_would_open_a_list_is_shown_as_written_and_the_others_are_re_broken`, `ReviewSessionTests.A_take_writes_the_section_as_the_right_shows_it`, `CorpusTests.A_candidate_is_counted_re_broken_against_the_seed_so_one_that_only_re_wraps_it_comes_last` |
| Markdig locates the headings and the text comes from the outline's own lines; a document's title is in no heading path | No heading found in a document wholly nested in a list item; one rule under two titles read as two | `MarkdownOutline.Read`; tests `MarkdownOutlineTests.A_document_wholly_nested_in_a_list_item_yields_its_headings`, `MarkdownOutlineTests.A_documents_title_is_in_no_heading_path_so_its_sections_keep_theirs_whatever_it_is_called` |
| A section's identity is its heading path and a hash of its normalised content folded, each soft break inside a paragraph one space, its trailing blank lines left out | One rule hashed over CRLF, a list's indent or where one machine breaks its lines never matches itself on another, and a decision about it stops holding there | `SectionIdentity.Of`, `SectionIdentity.HashOf`, `ParagraphBreaks.Fold`, `MarkdownSection.Content`; tests `SectionIdentityTests.Line_endings_and_a_list_nesting_do_not_change_a_sections_identity`, `SectionIdentityTests.A_rule_wrapped_otherwise_keeps_its_identity_and_text_with_no_soft_break_hashes_as_it_did` |
| Build and tool output is pruned during the walk and counted, never descended | A walk that judges what it finds after visiting it costs the whole disk | `CorpusWalk`; test `CorpusExclusionTests.Build_output_is_counted_and_never_descended_while_everything_else_is_walked` |
| The durable store holds taken, rejected and dropped and nothing deferred, and the session store is never written | A deferral spelled as a rejection hides a rule from every later run though nobody decided against it | `DurableStore`, `SessionStore`, `DecisionFile`; test `RestartTests.Decisions_saved_with_a_baseline_are_found_by_the_next_run_and_nothing_put_off_is_among_them` |
| The decision file is read strictly and names its target, and the start-up refuses one written for another target | A key read wrongly answers for a rule nobody decided; a `CLAUDE.md` review begins from decisions about an `AGENTS.md` | `DecisionFile.Parse`, `Startup.Prepare`; tests `DecisionFileTests.A_decision_file_this_tool_did_not_write_is_refused_and_says_why`, `StartupTests.A_decision_file_written_for_another_target_is_refused_naming_both` |
| Staleness is read, never marked, against what each candidate was reviewed against as it left the right pane: the candidate on the right is never stale, a section a candidate has no version of or carries as the left now holds it stales nothing, and so does a section the left has lost | Literal staleness — every take staling every candidate reviewed before it — and a save that warns about everything | `SessionStore.MoveTo`, `SessionStore.StaleIn`, `ReviewSession.Staleness`; test `StalenessTests.Taking_a_section_a_candidate_has_no_version_of_leaves_it_unstale_and_one_it_carries_differently_marks_it` |
| A save never writes over a file the corpus read, writes LF, and goes over stale candidates only once exactly that staleness is accepted — in the window, by a second save over the same staleness and the same text | The seed machine's live file overwritten, or a stale baseline saved without a word | `BaselineOutput.Write`, `ReviewWindow.OnSave`; tests `BaselineOutputTests.A_save_never_writes_the_baseline_over_a_file_the_corpus_read`, `SaveTests.A_save_over_stale_candidates_writes_nothing_and_says_where_and_a_second_save_accepts_it` |
| The report says each take as the save reads it — edited, removed or taken | The one line of the report that can be a quiet lie: a take edited by hand reported as the source's version | `BaselineOutput.Report`, `DurableStore.Reconcile`; test `SaveTests.The_report_says_an_edited_take_was_edited_and_a_removed_one_removed_and_the_file_names_its_target` |
| The command line infers nothing: one corpus, named as a manifest or as a path list, and each option once | A corpus told apart by its extension, or a seed implied by the order | `Startup.Parse`; test `StartupTests.A_command_line_the_start_up_cannot_read_is_refused_and_says_why` |
| A verb acts on the section the window marks and on no other: Take, Leave and Defer while that is in the right pane, Drop while it is in the left. Otherwise it does nothing and says what is marked, or that no section is, and which pane to put the caret in; with nothing marked and its own pane's caret above the first heading, it says that instead. The section marked is the one at the caret that moved last, or at the caret of the pane that took the keyboard since; a take leaves its own marked, and a drop or a move to another candidate leaves none | A drop removes the section under a caret the operator left behind, while the mark and the line stand on the one just taken; or a second press of Drop removes the section beside the one the first removed | `ReviewWindow.SectionFor`, `ReviewWindow.NameAtCaret`, `ReviewWindow.NameSection`, `ReviewWindow.NameNothing`, `ReviewWindow.OnLeftPaneFocused`, `ReviewWindow.OnRightPaneFocused`; tests `NamedSectionTests.A_drop_after_a_take_on_the_right_removes_nothing_and_says_which_pane_to_put_the_caret_in`, `NamedSectionTests.Take_leave_and_defer_do_nothing_while_the_baselines_section_is_marked_and_say_where_to_put_the_caret`, `NamedSectionTests.The_pane_that_takes_the_keyboard_names_the_section_at_its_caret`, `NamedSectionTests.A_take_leaves_its_own_section_marked_though_its_edit_moves_the_left_caret`, `NamedSectionTests.A_drop_leaves_nothing_marked_so_a_second_press_removes_nothing` |
| A caret still at its line and column has not moved, whatever it raised: `ReviewWindow` compares `Caret.Location` with where it last saw that caret before it marks a section or lets the section walk count from it. AvaloniaEdit raises `Caret.PositionChanged` for a change of visual column alone, as when the pane that has the keyboard settles its caret over the padding a landing model gave its line. An edit under a caret that stays, as the Delete key makes, is read from the left pane's `TextChanged` instead, and only while a section of the baseline's is marked: with none marked it marks none | After a move to a candidate whose first line is padded the window marks a section nobody pointed at, and the first press of *Next section* passes over the candidate's first section that differs; or the mark and the line go on giving a heading as it read before Delete changed it | `ReviewWindow.FollowCaret`, `ReviewWindow.OnLeftTextChanged`; tests `NamedSectionTests.A_candidate_whose_first_line_is_padded_opens_with_nothing_marked_though_its_pane_has_the_keyboard`, `SectionWalkTests.The_first_press_on_a_candidate_whose_first_line_is_padded_counts_from_the_top`, `NamedSectionTests.A_heading_edited_under_a_caret_that_stays_is_named_as_it_reads_now` |
| The line under the panes names the section the window marks as it comes to mark it — the candidate's, with what the durable store knows of it, or the baseline's, with what Drop does to it — and not again while the caret stays in that section, so a verb's outcome stands there. A caret that leaves every section takes with it a line that named one, and leaves a verb's words standing | The operator presses a verb not knowing what it acts on; a verb's outcome is replaced by the caret move its own edit made; or the line goes on naming a section no verb acts on | `ReviewWindow.NameAtCaret`, `ReviewWindow.Say`; tests `StandingLineTests.Whichever_pane_s_caret_moved_last_is_the_one_the_line_names`, `StandingLineTests.A_refused_drops_outcome_stands_while_the_left_caret_moves_within_its_section_and_goes_as_it_enters_another`, `NamedSectionTests.A_caret_that_leaves_every_section_takes_with_it_the_line_that_named_one` |
| The mark is `SideBySideDiffView.LeftEmphasis` or `RightEmphasis`, from the section's heading to its last line of text, with the other pane's cleared; a caret in no section marks nothing, and a mark in the left is read again on every move of its caret, typing included, ahead of the early return that keeps the line from naming a section twice | The operator presses a verb over one shaded block while the window acts on another; a mark left over a candidate a move replaced; or a rule typed under a section left outside its mark | `ReviewWindow.NameSection`, `ReviewWindow.NameNothing`; tests `StandingLineTests.The_mark_follows_the_caret_that_moved_last_and_leaves_the_other_pane_unmarked`, `StandingLineTests.A_move_to_another_candidate_clears_the_mark_on_either_side`, `StandingLineTests.Typing_that_moves_a_sections_end_under_its_heading_moves_the_mark_with_it` |
| The section walk holds the sections that differ — each of the candidate's that the accumulator holds no identical version of, compared by `SectionIdentity`, and each of the accumulator's at a heading path the candidate has none at — each in the pane that has it, the right when both do, ordered by the rows of the view's public model, the left's first on one row; a press counts from past the section its caret is in, the accumulator's version of a section the walk visits on the right counting as that section, or from its caret's row in no section | A press lands on a section with nothing to decide, or on a pane no verb reads; the walk jumps about the screen rather than going down it; or a press from inside a section lands back on its own heading, or across on the other pane's version of it | `SectionWalk.Step`, `ReviewSession.SectionAfter`, `ReviewSession.SectionBefore`; tests `SectionWalkTests.The_walk_holds_the_sections_that_differ_each_in_the_pane_that_has_it`, `SectionWalkTests.The_walk_runs_in_the_rows_the_panes_show_and_so_in_the_candidates_own_order`, `SectionWalkTests.A_press_counts_from_past_the_section_its_caret_is_in_from_a_caret_in_no_section_and_from_the_top` |
| *Previous section* and *Next section*, and Ctrl+P and Ctrl+N bound on the window, put the keyboard in the pane the section goes to and its caret at the heading's first column with nothing selected, and scroll the heading's own row, below any padding, to the top of the view; a press counts from the caret of the pane that has the keyboard, or last had it while a button has it, and from the top until a caret moves on the candidate shown, a move's own reset of the right's caret excepted; past an end it comes round and says so, or, with `ReviewWindow.WrapSectionWalk` false, says so and moves nothing | A press after a take goes on from wherever the edit left the left's caret; the first press on a candidate skips its title; a landing shows a padded heading's padding and not the heading; or a landing where the caret already is leaves the mark and the line in the other pane | `ReviewWindow.WalkSections`, `ReviewWindow.Land`, `ReviewWindow.WrapSectionWalk`, `ReviewWindow.NextSectionGesture`, `ReviewWindow.PreviousSectionGesture`; tests `SectionWalkTests.A_press_after_a_take_counts_from_the_pane_with_the_keyboard_and_not_from_the_caret_the_take_moved`, `SectionWalkTests.The_first_press_on_a_candidate_counts_from_the_top_with_the_keyboard_in_a_pane`, `SectionWalkTests.The_headings_row_comes_to_the_top_of_the_view_below_any_padding_and_as_far_as_the_view_goes_near_the_end`, `SectionWalkTests.A_landing_clears_the_selection_and_marks_its_section_where_the_caret_already_was`, `SectionWalkTests.A_press_that_comes_round_to_where_it_started_names_and_marks_its_section_again` |
| After a drop a press of the section walk counts from where the section it removed was, a line of each pane read before the edit, and not from a caret, until a caret moves, a pane takes the keyboard or another candidate is shown | A press passes over the section beside the one dropped, which the drop leaves unmarked, so that of sections in a row only the baseline has, every other one is shown; or, counted from the baseline's next section, it passes over one only the candidate has that the re-diff lifted above that one | `SectionWalk.PlaceOf`, `SectionWalk.Step`, `ReviewSession.Drop`, `ReviewWindow.NameSection`, `ReviewWindow.NameNothing`; tests `SectionWalkTests.A_press_after_a_drop_goes_to_the_section_beside_the_one_dropped_either_way`, `SectionWalkTests.After_a_drop_a_press_finds_the_sections_beside_the_one_dropped_before_the_re_diff_and_after_it`, `SectionWalkTests.Where_a_dropped_section_was_is_counted_from_until_a_caret_moves_or_another_candidate_is_shown` |
| The window's theme button is AppServices' `ThemeToggleButton`, which shows and is named by the theme a click switches to, never the one on screen; a click sets the application's theme, which until the first click is its default and follows the system's. `Startup.Open` gives it its service, the application's one `AvaloniaThemeService`. Its name, its tooltip and its automation id, `ThemeToggle`, are its own, set in code, so the markup names none and the gates over the markup do not read it | With no service the button shows nothing and a click switches nothing; a service built by each window puts the application back to the system's theme every time one is made; or the button reaches a person with no name or no tooltip and both gates pass | `Startup.Open`, `ReviewWindow.axaml`; test `StartupTests.The_window_opens_in_the_systems_theme_and_its_button_switches_the_whole_app_to_the_theme_it_names` |
| AgentBaseline logs each act of the operator's under `ReviewLogging.Category` and nothing more: a move with what made it, a press of the section walk with where it went and what made it, a verb with the section's heading path and what it did, or, where it found no mark in its pane, what was marked and where, a save's outcome, the window's size once a resize rests, and the start-up's command line, corpus and what it left out. A caret's move writes nothing and no line carries a section's body. `ReviewLog` formats every line, and the view is handed `ReviewLogging.Factory`, which raises the library's interaction category and no other. The theme switch is written by AppServices' service, `[Theme.Toggle]`, to the process's own logger, which is the one `ReviewLogging.Initialize` writes through, so the two are one log. The start-up hands the diagnostics package `ReviewLogging.Options`, which it must accept: the log named `agentbaseline`, holding no `-` the package would refuse, and keeping `Information` | A reader cannot tell whether F8 or the button moved the review, or where a press of the section walk went; a press that did nothing reads as one never made; a line for every caret move buries the path; a body under review reaches the file; or the pane the window died in is missing from the log, its acts written at a level the file does not keep; or the tool dies before its window opens, the package refusing the log's name | `ReviewLog`, `ReviewLogging`, `ReviewLogging.Options`, `ReviewWindow`, `Program.Run`; tests `ReviewLogTests.A_scripted_review_writes_one_line_per_move_verb_save_and_theme_switch_and_none_for_a_caret_move`, `ReviewLogTests.A_press_of_the_section_walk_writes_where_it_went_and_what_made_it`, `ReviewLogTests.A_verb_whose_pane_holds_no_marked_section_writes_what_is_marked_and_where`, `ReviewLogTests.No_line_carries_the_text_under_review`, `ReviewLogTests.The_view_is_handed_the_factory_so_a_click_in_a_pane_lands_in_the_same_log`, `ReviewLogTests.Only_the_librarys_interaction_category_is_raised_to_the_level_the_log_keeps`, `ReviewLogTests.The_diagnostics_package_accepts_the_options_the_start_up_hands_it_and_names_the_file_after_the_tool` |
| A take and a drop edit the baseline inside `SideBySideDiffView.BeginHostEdit`, so the library writes each edit `source=host`, and typing in the baseline stays the reader's | A take or a drop reads in the log as the operator's typing, or joins the typing after it into one line | `ReviewSession.Take`, `ReviewSession.Drop`; test `ReviewLogTests.A_take_and_a_drop_write_their_edits_as_the_hosts_and_typing_stays_the_readers` |
| The report reads the baseline against the seed with this run's takes and drops made to it, both ways: the lines it holds beyond that, each by its number, and the lines it lacks, each by the section it stood in. Sections pair by heading path and what no path pairs is read as one text against the other; each side is re-broken in the other's lines first, and no blank line is listed | A line copied by an arrow, typed or deleted by hand passes in the decision log for a decision's, or goes unmentioned; a section moved by hand is listed whole; or a paragraph only wrapped otherwise is listed line by line | `UnaccountedLines.In`, `BaselineOutput.Report`; tests `UnaccountedLinesTests`, `SaveTests.The_report_lists_the_lines_a_copy_and_typing_put_in_or_took_out_and_none_a_take_did`, `SaveTests.The_report_lists_a_line_deleted_by_hand_and_says_the_baseline_holds_nothing_beyond` |

## 11. The directories

Each top-level directory git tracks carries an `AGENTS.md` of its own, holding what only that
directory's files show, with a `CLAUDE.md` beside it holding `@AGENTS.md`; the root's `CLAUDE.md` and
`.github/copilot-instructions.md` point here. `scripts/repo-conventions.cs` fails while one is missing,
which is the family's conventions in Bennewitz.Ninja.Templates, configured by `.github/repository.json`.

| Directory | What it holds |
|---|---|
| `.github` | The workflows and `repository.json` |
| `docs` | The hosting guide, the proof method, and the documents tools generate |
| `fixtures` | The tests' inputs, compared byte for byte |
| `mappings` | The theme audit's reviewed key tables |
| `plans` | The plans, frozen once approved |
| `reference` | The family's reference kit, copied from Templates: ⛔ upstream checkouts in `reference/src/`, fetched and never committed — **prune it from every search** |
| `scripts` | The tools, each a file-based app |
| `src` | The libraries, the demo and AgentBaseline |
| `tests` | The test projects and their proof sets |
