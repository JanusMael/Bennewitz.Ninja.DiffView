# AGENTS.md — the presenter, without the unified view

| Rule | Why | Guarded by |
|---|---|---|
| The editor's document is the source text; padding is rendered, never inserted as lines | Offsets between the model and the editor drift | `PaddingElement` has `documentLength` 0 |
