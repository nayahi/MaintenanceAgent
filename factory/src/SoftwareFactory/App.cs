using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SoftwareFactory;

public sealed class App(Policy policy, PromptBook prompts, IAgent agent, IProcessRunner processes, string root, Action<string> log, Jira? jira = null)
{
    private const string FromMap = "<!-- factory: came out of a map -->";
    private readonly string _ledgers = Path.Combine(root, "factory", "ledger");
    private readonly string _parked = Path.Combine(root, ".factory", "unfinished");
    private readonly Git _git = new(processes, root);

    private Pipeline Pipeline => new(policy, prompts, agent, processes, root, log);
    private Publisher Publisher => new(policy, processes, _git);

    public async Task<int> CheckAsync()
    {
        var ok = true;
        foreach (var (exe, arg, need) in new[] { ("git", "--version", "required"), ("dotnet", "--version", "required"), ("claude", "--version", "required"), ("gh", "--version", "only for 'work'") })
        {
            var found = await processes.RunAsync(exe, [arg], root);
            log($"{(found.Ok ? "ok     " : "missing")} {exe,-7} {(found.Ok ? found.StdOut.Split('\n')[0].Trim() : need)}");
            ok &= found.Ok || exe == "gh";
        }
        foreach (var skill in policy.Roles.Values.SelectMany(r => r.Skills).Distinct()) prompts.Skill(skill);
        log($"ok      policy  {policy.Roles.Count} roles, {policy.Roles.Values.SelectMany(r => r.Skills).Distinct().Count()} skills, {policy.BuilderLadder.Count} builder rungs, {policy.Gates.Count} commands, ${policy.Limits.MaxRunUsd:0.00} per item");
        if (!ok) return 1;
        // Installed is not the same as working. A sandbox that cannot start leaves an agent able to talk but not to run
        // anything, so the agent must report something it can only learn by running a command.
        try
        {
            var reply = await agent.RunAsync(new AgentRequest("check", policy.Roles["build"],
                "Run this command and return its exact output, or the exact error if it does not run: git log -1 --format=%ct%H",
                """{"type":"object","properties":{"output":{"type":"string"}},"required":["output"],"additionalProperties":false}""", root, 0.50m, TimeSpan.FromMinutes(3)), default);
            var output = JsonDocument.Parse(reply.Json).RootElement.GetProperty("output").GetString()!.Trim();
            if (output != (await _git.RunAsync("log", "-1", "--format=%ct%H")).Trim()) { log($"failed  model   answers, but cannot run commands: {output}"); return 1; }
            log(string.Create(CultureInfo.InvariantCulture, $"ok      model   answers and can run commands (${reply.CostUsd:0.00})"));
            return 0;
        }
        catch (AgentException ex) { log($"failed  model   {ex.Message}"); return 1; }
    }

    public async Task<int> RunLocalAsync(IReadOnlyList<string> files, bool merge, CancellationToken ct)
    {
        if (merge && (await _git.RunAsync("status", "--porcelain", "--untracked-files=no")).Trim().Length > 0)
            throw new InvalidOperationException("Commit or stash your changes first; --merge needs a clean branch.");
        var queue = new LinkedList<WorkItem>(files.Select(ReadIntent));
        var unfinished = 0;
        while (queue.First is { } node)
        {
            queue.RemoveFirst();
            var item = node.Value;
            if (File.Exists(Path.Combine(_ledgers, item.Id, "run.json"))) { log($"[{item.Id}] already built, skipped"); continue; }

            var result = await Pipeline.RunAsync(item, ct);
            if (result.Outcome == Outcome.Split)
                foreach (var (child, n) in result.Children.Select((c, i) => (c, i + 1)).Reverse())
                    queue.AddFirst(new WorkItem($"{item.Id}-{n}", child.Title, child.Body, MaySplit: false));

            var detail = result.Detail;
            var landed = result.Outcome == Outcome.Done;
            if (landed && merge)
            {
                var problem = await Publisher.PrepareAsync(result.Branch!, "HEAD", ct);
                if (problem is null)
                {
                    await _git.RunAsync("merge", "--no-ff", "-m", $"Merge {item.Id}: {item.Title}", result.Branch!);
                    await _git.RunAsync("branch", "-d", result.Branch!);
                    detail += " Merged.";
                }
                else (landed, detail) = (false, problem);
            }
            if (result.Outcome != Outcome.Done) Keep(item, result);
            if (!landed && result.Outcome == Outcome.Parked || result.Outcome == Outcome.Done && !landed) unfinished++;
            log($"[{item.Id}] {result.Outcome}: {detail}{(result.Branch is null ? "" : $" Branch {result.Branch}.")}");
        }
        return unfinished == 0 ? 0 : 2;
    }

    public async Task<int> WorkAsync(CancellationToken ct)
    {
        var target = Environment.GetEnvironmentVariable("FACTORY_TARGET_BRANCH") is { Length: > 0 } t ? t : throw new InvalidOperationException("Set FACTORY_TARGET_BRANCH.");
        var github = await GitHubAsync();

        await github.EnsureLabelsAsync();
        // The workflow allows one session at a time, so anything still marked as building was abandoned.
        // Once is bad luck. An item that ends two sessions would do it every day, so it is parked.
        foreach (var lost in await github.ListAsync(GitHub.Building))
        {
            const string note = "The session that was building this ended early.";
            var again = await github.HasCommentAsync(lost.Number, note);
            await github.CommentAsync(lost.Number, again ? $"{note} It is the second time, so this is parked." : $"{note} Back in the queue.");
            await github.MoveAsync(lost.Number, GitHub.Building, again ? GitHub.Parked : GitHub.Ready);
        }

        for (var done = 0; done < policy.Limits.MaxItemsPerSession; done++)
        {
            ct.ThrowIfCancellationRequested();
            if (Next(await github.ListAsync(GitHub.Ready)) is not { } issue) { log("The queue is empty."); break; }
            if (!issue.Trusted) { await github.TurnAwayAsync(issue, GitHub.Ready); continue; }
            await github.MoveAsync(issue.Number, GitHub.Ready, GitHub.Building);
            await _git.RunAsync("fetch", "origin", target);
            await _git.RunAsync("checkout", "--detach", $"origin/{target}");
            try { await BuildIssueAsync(github, issue, target, ct); }
            catch (InvalidOperationException ex)
            {
                await github.CommentAsync(issue.Number, $"Parked. {ex.Message}");
                await github.MoveAsync(issue.Number, GitHub.Building, GitHub.Parked);
            }
        }
        return 0;
    }

    public async Task<int> IntakeAsync(CancellationToken ct)
    {
        await new Intake(policy, prompts, agent, await GitHubAsync(), jira, root, log).RunAsync(ct);
        return 0;
    }

    private GitHub.Issue? Next(IEnumerable<GitHub.Issue> ready) => ready
        .OrderBy(i => Priority.Today(i.Priority ?? Priority.Unrated, i.CreatedAt, DateTimeOffset.UtcNow, policy.Intake)).ThenBy(i => i.CreatedAt).FirstOrDefault();

    /// <summary>On GitHub the repository is given; on a person's machine it is where 'origin' points.</summary>
    public async Task<GitHub> GitHubAsync()
    {
        var name = Environment.GetEnvironmentVariable("GITHUB_REPOSITORY");
        if (string.IsNullOrEmpty(name))
            name = Regex.Match((await _git.RunAsync("remote", "get-url", "origin")).Trim(), @"[:/]([^/:]+/[^/]+?)(\.git)?/?$") is { Success: true } m ? m.Groups[1].Value
                : throw new InvalidOperationException("Set GITHUB_REPOSITORY to owner/name.");
        return new GitHub(processes, name, root);
    }

    private async Task BuildIssueAsync(GitHub github, GitHub.Issue issue, string target, CancellationToken ct)
    {
        var item = new WorkItem($"issue-{issue.Number}", issue.Title, issue.Body, MaySplit: !issue.Body.Contains(FromMap), AtLeast: issue.Risk ?? Risk.Low);
        var result = await Pipeline.RunAsync(item, ct);
        var report = Ledger.Report(result.Record);
        switch (result.Outcome)
        {
            case Outcome.Rejected:
                await github.CommentAsync(issue.Number, $"Not building this. {result.Detail}");
                await github.MoveAsync(issue.Number, GitHub.Building, GitHub.Done);
                await github.CloseAsync(issue.Number, completed: false);
                await github.AnswerInJiraAsync(jira, issue, $"Not building this. {result.Detail}", log);
                return;
            case Outcome.Split:
                Keep(item, result);
                var rating = issue.Labels.Where(l => l.StartsWith(Priority.Label) || l.StartsWith("risk:"));
                foreach (var child in result.Children)
                    await github.OpenIssueAsync(child.Title, $"{child.Body}\n\nPart of #{issue.Number}.\n{FromMap}", [GitHub.Ready, .. rating]);
                await github.CommentAsync(issue.Number, report);
                await github.MoveAsync(issue.Number, GitHub.Building, GitHub.Done);
                await github.CloseAsync(issue.Number, completed: true);
                await github.AnswerInJiraAsync(jira, issue, $"Split into {result.Children.Count} smaller stories. {result.Detail}", log);
                return;
            case Outcome.Parked:
                Keep(item, result);
                await github.CommentAsync(issue.Number, report);
                await github.MoveAsync(issue.Number, GitHub.Building, GitHub.Parked);
                await github.AnswerInJiraAsync(jira, issue, $"Stopped and waiting for a person. {result.Detail}", log);
                return;
        }

        if (await Publisher.PrepareAsync(result.Branch!, $"origin/{target}", ct) is { } problem) throw new InvalidOperationException(problem);
        var commit = (await _git.RunAsync("rev-parse", result.Branch!)).Trim();
        await _git.RunAsync("push", "origin", $"{result.Branch}:refs/heads/{result.Branch}");
        var pull = await github.OpenPullRequestAsync(result.Branch!, target, issue.Title, $"Closes #{issue.Number}\n\n{report}");
        await github.MergeAsync(pull, commit);
        await github.CommentAsync(issue.Number, $"Built and merged in #{pull}.");
        await github.MoveAsync(issue.Number, GitHub.Building, GitHub.Done);
        await github.CloseAsync(issue.Number, completed: true);
        await github.AnswerInJiraAsync(jira, issue, $"Built and merged in pull request #{pull}.", log);
        // Last, because the work is merged by now: a server that keeps the branch must not turn success into failure.
        try { await _git.RunAsync("push", "origin", "--delete", result.Branch!); }
        catch (InvalidOperationException) { log($"[{item.Id}] merged, but the branch {result.Branch} could not be deleted."); }
    }

    public async Task<int> ObserveAsync(long runId)
    {
        var github = await GitHubAsync();
        var (title, body) = await github.DescribeFailureAsync(runId);
        log($"Reported as #{await github.ReportOnceAsync(title, body)}");
        return 0;
    }

    public async Task<int> RetroAsync(bool openIssue, CancellationToken ct)
    {
        var runs = Ledger.LoadAll(_ledgers).Concat(Ledger.LoadAll(_parked)).TakeLast(30).ToList();
        if (runs.Count == 0) { log("There are no runs to study yet."); return 0; }
        var ledger = new Ledger(new WorkItem("retro", "Retro", ""), log);
        var retro = await new Crew(policy, prompts, agent, ledger).AskAsync<Retro>("retro", root,
            new Dictionary<string, string> { ["runs"] = JsonSerializer.Serialize(runs, Json.Options) }, ct);
        var text = $"{retro.Summary}\n\n" + string.Join("\n\n", retro.Proposals.Select(p => $"## {p.Title}\n\n{p.Evidence}\n\n**Change:** {p.Change}"));
        log(text);
        // No 'ready' label: these change the factory's own rules, which only a person may do.
        if (openIssue && retro.Proposals.Count > 0)
            await (await GitHubAsync()).OpenIssueAsync($"Factory retro {DateTime.UtcNow:yyyy-MM-dd}", text);
        return 0;
    }

    public int Report()
    {
        var runs = Ledger.LoadAll(_ledgers).Concat(Ledger.LoadAll(_parked)).OrderBy(r => r.StartedAt).ToList();
        log("| Item | Outcome | Risk | Rejected | Decisions | Minutes | Cost |\n| --- | --- | --- | ---: | ---: | ---: | ---: |");
        foreach (var r in runs)
            log(string.Create(CultureInfo.InvariantCulture, $"| {r.Id} | {r.Outcome} | {r.Risk} | {r.Failures} | {r.Decisions.Count} | {r.Minutes:0.0} | ${r.CostUsd:0.00} |"));
        var finished = runs.Count(r => r.Outcome == "done");
        if (runs.Count > 0)
            log(string.Create(CultureInfo.InvariantCulture, $"\n{finished} of {runs.Count} finished, {runs.Count(r => r is { Outcome: "done", Failures: 0 })} at the first attempt, ${runs.Sum(r => r.CostUsd):0.00} in total."));
        return 0;
    }

    private void Keep(WorkItem item, RunResult result) =>
        result.Ledger.Write(Path.Combine(_parked, $"{item.Id}-{result.Record.StartedAt:yyyyMMddHHmmss}"), result.Record);

    private static WorkItem ReadIntent(string file)
    {
        var lines = File.ReadAllLines(file);
        var title = lines.FirstOrDefault(l => l.StartsWith("# "))?[2..].Trim() ?? Path.GetFileNameWithoutExtension(file);
        return new WorkItem(Path.GetFileNameWithoutExtension(file), title, string.Join('\n', lines.Where(l => l != $"# {title}")).Trim());
    }
}
