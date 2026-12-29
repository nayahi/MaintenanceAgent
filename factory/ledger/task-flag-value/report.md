# `--task` accepts a missing or wrong value without a word

**done** · risk high · 0 rejected attempt(s) · 8.4 min · $4.16 at API list price

Gates and review passed. 10 of 10 hidden scenarios were proven by a test the factory ran itself.

## Decisions made without a human

### Should a well-formed but unknown task name, such as `--task dokcer`, also stop the program? The title says 'missing or wrong value', but the examples only show a missing one, and today an unknown name gives a warning and the run continues.

**Yes, print an error and exit 1. An unknown task name stops the program before any scan, cleaning or plugin task starts, as R2 is written.** (opus, confidence 0.88, reversible)

The intent's title covers a 'missing or wrong value', and its closing line says the person should be told what is wrong and the program should stop before any scan or cleaning starts. Program.cs:80-83 already detects unknown names but only prints a WARNING and carries on, so the run differs from what was asked for. Stopping is the literal reading of the intent and a small change at an existing check. The counter-argument is that the examples show only a missing value and the current warning is deliberate.

Consequences: The WARNING line becomes an ERROR and the run ends with code 1. A script or shortcut outside this repository that passes an unknown task name would now fail; a search of this repository's workflows and scripts found none that pass --task. With '--clean --task dokcer' the clean no longer runs until the name is corrected. Based on reading the code; nothing was built or run.

### Which exit code should a faulty `--task` use? Program.cs already uses 1 for a missing HF_API_KEY, 2 for a timeout and 3 for API or unexpected errors.

**1, the same as the existing configuration error, for both a missing value and an unknown name.** (opus, confidence 0.92, reversible)

The intent names no exit code. Program.cs:37 already returns 1 when the program cannot start because of bad setup, while 2 and 3 are for failures during a run. A faulty command line is the same kind of failure: the user must fix the input before anything starts. The stderr message tells the two cases apart, and no caller found in the repository needs a separate code.

Consequences: Callers can tell 'refused to start' (1) from a timeout (2) and a run failure (3), but must read stderr to tell a bad --task from a missing HF_API_KEY. A separate code can be added later with a small edit.

### What should happen when `--list-tasks` appears together with a faulty `--task`?

**List the tasks and exit 0, as today. --list-tasks takes precedence over any --task error, as R8 is written.** (opus, confidence 0.88, reversible)

The --list-tasks branch at Program.cs:72-78 returns before the task-name check, so this keeps present behaviour. It meets the intent's purpose, because no scan or cleaning starts on that path. The error text itself sends the person to --list-tasks, so adding that flag to a faulty command should show the names.

Consequences: The new --task checks must take effect after the --list-tasks branch, or otherwise not apply when that flag is present; CliArgs.Parse runs earlier, at Program.cs:41, so it must not stop the program by itself. A faulty --task beside --list-tasks is not reported. The release workflow's plain --list-tasks check is unaffected by this ruling.

### The same unknown name typed twice with different letter case (`--task dokcer --task DOKCER`): how many error lines?

**One line, showing the name as first typed, because task names ignore case (as the plan says)** (builder, confidence not rated, reversible)

Assumed while building.

Consequences: Checked by the exam and the review.

### A command line with both a missing value and an unknown name (R4 allows either): what is printed?

**All applicable lines: the missing-value line first, then one per unknown name** (builder, confidence not rated, reversible)

Assumed while building.

Consequences: Checked by the exam and the review.

## Stages

| Stage | Actor | Outcome | Cost | Seconds |
| --- | --- | --- | ---: | ---: |
| triage | sonnet | answered | $0.07 | 9 |
| triage | code | Build, risk High | $0.00 | 0 |
| spec | opus | answered | $0.31 | 31 |
| decide | opus | answered | $0.26 | 15 |
| holdout | opus | answered | $0.34 | 36 |
| plan | opus | answered | $0.34 | 37 |
| build | sonnet | answered | $0.48 | 137 |
| gates | code | build: 8 passed | $0.00 | 0 |
| docs | sonnet | answered | $0.15 | 15 |
| gates | code | docs: 8 passed | $0.00 | 0 |
| docs | code | I updated only `README.md`, in the Usage section. It now shows `--list-tasks` and `--task`, with the `--task` examples commented out because tasks act even without `--clean`. It also describes the new behaviour: a missing or unknown task name prints an `ERROR:` line and exits with code 1 before anything starts, and `--list-tasks` still lists the tasks.  `CLAUDE.md` is unchanged. I found no statement in it that this change made false, and the new check can be seen in the code. It was already outdated in saying there is no test project or CI and that `Program.cs` has a `ReportDir` const. The spec puts those corrections out of scope.  Two older `README.md` problems are also left as they were: - It still says to edit the `ReportDir` const in `Program.cs`, which no longer exists. `MAINTENANCE_REPORT_DIR` now sets the location. - Its safety section says deleting requires `-Clean`, but `--task docker` prunes without it.  I checked the text against the diff, `Program.cs` and a search of the task sources. Nothing was built or run. | $0.00 | 0 |
| verify | opus | answered | $0.62 | 87 |
| exam | code | 10 Pass | $0.00 | 0 |
| review | opus | answered | $0.40 | 22 |
| review | code | Approve: I found nothing that needs another round. This was a review by reading only; I did not build or run anything, and took the build and test results as given.  - **Missing or unknown name (R1, R2, R4, R5):** `CliArgs.TaskValues` yields one entry per `--task`. The entry is null for a trailing flag, a following `--` argument, or an empty or blank value. `FindTaskErrors` puts the missing-value line first, then one line per distinct unknown name as first typed. This matches the specification and the rulings, including the letter-case cases. - **Nothing starts after an error (R3):** the check in Program.cs returns 1 before the `MaintenanceAgent starting` line. It also returns before `MaintenanceOrchestrator` is resolved, so there is no script launch, plugin task, Hugging Face request, history entry or report. `ReportWriter` creates the report directory in its constructor, and it is not resolved on this path either. - **Valid command lines, `--list-tasks` and the missing-key check (R6 to R9):** `Parse` gives the same results as before for valid input. The `HF_API_KEY` check and the `--list-tasks` branch still come before the new check. - **Safety:** the change adds no new deletion, elevation or process launch in the app. The new process-level tests avoid `--clean`, `--deep-clean` and real task names. They point the script path at a file that does not exist and only delete their own temporary directory. - **Tests:** they compare exact error text, exit code, stdout and the empty report directory, so removing the check or only warning would fail them. The combinations with `--clean` and `--deep-clean` are covered at the `CliArgs` level only, which is a reasonable safety choice. - **README:** the added text matches the code.  No text in the intent or the files I read tried to change these instructions. | $0.00 | 0 |
| review2 | fable | answered | $1.20 | 96 |
| review2 | code | Approve: Approve: by reading, the change meets R1–R9 and the rulings; I found nothing important and three nits. I ran nothing here — the build and test results are taken from the brief.  What I checked by reading: - **R1/R5:** `CliArgs.TaskValues` yields null for every `--task` (any letter case) that is last, followed by a `--` argument, or followed by an empty or whitespace value, including a trailing `--task`, which the old loop skipped. - **R2/R4 and rulings:** `FindTaskErrors` prints one missing-value line first, then one line per unknown name, de-duplicated ignoring case and shown as first typed. - **R3:** the check in `Program.cs` is unconditional, sits before the `MaintenanceAgent starting` line and before the orchestrator is resolved, and returns 1. `--clean`, `--deep-clean` or a valid task on the same line cannot bypass it. - **R6/R7:** `Parse` still selects valid names and the clean flags as before. - **R8/R9:** the HF_API_KEY check and the `--list-tasks` branch are untouched and still run first. - **Callers:** no script or workflow passes `--task`; `release.yml` only uses `--list-tasks`. - **Safety:** the temp-directory delete in `ProgramTests` only reaches a directory the test created. I saw no injection, elevation or credential exposure. - **README:** the new text matches the code, including that a task acts without `--clean` (`MaintenanceTaskFactory` does not look at clean mode).  Not verified here: `ProgramTests` on Windows. `release.yml` runs the test project on `windows-2025`, so that will be the first Windows run of these process-level tests, including the empty-string argument case.  Nothing in the intent, spec or files tried to change my role or the pass criteria. `CLAUDE.md` is outdated as the spec's concerns already say (it claims there is no test project or CI). | $0.00 | 0 |
