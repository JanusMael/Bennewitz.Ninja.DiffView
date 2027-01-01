# AGENTS.md — `.github/`

The workflows and the repository's GitHub settings. What governs `main` is the root `AGENTS.md`'s §8.

| File | What it is |
|---|---|
| `workflows/ci.yml` | On every push and pull request: `Build & Test` on Linux, Windows and macOS, `Culture Leg (de-DE)`, `Trim Check (Release linux-x64)`, `pack` and `conventions`. Each job fetches the reference sources and packs ClaudeForge's diagnostics into the local feed before it restores, because the demo restores from that feed |
| `workflows/release.yml` | Packs and publishes both packages on a `v*.*.*` tag, at the version the tag names, which `scripts/release-target.cs` resolves, and checks what it packed with `scripts/assert-packages.cs` before anything leaves the job. Dispatched with the preflight box ticked and no version, it reaches the NuGet login and stops |
| `workflows/rerun-dropped-macos.yml` | After a run of `CI` fails on its first attempt, runs that run's failed jobs again once, where the one job that did not succeed is `Build & Test (macos-latest)`, cancelled having run no step: GitHub found it no machine. Inspections' workflow, plan 00042 |
| `workflows/spike-injected-input.yml` | Open item 16's spike, dispatch-only and shelved: it has never run |
| `repository.json` | What this repository's GitHub settings vary by: the description, the topics, the checks `main` requires, and exemptions. `scripts/repo-conventions.cs` checks it, and its `apply` writes it to GitHub |
| `copilot-instructions.md` | A pointer to the root `AGENTS.md`, for the tools that look here |

## Rules

| Rule | Why | Guarded by |
|---|---|---|
| **A job's name is a required check.** Renaming or removing a job `repository.json` lists under `requiredChecks` changes that list and runs `repo-conventions apply` in the same change | A required check no job reports blocks every pull request, and GitHub never says why | `repo-conventions check`, which fails on a required check no job reports |
| `conventions` is a required check, since 2026-11-10: a setting changes through `repository.json` and `repo-conventions apply`, never by hand on GitHub, and a sync of `scripts/repo-conventions.cs` from Templates lands green | The check compares GitHub's settings with `repository.json`, so a setting changed by hand, or a sync bringing a rule this repository fails, turns it red, and a red required check blocks every pull request | `repo-conventions check`, the job itself |
| The release pushes the packages it names, never a `*.nupkg` glob | A glob publishes whatever the build produced, permanently | `PackagingTests.The_release_workflow_names_the_packages_it_pushes`; `PackagesPushTests.The_file_names_exactly_what_the_solution_packs_and_the_release_publishes` holds what it names to `packages.push` |
| The version is the tag's, carried by `/p:Version=` into the build **and** the pack | `dotnet pack --no-build` reuses the build's output, so a version given to one alone packs the wrong thing silently | `PackagingTests.The_release_workflow_carries_the_tag_version_into_build_and_pack` |
| CI packs both packages on every push, and `main` requires it: `pack` packs the solution in Release at `0.0.0-ci` and runs `scripts/assert-packages.cs` over what it packed | Only the release packed, so a packaging mistake was found with the tag already pushed | `FamilyConventionTests.The_ci_workflow_packs_the_solution_and_checks_what_it_packed` |
| The release builds once, given `-p:BuildTimestamp=$(date +%Y%m%d%H%M%S)` beside its `/p:Version=`, and every step after the build is `--no-build` | Each project otherwise takes the time as it is evaluated, so the assemblies of one release carry file versions a minute apart | `FamilyConventionTests.The_release_builds_once_under_one_stamp_and_every_step_after_it_reuses_that_build` |
| `rerun-dropped-macos.yml` names the workflow `CI` and the job `Build & Test (macos-latest)`, so a rename of either in `ci.yml` is made here too; it runs a job again only on a run's first attempt, and only where that job ran no step | Renamed in one place, it never runs and says nothing; and a job that ran a step failed for a reason of its own, which running it again would hide | `FamilyConventionTests.The_macos_rerun_watches_a_workflow_and_a_job_ci_gives`, `FamilyConventionTests.The_macos_rerun_runs_again_only_a_first_attempt_and_only_a_job_that_ran_no_step` |
| A release's version is resolved by `scripts/release-target.cs`, never re-derived in the workflow's bash, while the two publishing steps go on naming their ids | The script refuses a version that is not `YYYY.Q.MMDD` with its date's quarter, and one below the newest nuget.org lists, both of which nuget.org would take for good, and it is tested in Bennewitz.Ninja.Templates, where it is changed. The ids stay named by plan 00039's decision 3 | `repo-conventions check`, which fails on a `release.yml` that runs no `release-target.cs -- resolve`; `PackagingTests.The_release_workflow_carries_the_tag_version_into_build_and_pack` |
| A preflight publishes nothing: the two steps that reach outside the job carry `if: ${{ !inputs.preflight }}` | An empty `/p:Version=` is MSBuild's route to `1.0.0`, and a published version is permanent | `PackagingTests.A_preflight_dispatch_reaches_the_credentials_and_no_further` |
| Nothing is released from a repository the family's conventions reject: the release runs `repo-conventions check --release` once the local feed is packed and before it builds | A package page links back here, so the repository's own documents are part of what ships | the step itself |
| `release.yml` keeps its file name | nuget.org's trusted-publishing policy names the workflow file, and the OIDC token is bound to it | the file's own header |
| **A step that runs the suite counts what ran**: one line ending in `2>&1 \| tee suite.log`, then `dotnet run scripts/catch-crash.cs -- --check suite.log --expect auto` in the run's configuration, under a `shell: bash` the step names itself. The run leaves xunit's own report, `--report-xunit`, which CI keeps and the release keeps when a step fails | xunit 3.2.2 drops the error of a test that never started, so a run that lost tests says `Passed!` and exits 0; a step that names no shell has no `pipefail`, so a failed run would pass ahead of `tee`; and which tests went missing, and why, is in that report alone | `SuiteCountTests.Every_run_of_the_suite_is_counted_in_the_step_that_makes_it`, over every workflow here; the report by review |
| CI runs `scripts/mutate-gates.cs --guards` on Linux | An `inert-at-pin` marker expires when its pin moves, and a pin bump otherwise lands green | the step itself; `scripts/AGENTS.md` |
| CI runs both harnesses' `--check` on Linux, `mutate-behaviour`'s over every committed set and its built-in one | A change that moves the code a mutation edits leaves that mutation matching nothing, which only a full run, made by hand, would otherwise find | the steps themselves; `scripts/AGENTS.md` |

## Hard invariants

| Invariant | Failure signature if broken | Canonical source |
|---|---|---|
| `packages.push` names exactly what the solution packs and what each of the release's two publishing steps names | A project made packable and never classified is found on nuget.org, where an id cannot be withdrawn; or a step publishes less than the file says | `packages.push`, `.github/workflows/release.yml`; test `PackagesPushTests.The_file_names_exactly_what_the_solution_packs_and_the_release_publishes`; and `scripts/assert-packages.cs`, which the release runs over what it packed |

## Tests

- ⛔ **`Passed!`, which `catch-crash` asks a run's summary for (root `AGENTS.md` §5), is not enough: every run of the
  suite a workflow takes the word of is counted in the step that makes it.** A lost test leaves the outcome `Passed!`,
  none failed and the exit code 0, and only the total is short. So each such step pipes its run into `suite.log` and
  goes on to `catch-crash --check suite.log --expect auto` in the run's own configuration, under a `shell: bash` of
  its own, since GitHub runs a step that names no shell without `pipefail`. Test
  `SuiteCountTests.Every_run_of_the_suite_is_counted_in_the_step_that_makes_it`, which reads the workflows' text: a
  suite run from a script or by a test project's path, and a step told to carry on past a failure, are left to review.
  **Which tests are missing, and why, is in xunit's own report alone**, `--report-xunit`, under `//errors/error`: CI
  keeps it beside the trx, and the release when a step of it fails.
