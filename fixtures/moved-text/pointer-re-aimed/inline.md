# AGENTS.md — the unified view, its pointer re-aimed

| Rule | Why | Guarded by |
|---|---|---|
| The unified view's pane document is the exception to the rule that padding is rendered, never inserted as lines, and the only one | An edit lands in a document that is half one file and half the other | `InlineDiffView.ComposeUnifiedText` |
