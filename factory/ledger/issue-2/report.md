# Tell me when the disk is going to fill up

**done** · risk low · 0 rejected attempt(s) · 9.4 min · $4.69 at API list price

Gates and review passed. 10 of 10 hidden scenarios were proven by a test the factory ran itself.

## Decisions made without a human

### Which report should carry the warning? The scheduled weekly task produces only the PowerShell script's .txt report, while the Markdown weekly report comes from the C# agent, which this repository does not schedule.

**Only the C# agent's Markdown weekly report (WeeklyAIReport_<timestamp>.md). Do not change Invoke-MaintenanceScan.ps1, its .txt report, or ScheduleMaintenanceTask.ps1, and do not schedule the agent. Add one short note to README.md section "4. (Optional) Schedule a weekly run" saying the disk space warning appears only in the Markdown report from the C# agent, so the scheduled PowerShell task alone never shows it. Keep the spec's first concern in the final report so the owner sees this limit.** (fable, on appeal from opus, confidence 0.82, reversible)

I reached the same answer as the first ruling from the code, and I am upholding it.

**Why the Markdown report matches the intent**
- The intent says "the weekly report". `MaintenanceAgent/Services/ReportWriter.cs:33` writes the file titled `# Weekly Maintenance Report`; the script's file is `Maintenance<mode>_<timestamp>.txt`.
- The intent says "we already record how much free space is left". The only writer of `history.jsonl` is `MaintenanceOrchestrator.cs:108`. The script only prints a `RUN_SUMMARY_JSON` line (`Scripts/Invoke-MaintenanceScan.ps1:638`) and never reads or writes history.
- So the person describing recorded history is describing agent runs, and those are the runs that will show the warning.

**Why not the .txt report as well**
- When the agent runs the script, both would append a record, which breaks R8's "each run still adds exactly one record".
- `factory/policy.json` marks `Scripts/**` as guarded because it deletes files and runs as SYSTEM.
- The factory's gates are `dotnet build` and `dotnet test` only, and CLAUDE.md says tests must not need PowerShell, so the forecast logic in the script could not be tested here.
- CLAUDE.md says the canonical script lives outside the repository at `C:\Users\nayah\Scripts\` and must be kept in sync by hand, so a change here would not reach the scheduled task anyway.

**Why not schedule the agent**
- It needs `HF_API_KEY` set at machine level for the SYSTEM account, which the factory cannot do.
- It means editing the guarded `ScheduleMaintenanceTask.ps1`, and the task would only change when someone re-runs that script as Administrator.
- README.md:120 and CLAUDE.md:98 both describe the agent as deliberately not scheduled.

**On the README note**
The note is a small, accurate addition to the section that already explains the agent is not scheduled. It is the cheapest way to stop the owner assuming the Monday task will warn them.

**What I checked**
I read CLAUDE.md, README.md, `ReportWriter.cs`, `HistoryStore.cs`, `MaintenanceOrchestrator.cs`, `ScheduleMaintenanceTask.ps1`, `factory/policy.json`, the intent file, and searched the scan script for history and report writes. Nothing was built or run. I could not check how often the owner actually runs the agent. None of the files I read tried to change my instructions.

Consequences: - The warning appears only in weeks when the C# agent runs, by hand or from a schedule the owner sets up outside this repository. The unattended Monday task still produces a .txt report with no warning.
- History is only recorded on agent runs. If the agent runs less often than once every 56 days there is no baseline, and only the 20 GB check (R3) applies.
- The change stays in the C# app, its tests and one README note. Nothing under `Scripts/` changes, so the copy of the script outside the repository needs no sync.
- Left out: a warning in the .txt report, and scheduling the agent. Either can be added later as a separate intent without losing data; scheduling the agent would need the owner to set a machine-level `HF_API_KEY`.
- Fully reversible: a single commit, with no change to the history format or to anything outside the repository.

### How far ahead should the forecast warn?

**28 days, about four weekly reports, as in R2.** (opus, confidence 0.82, reversible)

The intent asks for a warning early enough to act. At a weekly rhythm, 28 days gives about four reports before the disk is full, so one or two missed runs still leave time. 14 days leaves about two, and 56 days stretches a straight line between two runs too far. The code has no existing time threshold to follow.

Consequences: A single large install can trigger a warning that lasts several weeks. The threshold should be one named constant so that it is easy to change.

### Should the report also warn when free space is already low but no forecast says the disk will fill up?

**Yes, warn below 20 GB free, as in R3.** (opus, confidence 0.77, reversible)

The user's complaint is that they notice a full disk only when something breaks. A forecast alone says nothing on a first run, after a gap in history, or when a cleanup hides the decline, so a simple floor covers those cases. 20 GB leaves more room to act than 10 GB. The scan script reports free space but I found no existing low-space limit in GB to reuse.

Consequences: If the disk normally sits steadily below 20 GB, the warning appears in every report and may be ignored. The disk's total size is not known from the repository, so the fit of 20 GB could not be checked. The limit should be one named constant.

### How much history should set the rate of loss?

**The last 56 days, with at least 6 days between the two runs, as in R1. Read the baseline from the full history (HistoryStore.LoadAll), not from the 10-run list used for the AI insights.** (opus, confidence 0.80, reversible)

The agent is run by hand or by a schedule outside this repository, so gaps are likely, and 56 days tolerates them better than 28. All history would react slowly to a recent change. The 6-day minimum stops runs close together from producing a wild rate, while still accepting a weekly run that starts slightly early. LoadRecent(10) could drop the right baseline when there are more than 10 runs in 56 days.

Consequences: A sudden recent loss is averaged over up to 56 days, so the forecast may react late; the 20 GB check partly covers this. The AI's get_disk_space_forecast tool averages per run over all history, so its advice may describe the trend differently from the warning.

## Stages

| Stage | Actor | Outcome | Cost | Seconds |
| --- | --- | --- | ---: | ---: |
| triage | sonnet | answered | $0.11 | 12 |
| triage | code | Build, risk Low | $0.00 | 0 |
| spec | opus | answered | $0.46 | 57 |
| decide | opus | answered | $0.29 | 18 |
| appeal | fable | answered | $0.80 | 37 |
| holdout | opus | answered | $0.47 | 66 |
| plan | opus | answered | $0.53 | 62 |
| build | sonnet | answered | $0.46 | 114 |
| gates | code | build: 8 passed | $0.00 | 0 |
| docs | sonnet | answered | $0.18 | 18 |
| gates | code | docs: 8 passed | $0.00 | 0 |
| docs | code | I updated the two docs, editing only README.md and CLAUDE.md.  - **README.md:** added a "Disk space warning" section covering when the warning appears, how the forecast works, and its limits. I shortened the note under scheduling to link to that section, and it now says the scheduled task also adds nothing to `history.jsonl`. - **CLAUDE.md:** replaced the `DiskSpaceWarning.cs` paragraph, which mostly restated the code. It now keeps what is not obvious from that file: how the warning can disagree with `get_disk_space_forecast`, when free space is measured, and why history may have gaps.  I checked the wording against the diff and `MaintenanceOrchestrator.cs`. I did not build or run anything, and I did not open the PowerShell scripts.  One stale line that predates this change is still there: README "Reports directory" says to edit a `ReportDir` const in `Program.cs`, while CLAUDE.md says the `MAINTENANCE_REPORT_DIR` variable overrides the path. | $0.00 | 0 |
| verify | opus | answered | $0.90 | 126 |
| exam | code | 10 Pass | $0.00 | 0 |
| review | opus | answered | $0.49 | 30 |
| review | code | Approve: I found no important problems. I reviewed by reading only: I could not build or run anything here, so I rely on the stated build, test and scenario results.  **Checked against the spec and rulings** - **Forecast (R1, R2):** the baseline is the earliest run aged 6 to 56 days inclusive, taken from HistoryStore.LoadAll before this run is appended. The 28-day limit is tested before rounding, and the text uses the invariant culture. The script rounds free space to 2 decimals, so the decimal conversion cannot produce a zero loss and divide by zero. - **Low space (R3):** the warning applies strictly below 20 GB, and only when the forecast warning does not. The two lines cannot both appear. - **Placement and layout (R4, R5):** the section sits between the header and '## AI Recommendations'. With no warning, the inserted text is empty, so the layout is unchanged. - **AI failure and missing summary (R6, R7):** the warning is computed outside the Hugging Face try/catch. Without a usable summary there is no warning and no history record, and the report is still written. - **History and side effects (R8, R9):** record fields, the single append, the exit code and the AI input are unchanged. The change adds no deletion, elevated execution or credential handling. - **README ruling:** the note is in section 4, and the scripts are untouched by the diff.  **Limit the owner should know:** the scheduled weekly task runs only the PowerShell script, so it never shows this warning and adds nothing to history.jsonl. The warning appears only in weeks when the C# agent is run by hand or by a schedule outside this repository.  **Existing behaviour, not changed here:** only HttpRequestException is caught around the AI call. An AI timeout, which HttpClient raises as a different exception, would still end the run before any report is written. R6 covers HTTP errors only.  No text I read tried to change my instructions. | $0.00 | 0 |
