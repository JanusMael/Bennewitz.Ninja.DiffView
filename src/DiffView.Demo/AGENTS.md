# AGENTS.md — `src/DiffView.Demo/`

The demo, a host like any other. Each heading below names the section of the root `AGENTS.md` its rules came from,
whose number the plans cite.

## Looking at the running app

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
- **The demo's flags** are `--theme`, `--variant`, `--left`, `--right`, `--unified`, `--viewer`,
  `--edit left|right|both`, `--palette colour-blind|default`, `--culture` and `--log-level`. `--edit`
  and `--palette` each set the same menu item the View menu does, so a flag and the menu cannot
  disagree. `--palette` exists because the capture half drives nothing, so without it the
  colour-blind palette — the one palette whose purpose is that some readers cannot use the other —
  was reachable only by clicking through a menu.

### Driving a locale

`--culture <name>` sets `DiffViewLocalization.Culture` before the first window, which moves the
library's text without touching the operating system. The demo's own chrome stays English on purpose,
so a frame shows exactly the surface under judgement — and the status strip names the culture, which
is how you confirm the flag took rather than assuming it.
