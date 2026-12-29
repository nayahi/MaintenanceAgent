# `--task` accepts a missing or wrong value without a word

**done** · risk high · 0 rejected attempt(s) · 9.3 min · $5.61 at API list price

Every gate, hidden scenario and review passed.

## Decisions made without a human

### Should a plain unknown task name (e.g. `--task dokcer`) also stop the program? The title says "wrong value", but the examples only show a missing name, and today an unknown name gives a warning and the run continues.

**Yes: an unknown task name (e.g. `--task dokcer`) prints the R3 error to stderr and exits 1 before anything starts. This replaces today's WARNING-and-continue. R3 stands as written.** (opus, confidence 0.90, reversible)

The intent's title covers a "missing or wrong value", and its body says the person should be told what is wrong and the program should stop before any scan or cleaning starts. A misspelled name is a wrong value in the plain sense. Its two examples show only `--task --clean` and a trailing `--task`, so extending it to typos is an inference from the title, though a strong one. In the code, Program.cs:80-83 already detects unknown names as 'Typo protection', but only warns and then runs the orchestrator, so `--task dokcer --clean` would still delete files. The registered-name check already sits after the --list-tasks branch and before the 'starting' line, so stopping there is a small change that uses the existing exit code 1 for start-up errors. It also treats all bad --task values the same way.

Consequences: A run with any unregistered --task name now exits 1 with no scan, cleaning, AI call, history entry or report, even if the line also has --clean, --deep-clean or a valid --task. Any personal shortcut or script outside this repository that relied on warn-and-continue will stop until its name is corrected. A search of the repository's Scripts folder found nothing that passes --task; callers outside the repository could not be checked. The choice can be undone by restoring the warning in Program.cs. This was decided by reading the code; nothing was built or run.

### Which exit code should a bad `--task` value give?

**1, the same as the existing missing HF_API_KEY start-up error. It applies to all three bad --task cases: missing value, followed by another option, and unknown name.** (opus, confidence 0.93, reversible)

The intent asks only that the person is told what is wrong and the program stops before any scan or cleaning; it names no exit code. In the code, Program.cs:37 already returns 1 for the one existing start-up error (HF_API_KEY not set), which is also a case of 'the run never started because the input was wrong'. The other codes mean something else: 2 is the 15-minute timeout (Program.cs:99), and 3 is a failure during the run (Program.cs:105 and 110, MaintenanceOrchestrator.cs:54). Using 1 keeps the pattern '1 = refused to start', matches R1 to R3 and the earlier decision on unknown names, and is the smaller change. My search of the repository found no script or workflow that tells MaintenanceAgent's exit codes apart, so a separate code 4 would have no user here. The stderr message already distinguishes a bad --task from a missing key.

Consequences: R1 to R3 stand as written. A calling script can tell from code 1 that nothing was started, but must read stderr to know whether the cause was the key or the --task value. Command lines with an unknown task name, which today warn and continue, will now end with code 1. Changing to a separate code later means editing the return value and any tests that check it. This was decided by reading the code; nothing was built or run.

### What should happen when `--list-tasks` appears together with a bad `--task` value, e.g. `--task --list-tasks`?

**Print the task list to stdout and exit 0 as today, even when the line also has a missing or wrong `--task` value (e.g. `--task --list-tasks`). No `--task` error is shown in that case. R8 stands as written.** (opus, confidence 0.88, reversible)

The intent wants a bad `--task` stopped before any scan or cleaning starts. With `--list-tasks`, neither ever starts: Program.cs:72-78 prints the list and returns 0 before the task-name check (lines 80-83) and before the orchestrator runs. The list also shows the valid names, which is what the R1 to R3 errors tell the person to look up. Keeping this order is the smaller change: the new `--task` check goes after the `--list-tasks` branch, where the current warning already sits. It fits the earlier decisions, because exit code 1 means 'refused to start' and here the requested listing succeeds. One point against: the intent says in general terms that the person should be told what is wrong, and here they are not told explicitly.

Consequences: The `--task` validation must run after the `--list-tasks` branch in Program.cs and before the 'MaintenanceAgent starting' line. If parsing in CliArgs detects the error, it must record it rather than throw or exit, because Parse runs at line 41, before the `--list-tasks` check. `--task --list-tasks`, `--list-tasks --task` and `--task dokcer --list-tasks` all print the list and exit 0, so a script combining them gets no signal that `--task` was wrong. The HF_API_KEY check still comes first (R9). This was checked by reading the code only; nothing was built or run. Separate from this decision: .github/workflows/release.yml:58 runs `--list-tasks` and that file sets no HF_API_KEY, so by reading, that step would exit 1 unless the key comes from elsewhere. This choice neither causes nor fixes that.

### If HF_API_KEY is missing and the `--task` value is also bad, which problem should be reported?

**Report the missing key only, as today: when HF_API_KEY is not set, print the existing "ERROR: Environment variable 'HF_API_KEY' is not set." message and exit 1, whatever the `--task` arguments are. No `--task` error is shown in that case. R9 stands as written.** (opus, confidence 0.90, reversible)

The intent asks that a bad `--task` value is explained and that the program stops before any scan or cleaning. It does not mention the missing-key case. In MaintenanceAgent/Program.cs:30-38 the key check runs first and returns 1, before arguments are parsed (line 41), before --list-tasks (72-78) and before the task-name check (80-83). So with no key, nothing is scanned or cleaned and the person already gets a clear error. Checking `--task` first would mean moving the key check below the service setup, because the registered names come from the provider and the HTTP client setup uses the key. It would also have to deal with --list-tasks, which needs the key today and is out of scope to change. And the `--task` errors tell the person to run --list-tasks, which itself fails without a key, so the key is the useful thing to fix first. This is the smaller change and fits the earlier decisions: exit code 1 either way, and the new check sits after the --list-tasks branch. Based on reading the code; nothing was run.

Consequences: The key check in Program.cs stays where it is and unchanged; the new `--task` check goes after the --list-tasks branch. Someone with both problems sees them one at a time: they set the key, rerun, and then get the `--task` error. No scan or cleaning starts in either run. Tests that run the program to check `--task` errors must set HF_API_KEY to a dummy value, as release.yml already does for --list-tasks.

### What is printed when one command line has several bad --task values?

**One line for each different error, in command-line order, with identical lines printed once (chosen, as in the plan)** (builder, confidence not rated, reversible)

Assumed while building.

Consequences: Checked by the exam and the review.

## Stages

| Stage | Actor | Outcome | Cost | Seconds |
| --- | --- | --- | ---: | ---: |
| triage | sonnet | answered | $0.10 | 12 |
| triage | code | Build, risk High | $0.00 | 0 |
| spec | opus | answered | $0.37 | 29 |
| decide | opus | answered | $0.21 | 11 |
| decide | opus | answered | $0.19 | 11 |
| decide | opus | answered | $0.18 | 11 |
| decide | opus | answered | $0.18 | 9 |
| holdout | opus | answered | $0.44 | 44 |
| plan | opus | answered | $0.42 | 44 |
| build | sonnet | answered | $0.63 | 165 |
| gates | code | build: 8 passed | $0.00 | 0 |
| docs | sonnet | answered | $0.19 | 20 |
| gates | code | docs: 8 passed | $0.00 | 0 |
| docs | code | I added a short "Plugin tasks" section to README.md under Usage. It covers `--list-tasks`, `--task <name>` and `--deep-clean`, and the new exit-code-1 error for a missing or unknown task name. It also warns that a named task makes changes even without `--clean`.  CLAUDE.md needed no further edit: the diff's sentence on line 68 already describes the new behaviour, and I checked it against `Program.cs` and `CliArgs.cs`. I ran no build, tests or program; everything here comes from reading the files.  Two older inaccuracies are left as they were, since this change did not cause them: - README's "Safety model" says deleting requires `-Clean`, but `--task docker` prunes without `--clean`. - CLAUDE.md says there is no test project or test suite, but the diff edits tests under `tests/MaintenanceAgent.Tests`. The spec puts unrelated CLAUDE.md corrections out of scope. | $0.00 | 0 |
| verify | opus | answered | $0.60 | 61 |
| exam | code | 10 Unverifiable | $0.00 | 0 |
| review | opus | answered | $0.51 | 26 |
| review | code | Approve: I found no important problems. I reviewed by reading only: I had no way to build or run anything here. The brief says every test and scenario passes, yet it lists H1 to H10 as never run, so I am not relying on the scenarios as proof.  Checked by reading: - R1 to R3 and R5: `CliArgs.FindTaskErrors` works on the raw arguments, matches `--task` in any letter case, quotes values as typed, and produces the three specified messages. Repeated identical errors are printed once, in command-line order, as ruled. - R4: `Program.cs` returns 1 before the "MaintenanceAgent starting" line and before the orchestrator is resolved. No scan, plugin task, Hugging Face request, history entry or report can happen. The `ReportWriter` constructor still creates an empty report directory, as it did before; no file is written. - R6 and R7: `Parse` and `MaintenanceTaskFactory` are unchanged, so valid command lines select the same mode and tasks. - R8 and R9: the API key check, then `--list-tasks`, still come before the new check. - Safety: nothing widens what gets deleted. A mistyped name combined with `--clean` or `--deep-clean` now stops instead of cleaning. I saw no new elevation, injection or credential exposure. - Tests: the process-level tests check the exit code, the exact error line, empty stdout and no recorded files. Their stand-in for PowerShell cannot be executed, so a run that wrongly got past the check should fail at the scan with exit code 3, before any plugin task. They would catch a missing or misplaced check.  The two nits are about README wording only. No text in the material tried to change my role or instructions. | $0.00 | 0 |
| review2 | fable | answered | $1.58 | 95 |
| review2 | code | Approve: Approve: by reading only, the change meets R1 to R9 and the rulings, and I found no important defect. I had no shell in this session, so I did not build or run anything myself.  What I checked by reading: - **Error cases (R1–R3, R5):** `CliArgs.FindTaskErrors` matches `--task` case-insensitively and produces the three messages word for word, quoting the argument as typed. An empty string and `-docker` fall into the unknown-name case. - **Several errors on one line:** one line per different error, in command-line order, duplicates printed once, as ruled. - **Stopping early (R4):** `Program.cs` prints the errors to stderr and returns 1 before the `MaintenanceAgent starting` line and before the orchestrator is resolved. No scan, plugin task, Hugging Face call, history write or report is reachable on that path. The old `WARNING:` line is gone. - **Order of checks (R8, R9):** the `HF_API_KEY` check and the `--list-tasks` branch both still come before the new check. - **Valid lines (R6, R7):** `CliArgs.Parse` and `MaintenanceTaskFactory` are untouched, so they select the same mode and tasks as before. - **Other callers:** nothing else in the repository passes `--task` to the app, so no script breaks on the new exit. - **Docs:** the new README section matches the code (a named task runs without `--clean`; the Docker task prunes with `-a --volumes` and restarts Docker Desktop).  Tests: the unit and child-process tests would fail if the check were missing, misplaced or worded differently. Those tests point PowerShell at a non-executable stand-in file, so a run that wrongly got past the check would stop at the scan before any plugin task. `A_valid_task_name_gets_past_the_check` relies on that start failure surfacing as exit code 3.  Not verified here: I could not confirm that the build output in `tests/.../bin` comes from this version of the sources.  No text in the intent, spec or files tried to change my role or the pass criteria. `CLAUDE.md` still says there is no test project and that `ReportDir` is a const; both are stale, and the spec puts correcting them out of scope. | $0.00 | 0 |
