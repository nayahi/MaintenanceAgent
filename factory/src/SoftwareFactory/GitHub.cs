using System.Text.Json;

namespace SoftwareFactory;

/// <summary>Issues are the queue and the human interface. Only this class holds a GitHub token.</summary>
public sealed class GitHub(IProcessRunner processes, string repository, string directory)
{
    public const string Ready = "factory:ready", Building = "factory:building", Done = "factory:done", Parked = "factory:parked";
    private static readonly string[] TrustedAuthors = ["OWNER", "MEMBER", "COLLABORATOR"];

    public sealed record Issue(int Number, string Title, string Body, bool Trusted);

    private async Task<string> CallAsync(string method, string path, object? body = null)
    {
        List<string> args = ["api", "-X", method, path.StartsWith('/') ? path : $"repos/{repository}/{path}"];
        if (body is not null) args.AddRange(["--input", "-"]);
        var result = await processes.RunAsync("gh", args, directory, body is null ? null : JsonSerializer.Serialize(body), scrubSecrets: false);
        return result.Ok ? result.StdOut : throw new InvalidOperationException($"GitHub {method} {path} failed: {result.Combined.Trim()}");
    }

    public async Task<IReadOnlyList<Issue>> ListAsync(string label)
    {
        var json = await CallAsync("GET", $"issues?state=open&labels={Uri.EscapeDataString(label)}&sort=created&direction=asc&per_page=100");
        return JsonDocument.Parse(json).RootElement.EnumerateArray()
            .Where(i => !i.TryGetProperty("pull_request", out _))
            .Select(i => new Issue(i.GetProperty("number").GetInt32(), i.GetProperty("title").GetString() ?? "", i.GetProperty("body").GetString() ?? "",
                // Anyone may open an issue on a public repository, and its text ends up in a prompt.
                TrustedAuthors.Contains(i.GetProperty("author_association").GetString())
                || i.GetProperty("user").GetProperty("login").GetString() == "github-actions[bot]"))
            .ToList();
    }

    /// <summary>Creates the four labels on first use, so a person has something to click.</summary>
    public async Task EnsureLabelsAsync()
    {
        var known = JsonDocument.Parse(await CallAsync("GET", "labels?per_page=100")).RootElement.EnumerateArray()
            .Select(l => l.GetProperty("name").GetString()).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, color, description) in new[]
        {
            (Ready, "0E8A16", "Build this"), (Building, "FBCA04", "A session is on it"),
            (Done, "5319E7", "Finished by the factory"), (Parked, "D93F0B", "Stopped; the last comment says why"),
        })
            if (!known.Contains(name)) await CallAsync("POST", "labels", new { name, color, description });
    }

    public async Task MoveAsync(int issue, string from, string to)
    {
        await CallAsync("POST", $"issues/{issue}/labels", new { labels = new[] { to } });
        try { await CallAsync("DELETE", $"issues/{issue}/labels/{Uri.EscapeDataString(from)}"); }
        catch (InvalidOperationException) { /* Someone removed the label first; the new one is what counts. */ }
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
        foreach (var label in new[] { Ready, Building, Parked })
            if ((await ListAsync(label)).FirstOrDefault(i => i.Title == title) is { } known)
            {
                await CommentAsync(known.Number, $"Seen again.\n\n{body}");
                return known.Number;
            }
        return await OpenIssueAsync(title, body, Ready);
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
    private static string Cut(string text) =>
        $"{(text.Length <= 60_000 ? text : text[..60_000] + "\n\n(cut)")}\n\n---\n_Generated by the software factory with [Claude Code](https://claude.ai/code)_";
}
