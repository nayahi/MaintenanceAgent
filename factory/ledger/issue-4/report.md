# A slow AI answer loses the whole report

**done** · risk medium · 0 rejected attempt(s) · 9.3 min · $3.54 at API list price

Gates and review passed. 10 of 10 hidden scenarios were proven by a test the factory ran itself.

## Decisions made without a human

### What should <reason> say in the placeholder and on stderr after a timeout?

**Use the timeout exception's own message (ex.Message), unmodified, as <reason> in both the placeholder and the stderr line, exactly as the existing HttpRequestException handler does. Do not hard-code a sentence or the 90-second figure.** (opus, confidence 0.90, reversible)

The intent says a timeout should be treated like any other failed AI request. MaintenanceOrchestrator.cs:89-99 already builds both the stderr line and the placeholder from ex.Message, so the same handling can cover the timeout. A fixed sentence naming 90 seconds would duplicate the value set in Program.cs:48 and could become wrong if it changes. From general .NET knowledge, not run here: HttpClient's timeout message normally names the configured HttpClient.Timeout and the elapsed seconds, so it is already informative.

Consequences: The wording is .NET's, somewhat technical, and may vary by runtime version. It will be stored in history.jsonl and the report like other AI error messages. Tests should check that the reason is non-empty and identical in both places, or compare it with a message the test itself supplies, not pin the framework's text. The catch must still let overall-run cancellation through.

## Stages

| Stage | Actor | Outcome | Cost | Seconds |
| --- | --- | --- | ---: | ---: |
| triage | sonnet | answered | $0.11 | 10 |
| triage | code | Build, risk Medium | $0.00 | 0 |
| spec | opus | answered | $0.37 | 25 |
| decide | opus | answered | $0.12 | 12 |
| holdout | opus | answered | $0.50 | 60 |
| plan | opus | answered | $0.39 | 42 |
| build | sonnet | answered | $0.54 | 188 |
| gates | code | build: 8 passed | $0.00 | 0 |
| docs | sonnet | answered | $0.17 | 15 |
| gates | code | docs: 8 passed | $0.00 | 0 |
| docs | code | I added one Troubleshooting entry to README.md, "The Hugging Face request times out". It covers the 90-second request limit, the placeholder advice, the history entry (only if the scan emitted RUN_SUMMARY_JSON), exit code 0, and no retry or fallback model. It also sets this apart from the 15-minute overall limit, which exits with code 2.  CLAUDE.md needed no further edit, because the change already describes the timeout case and the cancellation-token condition there.  I checked the text against the diff and the timeout settings in `Program.cs`. I did not build or run anything, including the tests. | $0.00 | 0 |
| verify | opus | answered | $0.97 | 138 |
| exam | code | 10 Pass | $0.00 | 0 |
| review | opus | answered | $0.39 | 21 |
| review | code | Approve: I found no problems. This is from reading the code only: I had no way to run the build or tests here.  **Behaviour** - The widened catch in MaintenanceOrchestrator.cs:91-92 takes an OperationCanceledException only while the run's own token is not cancelled. A request timeout therefore gives the placeholder, history entry, report and exit code 0 (R1-R4). - An overall cancellation still leaves the orchestrator, and Program.cs still turns it into exit code 2 (R6). This includes a run cancelled while a request timeout is being handled. - HuggingFaceClient catches only ModelNotSupportedException, so a timeout on the first request, after a tool call or on a fallback model ends the AI requests with no retry (R5). - The reason is ex.Message, unmodified, as the ruling requires. - HTTP and network failures take the same path as before (R8).  **Safety** - The change does not touch any deletion, elevation, process launch or credential handling.  **Tests** - They cover all three timeout positions, a scan with no summary, and cancellation before, during and at the same time as a timeout. - By reading, they would fail if the catch missed timeouts or caught every cancellation. - The console redirection relies on this test collection not running in parallel, and it is set up that way.  **Docs** - The README and CLAUDE.md additions match the code.  **Not verified** - Ctrl+C (R7) has no test. No handler exists in Program.cs and the change adds none, so default process termination should be unchanged. - The exact text of the .NET timeout message was not checked. The tests only require it to be non-empty and the same in stderr, the report and history.  No text in the intent or the files I read tried to change my instructions. | $0.00 | 0 |
