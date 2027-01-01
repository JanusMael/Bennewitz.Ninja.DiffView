# AGENTS.md — `src/DiffView.Avalonia/Presenter/`

The pane: `DiffPanePresenter`, the `DiffTextArea` and `DiffTextView` it is built from, its automation peer,
`PaneMetadata` and the `DocumentPaneText` a worker reads. Each heading below names the section of the root `AGENTS.md`
its rules came from, whose number the plans cite.

## Hard invariants

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| The editor's document is the source text; padding is rendered, never inserted as lines | Offsets between the model and the editor drift; a re-diff destroys caret, selection and the undo stack | `DiffPanePresenter.Document` is assigned by the host only; `PaddingElement` has `documentLength` 0; test `DiffPanePresenterTests.The_document_text_equals_the_source_text_and_the_line_counts_agree` |
| Padding is the first of the text view's element generators, ahead of the single-character generator AvaloniaEdit creates in the `TextView` constructor: where two generators want one offset, the first to build an element with a length takes it and the rest are not asked, and padding has no length | A padded line whose first character that generator draws — a space or a tab while whitespace shows, a control character always — renders without its padding, every row below it slips against the other pane, and a copy arrow drawn in the missing padding lands on the next line's number | `DiffPanePresenter` constructor, `ElementGenerators.Insert(0, …)`; tests `ViewOptionsTests.Showing_whitespace_keeps_the_padding_of_a_line_that_begins_with_it`, `ViewOptionsTests.A_padded_line_keeps_its_padding_whatever_character_it_begins_with` |
| Bringing the caret into view brings its line's own row, with the border asked for, and a rectangle that already covers the viewport from top to bottom leaves it where it is. AvaloniaEdit's caret brings itself in as its whole visual line, a padded line's padding too, and `TextView.MakeVisible` alternates between the edges of a rectangle taller than the viewport. `DiffTextView` changes that and nothing else; it is reached through `DiffTextArea`, which re-adds the two tunnel key handlers AvaloniaEdit's protected constructor leaves out and, like the view, keeps AvaloniaEdit's style key | A drag over a padded line taller than the pane overflows the stack, AvaloniaEdit's selection handler bringing the caret in again on every scroll it causes — AgentBaseline died that way on 2026-11-19; Up onto such a line scrolls its own row out of view; a pane shorter than a row flips the same way with no padding at all | `DiffTextView.MakeVisible`, `DiffTextArea`, the `DiffPanePresenter` constructor; tests `DiffTextViewTests`, whose drags run under `ScrollTripwire` (§5) |
| A rebuild never replaces a `TextDocument`: assigning `DiffPanePresenter.DiffDocument` swaps `PaneMetadata`, redraws and re-primes | Caret, selection, scroll offset and undo lost on every rebuild | `DiffPanePresenter.ApplyMetadata` |
| Metadata access is bounds-checked and version-stamped: an unknown line is `Unchanged` with no padding, and `PaneMetadata.Version` is the model's `SideBySideDocument.Version` | A keystroke between two builds throws from a renderer | `PaneMetadata.KindOf`, `PaneMetadata.PaddingFor`; test `DiffPanePresenterTests.Metadata_for_a_different_document_renders_unknown_lines_as_unchanged_and_never_throws` |
| `PaneMetadata` is the only place the editor's 1-based line numbers meet the model's 0-based lines | Off-by-one kinds or padding on the wrong line | `PaneMetadata` |
| `SearchPanel.Uninstall()` runs in `DiffPanePresenter.OnApplyTemplate`, after the base call, because `TextEditor.OnApplyTemplate` installs one on every template application (the panel is null in the constructor) | Ctrl+F opens AvaloniaEdit's panel over the composite's find bar; a null reference in the constructor | `DiffPanePresenter.OnApplyTemplate`; test `DiffPanePresenterTests.No_search_panel_is_installed` |
| A new model re-enables every decorator | A decorator stays dark after the input that broke it is gone | `DiffPanePresenter.ResetFaults`, called from `ApplyMetadata` |
| The pane's peer answers `HasKeyboardFocus`, `IsKeyboardFocusable` and `SetFocus` for its text area, because AvaloniaEdit's `TextEditor` is not focusable and the stock peer reads its owner's own focus | A harness asks a pane being typed into whether it has the keyboard and is told no, or `SetFocus` leaves the keyboard where it was | `DiffPanePresenterAutomationPeer`; test `PanePeerFocusTests.SetFocus_on_a_panes_peer_puts_the_keyboard_in_its_text_area_and_the_peer_says_so` |

## Height priming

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

## Padding geometry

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

## Theming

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
- `IsReadOnly` defaults to true through a local value in the presenter's constructor, because
  `TextEditor.OnIsReadOnlyChanged` applies the flag to the text area only when the property
  changes.
- `WordWrap` is forced off in `DiffPanePresenter.OnPropertyChanged`.

## The composite

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| `DiffPanePresenter.RenderFault` is raised after the render pass, via the dispatcher | "Visual was invalidated during the render pass" from a listener | `DiffPanePresenter.ReportFault` |
| The pane menu is raised from `ContextRequested`, **not** a `ContextMenu` in a template: the keyboard raises the same event with no position, which resolves to the caret. A right-click **never moves the caret**, and the event is marked handled only when a menu actually opened | Shift+F10 opens a menu built for the wrong place; a right-click discards the selection the menu offers to copy; a `ContextMenu` a host set on the view is eaten in silence | `DiffPanePresenter.OnContextRequested`, `ContextAt`; tests `PaneContextMenuTests.A_right_click_leaves_the_caret_and_the_selection_where_they_were`, `The_keyboard_asks_at_the_caret`, `A_request_the_pane_answers_with_nothing_still_reaches_an_ancestor_menu` |
| `DiffPanePresenter.SelectedLines` takes whole lines at both ends, and a selection whose end sits on the very start of a line stops at the line above | A three-line drag copies four | `DiffPanePresenter.SelectedLines`; test `CopySelectionTests.A_selection_reaching_the_next_line_s_first_column_stops_above_it` |
| The number margin is invalidated from `TextArea.SelectionChanged`, so the selection arrow appears and goes with the selection rather than at the next unrelated redraw | An arrow that lags the selection, which looks like a race and is not | `DiffPanePresenter.OnSelectionChanged` → `DiffLineNumberMargin.OnSelectionChanged`; test `CopySelectionTests.Clearing_the_selection_takes_the_arrow_with_it` — and §5 on why the assertion is the notice, not the frame |
| `SearchMatchRenderer` is added to the text view **before** `DiffSelectionRenderer`; both draw on `KnownLayer.Selection`, in list order | The selection vanishes under the match highlight, or matches fall under the row fills | `DiffPanePresenter` constructor; test `FindTests.Match_highlights_sit_above_the_row_fill_and_below_the_selection` |
| A grammar that will not install turns the pane back to plain text, reports one fault naming the language, and is retried only when `SyntaxFileName` or `UseSyntaxHighlighting` changes — never by a rebuild, which would repeat the same failure | The control flickers between `Ready` and `Degraded` on every option change, or a broken grammar is never retried after the file changes | `DiffPanePresenter.DisableSyntax`, `UpdateSyntax`; test `SyntaxTests.A_grammar_that_will_not_install_degrades_the_control_names_it_and_leaves_the_diff_highlighting` |
| A pane gesture is read at the **press** and written at the release. The press takes the surface it landed on, and the selection and the caret as it finds them: the text area captures the pointer on a press it takes — a click in the change-marker column among them — and every event after that names the text area as its source. The release writes a selection only when the gesture made or changed it, and a click that moved no caret at the line under the pointer | A click in a margin written as a click in the text; a click on a copy arrow or a fold's placeholder — each takes the press — written as the selection it found, or at a caret it never moved | `DiffPanePresenter.OnPointerPressedForLog`, `DiffPanePresenter.OnPointerReleasedForLog`, `DiffPanePresenter.RegionOf`, `DiffPanePresenter.SpanOf`; tests `InteractionLogTests.A_click_says_which_surface_of_the_pane_it_landed_on`, `InteractionLogTests.A_click_that_leaves_a_selection_as_it_was_is_written_as_the_click`, `InteractionLogTests.A_right_click_is_written_where_the_pointer_was_because_it_leaves_the_caret`, `InteractionLogTests.A_click_on_a_fold_placeholder_is_written_at_its_line_after_the_fold_it_opened` |
| **Which surface a menu is about comes from the event's source, not from the pointer's x** — and by identity against the pane's own two margins, not by type. A margin the library did not draw is left alone rather than answered with the text's menu | A menu for the wrong gutter at a boundary pixel, which is plan 00008's 8-px header again; or a host's own margin answered with verbs that are not its | `DiffPanePresenter.OnContextRequested`; tests `PaneContextMenuTests.Each_gutter_reports_its_own_region_and_the_text_still_reports_text`, `A_margin_the_library_did_not_draw_is_left_alone`. Matching by type is a trap here as well: `DiffPanePresenter` exposes a property named `ChangeMarkerMargin`, which takes the type's place wherever a pattern is the type's name alone — `is not ChangeMarkerMargin`, `ChangeMarkerMargin or …`, `ChangeMarkerMargin and …`, `is (ChangeMarkerMargin)`, a switch arm or a `case` label — and fails as **CS0150, "a constant value is expected"**, which names neither the property nor the shadowing. A plain `is ChangeMarkerMargin`, a declaration such as `is ChangeMarkerMargin m` or `ChangeMarkerMargin m =>`, a property pattern such as `is ChangeMarkerMargin { }`, and any form naming `global::Bennewitz.Ninja.DiffView.ChangeMarkerMargin` compile. Measured at SDK `11.0.101` in an instance member; in a static one the same forms fail as CS0120 instead |
| **A collapse leaves the extent stale until something asks for a measure.** `DocumentHeight` answers at once, and the published `ExtentHeight` only at the next measure pass, which a collapse does not ask for. Measured at AvaloniaEdit `12.0.0`: ten lines collapsed with nothing after them left `ExtentHeight` where it was through a layout pass, and a `Redraw()` alone, which ends in `InvalidateMeasure()`, or an `InvalidateMeasure()` alone moved it by all ten. `SetCollapsedLines` calls both, and `FoldingTests` pass with either one alone | An extent assertion passing against a number that never moved, which is how two of the folding spike's own assertions passed before it was found | `DiffPanePresenter.SetCollapsedLines`; tests `FoldingTests`, and `FoldingSpikeTests.Settle`, which takes the same two steps |
