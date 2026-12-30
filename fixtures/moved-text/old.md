# AGENTS.md — a root to split

> A root written as one file, for `MovedTextTests` to move into several.

## 1. Hard invariants

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| The editor's document is the source text; padding is rendered, never inserted as lines | Offsets between the model and the editor drift | `PaddingElement` has `documentLength` 0 |
| The unified view's pane document is the exception to the rule above, and the only one | An edit lands in a document that is half one file and half the other | `InlineDiffView.ComposeUnifiedText` |

## 5. Tests

- ⛔ **A build is awaited, never pumped for.** One layout pass lands a build only when the thread pool
  finished first: green on a fast desk, red on a slower runner.
- ⛔ **`Passed!` is not enough either: every run of the suite is counted in the step that makes it.** A lost
  test leaves the outcome `Passed!` and the total short.

## 9. Looking at the running app

The driver reads the tree before it acts on anything. A tooltip can be driven here, whatever this file said
until the trials, and the headless tests stay the evidence for its text.
