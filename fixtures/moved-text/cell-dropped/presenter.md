# AGENTS.md — the presenter, a cell short

The unified view's text is composed by `InlineDiffView.ComposeUnifiedText`, which this file names here and not in
its table.

| Rule | Why | Guarded by |
|---|---|---|
| The editor's document is the source text; padding is rendered, never inserted as lines | Offsets between the model and the editor drift | `PaddingElement` has `documentLength` 0 |
| The unified view's pane document is the exception to the rule above, and the only one | An edit lands in a document that is half one file and half the other | |
