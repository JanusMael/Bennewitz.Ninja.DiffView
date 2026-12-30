# Lessons

What DiffView learned that no rule here rests on: how a thing was found, a measurement, a trap of a tool. Each is a
`### ` entry under a `## ` for its subject, so `grep -n '^### ' docs/lessons.md` lists them. A section *Waiting for
the harness traps* holds a trap of the family's harnesses until Templates' plan 00017 installs the family's list,
under the file of that list it would go to, so that each such section leaves whole.

## Waiting for the harness traps: `machines.md`

### `MSB4236` part-way through a run is the SDK being serviced

- ⚠ **`MSB4236`, *The SDK 'Microsoft.NET.Sdk' specified could not be found*, part-way through a run is the .NET SDK
  being serviced under it, not a verdict.** On a Patch Tuesday Microsoft Update replaced SDK `10.0.403` by
  `10.0.404` while `mutate-behaviour --parallel 4` ran: every build started during the swap failed in a fraction of
  a second, which read as mutations not as declared and as shards that left no result, and builds started after it
  worked again. The installer's events in the Application log say when; run again what the window reached.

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

## Waiting for the harness traps: `speed.md`

### What a mutation's build pays for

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

## Waiting for the harness traps: `claude-code.md`

### Whether a session can use SSH depends on the session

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

Exit 1 with *"successfully authenticated"* is a working SSH; a timeout is not.

## Waiting for the harness traps: `shells.md`

### A pipeline's exit status is its last stage's

**`cmd | head -n; echo $?` reports `head`'s exit code, not `cmd`'s.** This produced a confidently wrong conclusion
while ClaudeForge PR #44 was being landed: an `ssh` probe that had actually failed was read as having succeeded,
because `head` exits 0 regardless. Capture the status without a pipe, or read `${PIPESTATUS[0]}`. The same trap
applies to any pipeline whose last stage always succeeds.
