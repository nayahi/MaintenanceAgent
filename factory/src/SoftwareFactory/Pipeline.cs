using System.Text.Json;

namespace SoftwareFactory;

public enum Outcome { Done, Parked, Rejected, Split }
public sealed record RunResult(Outcome Outcome, string Detail, string? Branch, string? Commit, Ledger Ledger, RunRecord Record, IReadOnlyList<ChildItem> Children);

/// <summary>
/// One item, from intent to a reviewed commit: triage, spec, hidden scenarios, plan, build, docs, exam, review.
/// The order and every "may this continue?" is decided here, in code. Models only fill in the stages.
/// </summary>
public sealed class Pipeline(Policy policy, PromptBook prompts, IAgent agent, IProcessRunner processes, string repository, Action<string> log)
{
    public async Task<RunResult> RunAsync(WorkItem item, CancellationToken ct = default)
    {
        var workRoot = Path.Combine(Path.GetTempPath(), "software-factory", $"{item.Id}-{Guid.NewGuid().ToString("N")[..6]}");
        Directory.CreateDirectory(workRoot);
        var live = new LiveFile(repository, item.Id);
        var run = new Run(this, item, new Ledger(item, log, live), workRoot, ct);
        try { return await run.ExecuteAsync(); }
        catch (ParkException ex) { return run.Close(Outcome.Parked, ex.Message); }
        finally { live.Delete(); await run.CleanUpAsync(); }
    }

    private sealed class Run
    {
        private readonly Pipeline _factory;
        private readonly Policy _policy;
        private readonly WorkItem _item;
        private readonly Ledger _ledger;
        private readonly CancellationToken _ct;
        private readonly string _workRoot;
        private readonly Git _repository;
        private readonly Crew _crew;
        private readonly DecisionDesk _desk;
        private readonly Gates _gates;
        private readonly HoldoutExam _exam;
        private Risk _risk = Risk.Medium;
        private string _proof = "";
        private int _failures;
        private Git? _worktree;
        private string? _branch;
        private string _base = "";
        private string _spec = "";
        private string _plan = "";

        public Run(Pipeline factory, WorkItem item, Ledger ledger, string workRoot, CancellationToken ct)
        {
            (_factory, _policy, _item, _ledger, _workRoot, _ct) = (factory, factory.Policy, item, ledger, workRoot, ct);
            _repository = new Git(factory.Processes, factory.Repository);
            _crew = new Crew(_policy, factory.Prompts, factory.Agent, ledger);
            _desk = new DecisionDesk(_policy, _crew, ledger, factory.Repository);
            _gates = new Gates(_policy, factory.Processes);
            _exam = new HoldoutExam(_policy, _crew, factory.Processes, _repository, workRoot);
        }

        private string Intent => $"# {_item.Title}\n\n{_item.Body}";

        public async Task<RunResult> ExecuteAsync()
        {
            _ledger.Documents["intent.md"] = Intent;
            var triage = await _crew.AskAsync<Triage>("triage", _factory.Repository, Values(), _ct);
            _risk = triage.Risk > _item.AtLeast ? triage.Risk : _item.AtLeast;
            _ledger.Add("triage", "code", $"{triage.Verdict}, risk {_risk}");
            if (triage.Verdict == TriageVerdict.Reject) return Close(Outcome.Rejected, triage.Reason);
            await _desk.ResolveAsync(triage.Questions, Intent, _ct);
            // An item that came out of a map is never mapped again, or a vague idea could split forever.
            if (triage.Verdict == TriageVerdict.Wayfind && _item.MaySplit) return await WayfindAsync();

            var spec = await _crew.AskAsync<Spec>("spec", _factory.Repository, Values(), _ct);
            _spec = JsonSerializer.Serialize(spec, Json.Options);
            await _desk.ResolveAsync(spec.Questions, $"{Intent}\n\n{_spec}", _ct);
            _ledger.Documents["spec.json"] = _spec;

            // Written before any code exists, from the spec alone, by a session that builds nothing.
            var holdouts = await _crew.AskAsync<Holdouts>("holdout", _factory.Repository, Values(), _ct);
            if (holdouts.Scenarios.Count == 0) throw new ParkException("No scenario could be written, so the result could not be checked.");

            var plan = await _crew.AskAsync<Plan>("plan", _factory.Repository, Values(), _ct);
            if (plan.Slices.Count == 0 || plan.Slices.Count > _policy.Limits.MaxSlices)
                throw new ParkException($"The plan has {plan.Slices.Count} slices; between 1 and {_policy.Limits.MaxSlices} are allowed. Send it as several items.");
            await AdoptAsync(plan, "plan.json");

            _base = await _repository.HeadAsync();
            _branch = $"factory/{_item.Id}-{Path.GetFileName(_workRoot)[^6..]}";
            _worktree = await _repository.AddWorktreeAsync(Path.Combine(_workRoot, "build"), _branch, _base);

            foreach (var slice in plan.Slices)
                await BuildAsync($"Build this slice: {slice.Title}\n{slice.Goal}\nRequirements: {string.Join(", ", slice.RequirementIds)}", slice.Title);

            var docs = await _crew.AskAsync<BuildReport>("docs", _worktree.Directory, Values(("diff", (await _worktree.DiffAsync(_base)).Patch)), _ct);
            if (await FailedGateAsync("docs") is { } docsProblem)
                await BuildAsync($"The documentation step broke a check. Repair it.\n{docsProblem}", "Repair documentation");
            else await _worktree.CommitAsync($"docs: {_item.Title}");
            _ledger.Add("docs", "code", docs.Summary);

            await ProveAsync(spec, holdouts);

            // No builder runs after this line, so the hidden scenarios may now be written down.
            _ledger.Documents["holdouts.json"] = JsonSerializer.Serialize(holdouts, Json.Options);
            var result = Close(Outcome.Done, $"Gates and review passed. {_proof}");
            _ledger.Write(Path.Combine(_worktree.Directory, "factory", "ledger", _item.Id), result.Record);
            await _worktree.CommitAsync($"factory: record of {_item.Id}");
            return result with { Commit = await _worktree.HeadAsync() };
        }

        /// <summary>Exam and review repeat until both are satisfied by the same commit.</summary>
        private async Task ProveAsync(Spec spec, Holdouts holdouts)
        {
            var settled = "None.";
            var blind = 0;
            for (var round = 1; ; round++)
            {
                var results = await _exam.SitAsync(holdouts, spec, await _worktree!.HeadAsync(), round, _ct);
                var failed = results.Where(r => r.Status == ScenarioStatus.Fail).ToList();
                _ledger.Add("exam", "code", string.Join(", ", results.GroupBy(r => r.Status).Select(g => $"{g.Count()} {g.Key}")));
                if (failed.Count > 0)
                {
                    // The builder hears which requirement misbehaves and how, never the scenario or its test.
                    var requirement = holdouts.Scenarios.ToDictionary(s => s.Id, s => s.RequirementId, StringComparer.OrdinalIgnoreCase);
                    await RejectedAsync($"Independent checks failed:\n{string.Join('\n', failed.Select(f => $"- {requirement[f.Id]}: {f.Observed}"))}");
                    continue;
                }

                // "Could not be checked" is not "passed". A fresh verifier gets one more try, then the item stops.
                var proven = results.Count(r => r.Status == ScenarioStatus.Pass);
                _proof = $"{proven} of {results.Count} hidden scenarios were proven by a test the factory ran itself.";
                if (proven < _policy.Holdouts.MinProvenShare * results.Count)
                {
                    if (++blind < 2) continue;
                    throw new ParkException($"The exam proved too little. {_proof} First reason: {results.First(r => r.Status != ScenarioStatus.Pass).Observed}");
                }

                var diff = await _worktree.DiffAsync(_base);
                if (_risk != Risk.High && diff.Files.Any(f => Glob.MatchesAny(_policy.Paths.Guarded, f)))
                {
                    _risk = Risk.High;
                    _ledger.Add("risk", "code", "raised to High: the change touches a guarded path");
                }
                var open = string.Join('\n', results.Where(r => r.Status != ScenarioStatus.Pass).Select(r => $"- {r.Id} {r.Status}: {r.Observed}"));
                List<Finding> blocking = [];
                foreach (var role in _risk == Risk.High ? new[] { "review", "review2" } : ["review"])
                {
                    var review = await _crew.AskAsync<Review>(role, _worktree.Directory,
                        Values(("diff", diff.Patch), ("unproven", open.Length == 0 ? "None." : open), ("settled", settled)), _ct);
                    var important = review.Findings.Where(f => f.Severity == Severity.Important).ToList();
                    if (review.Verdict == ReviewVerdict.Changes && important.Count == 0)
                        important.Add(new Finding(Severity.Important, "", review.Summary, "Address the summary."));
                    blocking.AddRange(important);
                    _ledger.Add(role, "code", $"{review.Verdict}: {review.Summary}");
                }
                if (blocking.Count == 0) return;

                var report = await RejectedAsync($"Review found:\n{string.Join('\n', blocking.Select(f => $"- {f.File}: {f.Problem} Suggested: {f.Fix}"))}");
                // Builder and reviewer disagree: the desk rules once, and the ruling binds both.
                foreach (var rebuttal in report.Rebuttals)
                    await _desk.RuleAsync(new Question($"Does this review finding stand? {rebuttal.Finding}",
                        ["Upheld: the code must change", "Dismissed: the code is right as it is"]),
                        $"{_spec}\n\nThe builder disagrees: {rebuttal.Reason}", _ct);
                if (report.Rebuttals.Count > 0) settled = _ledger.DecisionsAsText();
            }
        }

        private async Task<BuildReport> RejectedAsync(string feedback)
        {
            await CountFailureAsync(feedback);
            return await BuildAsync($"The change was sent back. Correct what is named here and nothing else.\n{feedback}", "Correct findings");
        }

        private async Task<BuildReport> BuildAsync(string task, string commitTitle)
        {
            var feedback = "";
            while (true)
            {
                var report = await _crew.AskAsync<BuildReport>("build", _worktree!.Directory, Values(("task", task), ("feedback", feedback)), _ct, CurrentRung());
                var problem = await FailedGateAsync("build");
                if (problem is null)
                {
                    await _worktree.CommitAsync($"{commitTitle}\n\nFactory-Item: {_item.Id}");
                    foreach (var a in report.Assumptions)
                        _ledger.Add(new DecisionRecord(a.Text, a.Options.FirstOrDefault() ?? "", "Assumed while building.", null, true, "builder", "Checked by the exam and the review."));
                    return report;
                }
                feedback = $"Your last attempt is still in the worktree and failed this check. Correct it.\n{problem}";
                await CountFailureAsync(problem);
            }
        }

        private async Task<string?> FailedGateAsync(string stage)
        {
            var results = await _gates.RunAsync(_worktree!, _base, _ct);
            var failed = results.Where(r => !r.Passed).ToList();
            _ledger.Add("gates", "code", failed.Count == 0 ? $"{stage}: {results.Count} passed" : $"{stage}: failed {string.Join(", ", failed.Select(f => f.Name))}");
            return failed.Count == 0 ? null : string.Join('\n', failed.Select(f => $"{f.Name}: {f.Detail}"));
        }

        /// <summary>Each rejection moves the work to a stronger builder; halfway through, the approach itself is redone.</summary>
        private async Task CountFailureAsync(string evidence)
        {
            _failures++;
            if (_failures >= _policy.Limits.MaxFailures)
                throw new ParkException($"Stopped after {_failures} rejected attempts. Last evidence:\n{evidence}");
            if (_failures != _policy.Limits.ReplanAfter) return;
            var plan = await _crew.AskAsync<Plan>("plan", _worktree!.Directory,
                Values(("evidence", $"The first approach was rejected {_failures} times. Plan a different way to finish from the current state.\n{evidence}")), _ct);
            await AdoptAsync(plan, "plan-revised.json");
        }

        private async Task AdoptAsync(Plan plan, string document)
        {
            _plan = JsonSerializer.Serialize(plan, Json.Options);
            _ledger.Documents[document] = _plan;
            _ledger.Design = plan.Design;
            await _desk.ResolveAsync(plan.Questions, $"{_spec}\n\n{_plan}", _ct);
        }

        private Rung CurrentRung()
        {
            var ladder = _policy.BuilderLadder;
            return ladder[Math.Min(_failures + (_risk == Risk.High ? 1 : 0), ladder.Count - 1)];
        }

        /// <summary>
        /// For an idea too big or too vague to specify: name the destination, settle the open decisions one by
        /// one, then hand back buildable items.
        /// </summary>
        private async Task<RunResult> WayfindAsync()
        {
            var map = await _crew.AskAsync<WayMap>("wayfind", _factory.Repository, Values(), _ct);
            await _desk.ResolveAsync(map.Tickets.Select(t => t.Question).ToList(), $"{Intent}\n\nDestination: {map.Destination}", _ct);
            var route = await _crew.AskAsync<Route>("route", _factory.Repository,
                Values(("destination", map.Destination), ("outOfScope", string.Join('\n', map.OutOfScope))), _ct);
            if (route.Items.Count == 0) throw new ParkException("Mapping the idea produced nothing to build.");
            _ledger.Documents["map.json"] = JsonSerializer.Serialize(map, Json.Options);
            _ledger.Documents["route.json"] = JsonSerializer.Serialize(route, Json.Options);
            return Close(Outcome.Split, $"Destination: {map.Destination}") with { Children = route.Items };
        }

        private Dictionary<string, string> Values(params (string Key, string Value)[] extra)
        {
            var values = new Dictionary<string, string>
            {
                ["intent"] = Intent,
                ["decisions"] = _ledger.DecisionsAsText(),
                ["spec"] = _spec,
                ["plan"] = _plan,
                ["evidence"] = "This is the first plan.",
                ["guarded"] = string.Join(", ", _policy.Paths.Guarded),
                ["frozen"] = string.Join(", ", _policy.Paths.Frozen),
                ["gates"] = string.Join('\n', _policy.Gates.Select(g => $"- {g.Exe} {string.Join(' ', g.ArgsIn(_worktree?.Directory ?? _factory.Repository))}")),
            };
            foreach (var (key, value) in extra) values[key] = value;
            return values;
        }

        public RunResult Close(Outcome outcome, string detail) =>
            new(outcome, detail, _branch, null, _ledger, _ledger.Close(outcome.ToString().ToLowerInvariant(), detail, _risk, _failures), []);

        public async Task CleanUpAsync()
        {
            if (_worktree is not null) await _repository.RemoveWorktreeAsync(_worktree.Directory);
            try { Directory.Delete(_workRoot, recursive: true); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { _factory.Log($"Could not delete {_workRoot}: {ex.Message}"); }
        }
    }

    private Policy Policy => policy;
    private PromptBook Prompts => prompts;
    private IAgent Agent => agent;
    private IProcessRunner Processes => processes;
    private string Repository => repository;
    private void Log(string message) => log(message);
}
