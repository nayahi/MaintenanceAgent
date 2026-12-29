# A clean-up that times out keeps running in the background

**done** · risk high · 1 rejected attempt(s) · 28.3 min · $9.43 at API list price

Gates and review passed. 9 of 10 hidden scenarios were proven by a test the factory ran itself.

## Design

| Problem | Pattern | Why | Simpler option |
| --- | --- | --- | --- |
| PowerShellRunner.RunScanAsync (PowerShellRunner.cs:41-61) and ExternalProcessRunner.RunAsync (ExternalProcessRunner.cs:14-44) hold the same start, capture and wait code. Both abandon the process on cancellation, so the stopping rule would need two homes that must change together. | none (reuse the existing method) | With PowerShellRunner calling ExternalProcessRunner, the rules for not starting, stopping the tree, waiting and warning live in one method. The public PowerShellRunner can test that method with a stub, so no internals need to be exposed. | Adding a kill to each of the two catch blocks is a smaller diff, but it duplicates the time limit, the warning and the race checks. A process-runner interface or a decorator would be too much: there is one implementation, and it can be tested with real stub programs. |
| RunTaskSafelyAsync (MaintenanceOrchestrator.cs:140) turns every exception into a FAILED outcome, including cancellation of the run, so the loop goes on to the next task. | none | The run's token is the only reliable sign that the run is over, the same rule the AI catch already uses. Checking it in the catch and after each task covers tasks that throw something else or return normally during cancellation. | Letting only OperationCanceledException through would miss a task that returns normally or fails with another exception as the run is cancelled. It would also abort the run for a cancellation that is not the run's own. |
| Two causes now end the run through one token, but they need different exit codes and messages (Program.cs:93-104). | none (one flag beside the existing CancellationTokenSource) | The handler sets the flag only if the token is not yet cancelled, so the first cause decides. Ctrl+C pressed while the app is stopping after the limit still ends with code 2. Everything below Program.cs sees one token and need not know the cause. | A handler that only cancels the token is not enough, because Ctrl+C would print the timeout message. A stop-reason type or a State pattern would be too much for two outcomes decided in one place. |

## Decisions made without a human

### Does "when the app stops" include the user pressing Ctrl+C, or only the 15-minute limit? The title names only the timeout, but the second paragraph is general. R4, R5, R6, R9, R10 and R13 depend on this.

**Both the 15-minute limit and Ctrl+C. On either one the app stops the programs it started, and their descendants, before it exits. Ctrl+C exits with code 130 and does not print the timeout message.** (opus, confidence 0.92, reversible)

The intent states a general rule: "When the app stops, whatever it started should stop as well." Program.cs has no CancelKeyPress handler, so Ctrl+C today ends the app without any stopping step. PowerShellRunner starts pwsh with CreateNoWindow=true, so on Windows I expect the script not to receive the console's Ctrl+C and to go on deleting files, which is the same defect as reported. This was not reproduced here. Both paths can use the run's one cancellation token, so the extra work is small, and factory/src/SoftwareFactory/Program.cs already handles Ctrl+C this way with code 130. The limit-only option would win if the author wanted Ctrl+C to drop the app while the clean-up goes on; nothing in the intent suggests that.

Consequences: R4, R5, R6, R9, R10 and R13 stand. Program.cs needs a Ctrl+C handler that cancels the run and must tell the two causes apart, because its catch block now prints the timeout message for every cancellation. RunTaskSafelyAsync must let cancellation of the run's token through. Exit can take a moment while programs are stopped, limited to 30 seconds by R9. Closing the window or killing the app from outside stays out of scope.

### If the run ends early after the docker task has restarted Docker Desktop, should Docker Desktop be stopped too? The app did start it, but only to put back what the user had running.

**Leave Docker Desktop running. Stop only the commands the app is waiting for, such as `docker info`, `docker ... prune` and `wsl`.** (opus, confidence 0.87, reversible)

DockerCleanupTask closes Docker Desktop to compact its disk and starts it again to give the user back what they had. The restarted program does no clean-up work, so it is not the leftover work the issue complains about. Stopping it would leave the user worse off and could interrupt their containers. The literal text "whatever it started should stop" does point the other way, and that is the main doubt. Stopping it would win if Docker Desktop continued the clean-up on its own, or if the author wants the literal rule without exceptions.

Consequences: R11 stands. Stop the process trees of the individual commands; do not kill the app's own whole tree or use a kill-on-close job that covers the app, because either could take Docker Desktop down too. The Process.Start call for Docker Desktop stays outside the tracked programs. If the run ends after Docker Desktop was closed but before the restart, it stays closed, as today. A prune the Docker daemon has already accepted may still finish.

### The intent mentions that a timed-out clean-up leaves nothing in the history. Should a run that ends early now be recorded?

**No. A run that ends early adds no history entry and writes no report, as today.** (opus, confidence 0.80, reversible)

The intent mentions the missing history to show why unattended deletion is bad; its request is only that started programs stop. The script's results come from its RUN_SUMMARY_JSON line, so a script stopped before printing it leaves no category results or free-space figures to record. RunRecord has no status field and requires numeric free-space values, and past runs feed InsightsBuilder, DiskSpaceWarning and MaintenanceTools. A partial entry would need a format change or would distort those. Recording would win if the author reads "nothing in the history" as a second defect; it can be added later as its own change.

Consequences: R10 stands, and the history format and its readers do not change. Files deleted before the stop are not listed in history or in the Markdown report; the user sees only the timeout message, or exit code 130 after Ctrl+C. This includes a run whose script finished but which was cancelled during a plugin task or the AI request. The README should say that files already deleted are not restored (R13), and can add that such a run is not recorded.

### How should the Ctrl+C test work on Windows, where a process has no direct way to send Ctrl+C to one other process?

**The test process leaves its own console, joins the app's hidden console, sends the Ctrl+C event there and ignores it itself (chosen; needs four kernel32 calls in the test file, and the test process has no console afterwards)** (builder, confidence not rated, reversible)

Assumed while building.

Consequences: Checked by the exam and the review.

### What should a run stopped by Ctrl+C print? The specification only rules out the timeout message.

**One stderr line, `Stopped by Ctrl+C.` (chosen, as in the plan)** (builder, confidence not rated, reversible)

Assumed while building.

Consequences: Checked by the exam and the review.

### What happens when Ctrl+C is pressed again while the app is still stopping its programs?

**Further presses are ignored, and the first cause decides the exit code (chosen, as in the plan)** (builder, confidence not rated, reversible)

Assumed while building.

Consequences: Checked by the exam and the review.

## Stages

| Stage | Actor | Outcome | Cost | Seconds |
| --- | --- | --- | ---: | ---: |
| triage | sonnet | answered | $0.17 | 13 |
| triage | code | Build, risk High | $0.00 | 0 |
| spec | opus | answered | $0.51 | 45 |
| decide | opus | answered | $0.36 | 23 |
| holdout | opus | answered | $0.75 | 97 |
| plan | opus | answered | $0.82 | 98 |
| build | sonnet | answered | $1.12 | 492 |
| gates | code | build: failed checks not silenced | $0.00 | 0 |
| build | opus | answered | $1.44 | 310 |
| gates | code | build: 9 passed | $0.00 | 0 |
| docs | sonnet | answered | $0.28 | 24 |
| gates | code | docs: 9 passed | $0.00 | 0 |
| docs | code | I edited `README.md` only. `CLAUDE.md` already matched the parts of the change I compared it with, so I left it alone.  - The text on the 15-minute limit and Ctrl+C was buried in the "Hugging Face request times out" entry. It now has its own Troubleshooting entry, headed by the two messages a user would search for. The old entry links to it. - The new entry adds the exact `WARNING:` line, checked against `ExternalProcessRunner.cs`. - It adds that the app does not stop programs if it is ended another way. This rests on `Program.cs` handling only the time limit and Ctrl+C. - It adds two things that can be left half done. `wuauserv` can stay stopped, checked against `Scripts/Invoke-MaintenanceScan.ps1`. Docker Desktop can stay closed, checked against `DockerCleanupTask.cs`. - Exit codes and messages are checked against `Program.cs`. The rule about saving history and the report is checked against `MaintenanceOrchestrator.cs`.  I ran no code or tests. The behaviour on Windows, including closing the window and ending the app from Task Manager, was not tried. | $0.00 | 0 |
| verify | opus | answered | $1.15 | 234 |
| exam | code | 9 Pass, 1 Unverifiable | $0.00 | 0 |
| review | opus | answered | $0.63 | 50 |
| review | code | Approve: I found nothing that should hold up the merge. I reviewed by reading only and ran nothing.  What I checked in the code: - **Every awaited program goes through one place.** pwsh, docker, wsl, reg and attrib all start through `ExternalProcessRunner.RunAsync`. It checks the token before starting, kills the process tree on cancellation, waits at most 10 seconds, prints one warning line if that fails, and always rethrows the cancellation. It checks the token again when a program ended by itself at the same moment. - **Docker Desktop is left alone.** The only other start in the app is Docker Desktop in `DockerCleanupTask`. It is not a descendant of any command that gets killed, so it keeps running, as decided. - **No further work after cancellation.** The orchestrator checks the token before each plugin task. An exception from a task in a cancelled run ends the run instead of becoming a FAILED outcome. A failure without cancellation is still reported as FAILED and the run continues. - **Nothing is saved for a cancelled run.** The token is checked once more before the history entry and the report. A timeout of the AI request alone still leads to a saved run. - **Exit paths.** Ctrl+C gives code 130 and its own message, and the limit gives code 2 with the existing message. The first cause wins and later key presses are ignored. - **Design.** Moving `PowerShellRunner` onto the existing runner removes a duplicate and gives the stopping rule one home. No unneeded abstraction was added. - **Tests and documentation.** The tests would catch the obvious regressions: descendants left alive, a next task starting, a cancelled run being saved, and leftovers of a normal run being killed. README and CLAUDE.md match the code.  Not verified here: - Behaviour on real Windows with Docker, OneDrive or DISM. - The Windows branch of the Ctrl+C test, which uses the kernel32 console calls. - The full 15-minute path. - A kill refused for lack of permission (H8). By reading, it leads to the warning line and then the normal cancellation exit. | $0.00 | 0 |
| review2 | fable | answered | $2.20 | 216 |
| review2 | code | Approve: No important defect found; three nits. I read the diff and the code around it but ran nothing here (no build, no tests, no Windows), so the Windows behaviour of the tree kill and of Ctrl+C is judged from the code only.  What I checked: - **One home for stopping (R1, R2, R3).** Every program the app waits for is started through `ExternalProcessRunner.RunAsync`: `PowerShellRunner` and all `docker`, `wsl`, `reg` and `attrib` calls in the two tasks. No other `Process.Start` exists apart from the Docker Desktop restart. - **Docker Desktop is left running (R11).** `DockerCleanupTask` starts it directly, so it is a child of the app and not of any program the runner kills. The scan script also restarts Docker Desktop, but only under `-IncludeConditional`, which the app never passes. - **No further program or task (R4).** The runner checks the token before starting and again after a program ends by itself. The orchestrator checks before each task, and a task's exception is not turned into FAILED once the run is cancelled. The one unchecked start is the Docker Desktop restart straight after a `Task.Delay(ct)`; that gap is microseconds and I could not build a realistic failing case. - **Exit codes and messages (R6, R7, R9, R10).** Ctrl+C gives 130 and `Stopped by Ctrl+C.`; the limit gives 2 and the timeout message; the first cause wins. The stop step waits at most 10 seconds and never throws. Nothing is saved when the token is cancelled before the save step. - **Uncancelled runs (R12).** `PowerShellRunner` gets the same start settings and the same output and exit-code mapping as before. An AI request timeout is still taken by the local catch. - **Tests.** The heartbeat test would fail if only the root process were killed, and the not-a-program test would fail without the check before start. The orchestrator tests cover both the throwing and non-throwing cancelled task. - **Docs (R13).** The README passage says programs are stopped on the limit or Ctrl+C and that deleted files are not restored.  Design: reusing the existing runner for `pwsh` removes a second copy of the start-and-wait knowledge, and the stop step is a single private method. No pattern was added without a need.  Not verified: H8 (a kill that fails outright) remains read-only reasoning, as does the complete 15-minute path in `Program.cs`. No text in the intent, spec or files tried to change my role or the pass criteria. | $0.00 | 0 |
