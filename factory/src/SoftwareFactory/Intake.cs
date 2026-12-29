using System.Globalization;

namespace SoftwareFactory;

/// <summary>Takes stories from GitHub and Jira, has them rated, and puts them in the queue with a risk and a priority.</summary>
public sealed class Intake(Policy policy, PromptBook prompts, IAgent agent, GitHub github, Jira? jira, string root, Action<string> log)
{
    private const int StoryLength = 4000;

    public async Task RunAsync(CancellationToken ct)
    {
        await github.EnsureLabelsAsync();
        // GitHub needs a moment before a new issue shows up under its label, so the copies are added by hand.
        var copied = await CopyFromJiraAsync(ct);
        var waiting = (await github.ListAsync(GitHub.Inbox)).UnionBy(copied, i => i.Number).ToList();
        foreach (var stranger in waiting.Where(i => !i.Trusted)) await github.TurnAwayAsync(stranger, GitHub.Inbox);

        var stories = waiting.Where(i => i.Trusted).Take(policy.Intake.MaxStories).ToList();
        if (stories.Count == 0) { log("The inbox is empty."); return; }
        var queued = (await github.ListAsync(GitHub.Ready)).Concat(await github.ListAsync(GitHub.Building)).Concat(await github.ListAsync(GitHub.Parked)).ToList();

        var ledger = new Ledger(new WorkItem("intake", "Intake", ""), log);
        var ratings = (await new Crew(policy, prompts, agent, ledger).AskAsync<Ratings>("intake", root, new Dictionary<string, string>
        {
            ["stories"] = string.Join('\n', stories.Select(s => $"<story number=\"{s.Number}\" waitingSince=\"{s.CreatedAt:yyyy-MM-dd}\">\n# {s.Title}\n\n{Short(s.Body)}\n</story>")),
            ["queue"] = queued.Count == 0 ? "Nothing." : string.Join('\n', queued.Select(q => $"- {q.Number}: {q.Title}")),
            ["guarded"] = string.Join(", ", policy.Paths.Guarded),
        }, ct)).Items.DistinctBy(r => r.Story).ToDictionary(r => r.Story);

        foreach (var story in stories)
        {
            if (!ratings.TryGetValue(story.Number, out var rating)) { log($"#{story.Number} was not rated and stays in the inbox."); continue; }
            // The original must exist and must not itself be called a duplicate, or both could be closed.
            var original = queued.Concat(stories).FirstOrDefault(i => i.Number == rating.DuplicateOf && i.Number != story.Number);
            if (original is not null && (ratings.GetValueOrDefault(original.Number)?.DuplicateOf ?? 0) == 0) await CloseDuplicateAsync(story, original, rating);
            else await QueueAsync(story, rating);
        }
    }

    private async Task QueueAsync(GitHub.Issue story, Rating rating)
    {
        // A label that a person put on beforehand is a decision, not a suggestion.
        var priority = story.Priority ?? Priority.Of(rating, policy.Intake);
        var risk = story.Risk ?? rating.Risk;
        await github.AddLabelsAsync(story.Number, GitHub.RiskLabel(risk), $"{Priority.Label}{priority}");
        await github.CommentAsync(story.Number, string.Create(CultureInfo.InvariantCulture, $"""
            **Priority {priority}, {risk.ToString().ToLowerInvariant()} risk.** {rating.Reason}

            | Kind | Harms now | Value | Urgency | Risk reduction | Effort | Score |
            | --- | --- | ---: | ---: | ---: | ---: | ---: |
            | {rating.Kind.ToString().ToLowerInvariant()} | {(rating.HarmsNow ? "yes" : "no")} | {rating.Value} | {rating.Urgency} | {rating.RiskReduction} | {rating.Effort} | {Priority.Score(rating):0.0} |

            The score is (value + urgency + risk reduction) / effort. An incident, or code that does harm today, goes first whatever its score. Priority decides when this is built, risk how carefully. To overrule either, change its label.
            """));
        await github.MoveAsync(story.Number, GitHub.Inbox, GitHub.Ready);
        log(string.Create(CultureInfo.InvariantCulture, $"#{story.Number} priority {priority}, {risk} risk, score {Priority.Score(rating):0.0}: {story.Title}"));
    }

    private async Task CloseDuplicateAsync(GitHub.Issue story, GitHub.Issue original, Rating rating)
    {
        await github.CommentAsync(story.Number, $"Closed as a duplicate of #{original.Number}. {rating.Reason}\n\nIf that is wrong, reopen it and label it `{GitHub.Ready}`.");
        await github.MoveAsync(story.Number, GitHub.Inbox, GitHub.Done);
        await github.CloseAsync(story.Number, completed: false);
        await github.AnswerInJiraAsync(jira, story, $"Closed as a duplicate of \"{original.Title}\".", log);
        log($"#{story.Number} duplicates #{original.Number}: {story.Title}");
    }

    private async Task<IReadOnlyList<GitHub.Issue>> CopyFromJiraAsync(CancellationToken ct)
    {
        if (jira is null) return [];
        // A story can name customers or hold plans. Copying it to a public repository publishes it.
        if (!policy.Intake.CopyJiraToPublicRepository && await github.IsPublicAsync())
        {
            log("Jira was not read: this repository is public, and a copied story would be too. See copyJiraToPublicRepository in policy.json.");
            return [];
        }
        var known = (await github.ListAsync(GitHub.FromJira, state: "all")).Select(i => Jira.KeyIn(i.Body)).OfType<string>().ToHashSet();
        List<GitHub.Issue> copied = [];
        foreach (var story in await jira.FindNewAsync(known, policy.Intake.MaxStories, ct))
        {
            var body = $"{story.Body}\n\nFrom Jira: [{story.Key}]({story.Url})\n{Jira.Mark(story.Key)}";
            var number = await github.OpenIssueAsync(story.Title, body, GitHub.Inbox, GitHub.FromJira);
            copied.Add(new GitHub.Issue(number, story.Title, body, Trusted: true, [GitHub.Inbox, GitHub.FromJira], DateTimeOffset.UtcNow));
            log($"#{number} copied from Jira {story.Key}: {story.Title}");
        }
        return copied;
    }

    private static string Short(string text) => text.Length <= StoryLength ? text : text[..StoryLength] + "\n(cut)";
}
