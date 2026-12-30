# AGENTS.md — `src/DiffView.Avalonia/Themes/`

The control themes, the two palettes and the contrast pairs they are scored by. Each heading below names the section
of the root `AGENTS.md` its rules came from, whose number the plans cite.

## Hard invariants

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| The text area's margin host, an `ItemsControl` in `Themes/DiffPanePresenter.axaml`, is `AutomationProperties.AccessibilityView="Raw"`, so a margin's parent in the control view is its pane | Both margins sit under an unnamed `List` in every pane, which is what a harness walking the tree reports as their parent | `Themes/DiffPanePresenter.axaml`; test `AccessibilityCoverageTests.Every_control_of_ours_on_screen_is_a_control_element_of_its_type` |

## Theming

- `InlineDiffView`'s template is the editor's with one pane and no connector or map, and
  `DiffViewer`'s is the editor's without the find bar's row. The three view themes were written as
  copies of one another, so a pseudo-class one of them styles, all three style — test
  `ControlThemeTests.Every_pseudo_class_one_view_theme_styles_every_view_theme_styles`, which asks
  agreement and not coverage: most of the pseudo-classes the views publish are styled by none.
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
