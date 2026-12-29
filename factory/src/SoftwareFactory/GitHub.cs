using System.Text.Json;

namespace SoftwareFactory;

/// <summary>Issues are the queue and the human interface. Only this class holds a GitHub token.</summary>
public sealed class GitHub(IProcessRunner processes, string repository, string directory)
{
    public const string Inbox = "factory:inbox", FromJira = "source:jira";
    public const string Ready = "factory:ready", Building = "factory:building", Done = "factory:done", Parked = "factory:parked";
    private static readonly string[] TrustedAuthors = ["OWNER", "MEMBER", "COLLABORATOR"];

    public sealed record Issue(int Number, string Title, string Body, bool Trusted, IReadOnlyList<string> Labels, DateTimeOffset CreatedAt)
    {
        public Risk? Risk => Enum.GetValues<Risk>().Where(r => Labels.Contains(RiskLabel(r))).Select(r => (Risk?)r).Max();
        public int? Priority => Labels.Where(l => l.StartsWith(SoftwareFactory.Priority.Label, StringComparison.Ordinal))
            .Select(l => int.TryParse(l[SoftwareFactory.Priority.Label.Length..], out var n) ? (int?)n : null).Min();
    }

    public static string RiskLabel(Risk risk) => $"risk:{risk.ToString().ToLowerInvariant()}";

    private async Task<string> CallAsync(string method, string path, object? body = null)
    {
        List<string> args = ["api", "-X", method, path.StartsWith('/') ? path : $"repos/{repository}/{path}"];
        if (body is not null) args.AddRange(["--input", "-"]);
        var result = await processes.RunAsync("gh", args, directory, body is null ? null : JsonSerializer.Serialize(body), scrubSecrets: false);
        return result.Ok ? result.StdOut : throw new InvalidOperationException($"GitHub {method} {path} failed: {result.Combined.Trim()}");
    }

    private async Task<List<JsonElement>> ReadAllAsync(string path)
    {
        List<JsonElement> all = [];
        for (var page = 1; ; page++)
        {
            var items = JsonDocument.Parse(await CallAsync("GET", $"{path}&per_page=100&page={page}")).RootElement.EnumerateArray().ToList();
            all.AddRange(items);
            if (items.Count < 100) return all;
        }
    }

    public async Task<IReadOnlyList<Issue>> ListAsync(string label, string state = "open") =>
        (await ReadAllAsync($"issues?state={state}&labels={Uri.EscapeDataString(label)}&sort=created&direction=asc"))
            .Where(i => !i.TryGetProperty("pull_request", out _))
            .Select(i => new Issue(i.GetProperty("number").GetInt32(), i.GetProperty("title").GetString() ?? "", i.GetProperty("body").GetString() ?? "",
                // Anyone may open an issue on a public repository, and its text ends up in a prompt.
                TrustedAuthors.Contains(i.GetProperty("author_association").GetString())
                || i.GetProperty("user").GetProperty("login").GetString() == "github-actions[bot]",
                i.GetProperty("labels").EnumerateArray().Select(l => l.GetProperty("name").GetString()!).ToList(),
                i.GetProperty("created_at").GetDateTimeOffset()))
            .ToList();

    public async Task<bool> IsPublicAsync() =>
        !JsonDocument.Parse(await CallAsync("GET", $"/repos/{repository}")).RootElement.GetProperty("private").GetBoolean();

    /// <summary>Creates the labels on first use, so a person has something to click.</summary>
    public async Task EnsureLabelsAsync()
    {
        var known = JsonDocument.Parse(await CallAsync("GET", "labels?per_page=100")).RootElement.EnumerateArray()
            .Select(l => l.GetProperty("name").GetString()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, color, description) in new[]
        {
            (Inbox, "1D76DB", "Rate this, then build it"), (FromJira, "0052CC", "Copied from Jira"),
            (Ready, "0E8A16", "Build this"), (Building, "FBCA04", "A session is on it"),
            (Done, "5319E7", "Finished by the factory"), (Parked, "D93F0B", "Stopped; the last comment says why"),
            (RiskLabel(Risk.Low), "C2E0C6", "Built with the normal care"), (RiskLabel(Risk.Medium), "FEF2C0", "Built with the normal care"),
            (RiskLabel(Risk.High), "B60205", "Stronger builder, two reviewers"),
            ($"{Priority.Label}1", "B60205", "Next"), ($"{Priority.Label}2", "D93F0B", "Soon"),
            ($"{Priority.Label}3", "FBCA04", "In turn"), ($"{Priority.Label}4", "C5DEF5", "When there is room"),
        })
            if (!known.Contains(name)) await CallAsync("POST", "labels", new { name, color, description });
    }

    public async Task MoveAsync(int issue, string from, string to)
    {
        await AddLabelsAsync(issue, to);
        await RemoveLabelAsync(issue, from);
    }

    public Task AddLabelsAsync(int issue, params string[] labels) => CallAsync("POST", $"issues/{issue}/labels", new { labels });

    public async Task RemoveLabelAsync(int issue, string label)
    {
        try { await CallAsync("DELETE", $"issues/{issue}/labels/{Uri.EscapeDataString(label)}"); }
        catch (InvalidOperationException) { /* Someone removed the label first; that is what was wanted. */ }
    }

    /// <summary>Sets one label of a family such as "risk:", or none, and takes the others away.</summary>
    public async Task ReplaceLabelAsync(int issue, string family, string? value)
    {
        var now = JsonDocument.Parse(await CallAsync("GET", $"issues/{issue}/labels?per_page=100")).RootElement.EnumerateArray()
            .Select(l => l.GetProperty("name").GetString()!).Where(l => l.StartsWith(family, StringComparison.Ordinal)).ToList();
        if (now.Contains(Building)) throw new InvalidOperationException($"#{issue} is being built right now.");
        if (value is not null) await AddLabelsAsync(issue, family + value);
        foreach (var old in now.Where(l => value is null || l != family + value)) await RemoveLabelAsync(issue, old);
    }

    /// <summary>The newest thing the factory said about each issue, from the latest hundred comments.</summary>
    public async Task<IReadOnlyDictionary<int, string>> LastNotesAsync() =>
        JsonDocument.Parse(await CallAsync("GET", "issues/comments?sort=created&direction=desc&per_page=100")).RootElement.EnumerateArray()
            .Select(c => (Issue: int.Parse(c.GetProperty("issue_url").GetString()!.Split('/')[^1]), Text: c.GetProperty("body").GetString() ?? ""))
            .Where(c => c.Text.Contains(Footer, StringComparison.Ordinal))
            .DistinctBy(c => c.Issue).ToDictionary(c => c.Issue, c => c.Text[..c.Text.IndexOf(Footer, StringComparison.Ordinal)].Trim());

    /// <summary>The text of the issue is what the factory builds from, so an answer belongs there and not only in a comment.</summary>
    public async Task AnswerAsync(int issue, string answer)
    {
        var body = JsonDocument.Parse(await CallAsync("GET", $"issues/{issue}")).RootElement.GetProperty("body").GetString() ?? "";
        await CallAsync("PATCH", $"issues/{issue}", new { body = $"{body.TrimEnd()}\n\n**Added after it was parked:** {answer.Trim()}" });
    }

    public string Repository => repository;
    public string UrlOf(int issue) => $"https://github.com/{repository}/issues/{issue}";

    public async Task TurnAwayAsync(Issue issue, string from)
    {
        await CommentAsync(issue.Number, "This was written by someone without write access, so its text is not used as instructions. A maintainer can file it again in their own words.");
        await MoveAsync(issue.Number, from, Parked);
    }

    /// <summary>Tells the person who wrote the story in Jira. The work is done by then, so a failure here is only logged.</summary>
    public async Task AnswerInJiraAsync(Jira? jira, Issue issue, string text, Action<string> log)
    {
        if (jira is null || Jira.KeyIn(issue.Body) is not { } key) return;
        try { await jira.CommentAsync(key, $"{text}\n\n{UrlOf(issue.Number)}"); }
        catch (InvalidOperationException ex) { log($"#{issue.Number}: {key} could not be answered. {ex.Message}"); }
    }

    public Task CommentAsync(int issue, string text) => CallAsync("POST", $"issues/{issue}/comments", new { body = Cut(text) });

    public async Task<bool> HasCommentAsync(int issue, string startsWith) =>
        JsonDocument.Parse(await CallAsync("GET", $"issues/{issue}/comments?per_page=100")).RootElement.EnumerateArray()
            .Any(c => (c.GetProperty("body").GetString() ?? "").StartsWith(startsWith, StringComparison.Ordinal));

    public Task CloseAsync(int issue, bool completed) =>
        CallAsync("PATCH", $"issues/{issue}", new { state = "closed", state_reason = completed ? "completed" : "not_planned" });

    public async Task<int> OpenIssueAsync(string title, string body, params string[] labels) =>
        JsonDocument.Parse(await CallAsync("POST", "issues", new { title, body = Cut(body), labels })).RootElement.GetProperty("number").GetInt32();

    /// <summary>Reports a problem once: a second sighting becomes a comment on the open issue.</summary>
    public async Task<int> ReportOnceAsync(string title, string body)
    {
        foreach (var label in new[] { Inbox, Ready, Building, Parked })
            if ((await ListAsync(label)).FirstOrDefault(i => i.Title == title) is { } known)
            {
                await CommentAsync(known.Number, $"Seen again.\n\n{body}");
                return known.Number;
            }
        // Merged code that fails is an incident: it needs no rating to go first.
        return await OpenIssueAsync(title, body, Ready, $"{Priority.Label}1");
    }

    public async Task<int> OpenPullRequestAsync(string branch, string target, string title, string body) =>
        JsonDocument.Parse(await CallAsync("POST", "pulls", new { title, head = branch, @base = target, body = Cut(body) })).RootElement.GetProperty("number").GetInt32();

    /// <summary>Merges exactly the commit that was checked; GitHub refuses if the branch moved since.</summary>
    public Task MergeAsync(int pullRequest, string commit) =>
        CallAsync("PUT", $"pulls/{pullRequest}/merge", new { sha = commit, merge_method = "merge" });

    public async Task<(string Title, string Body)> DescribeFailureAsync(long runId)
    {
        var run = JsonDocument.Parse(await CallAsync("GET", $"actions/runs/{runId}")).RootElement;
        // The report below becomes an instruction for the factory, so it may only quote runs of code that was already merged.
        if (run.GetProperty("event").GetString() is not ("push" or "schedule" or "workflow_dispatch"))
            throw new InvalidOperationException("Only runs on merged code are reported; a pull request's log is written by its author.");
        var jobs = JsonDocument.Parse(await CallAsync("GET", $"actions/runs/{runId}/jobs")).RootElement.GetProperty("jobs");
        var job = jobs.EnumerateArray().FirstOrDefault(j => j.GetProperty("conclusion").GetString() == "failure");
        var workflow = run.GetProperty("name").GetString();
        if (job.ValueKind == JsonValueKind.Undefined) return ($"Workflow '{workflow}' fails", run.GetProperty("html_url").GetString() ?? "");
        var step = job.GetProperty("steps").EnumerateArray().FirstOrDefault(s => s.GetProperty("conclusion").GetString() == "failure");
        var stepName = step.ValueKind == JsonValueKind.Undefined ? "unknown step" : step.GetProperty("name").GetString();
        var log = await CallAsync("GET", $"actions/jobs/{job.GetProperty("id").GetInt64()}/logs");
        return ($"Workflow '{workflow}' fails at '{stepName}'",
            $"Commit {run.GetProperty("head_sha").GetString()}, run {run.GetProperty("html_url").GetString()}\n\n" +
            $"Find the cause, reproduce it with a test where possible, and fix it.\n\n```text\n{log[^Math.Min(log.Length, 6000)..]}\n```");
    }

    // Posts appear under the account whose token is used, so each one says what wrote it.
    private const string Footer = "\n\n---\n_Generated by the software factory with [Claude Code](https://claude.ai/code)_";

    private static string Cut(string text) => (text.Length <= 60_000 ? text : text[..60_000] + "\n\n(cut)") + Footer;
}
