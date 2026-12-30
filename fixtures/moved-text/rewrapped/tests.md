# AGENTS.md — the tests, wrapped otherwise

- ⛔ **A build is awaited, never pumped for.** One layout pass lands a build only
  when the thread pool finished first: green on a fast desk,
  red on a slower runner.
- ⛔ **`Passed!` is not enough either: every run of the suite is counted in the step that makes it.**
  A lost test leaves the outcome `Passed!` and the total short.
