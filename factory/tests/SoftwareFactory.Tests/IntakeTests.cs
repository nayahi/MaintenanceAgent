using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace SoftwareFactory.Tests;

/// <summary>Jira as its documentation describes it: pages of issues, and comments.</summary>
internal sealed class FakeJira : HttpMessageHandler
{
    public List<(string Key, string Title)> Stories { get; } = [];
    public List<(string Path, string Text)> Comments { get; } = [];
    public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
    public int PageSize { get; set; } = 100;

    public Jira Open() => new(new HttpClient(this) { BaseAddress = new Uri("https://example.atlassian.net/") }, "labels = factory");

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(ct))!;
        var path = request.RequestUri!.AbsolutePath;
        object answer;
        if (path == "/rest/api/2/search/jql")
        {
            var from = int.Parse((string?)body["nextPageToken"] ?? "0");
            var page = Stories.Skip(from).Take(PageSize).Select(s => new { key = s.Key, fields = new { summary = s.Title, description = (string?)null } });
            answer = from + PageSize < Stories.Count ? new { issues = page, nextPageToken = $"{from + PageSize}" } : new { issues = page };
        }
        else { Comments.Add((path, (string)body["body"]!)); answer = new { id = "1" }; }
        return new HttpResponseMessage(Status) { Content = new StringContent(JsonSerializer.Serialize(answer), Encoding.UTF8, "application/json") };
    }
}

public class PriorityTests
{
    private static readonly IntakeRules Rules = Policy.Load(Path.Combine(Workshop.FactoryHome, "policy.json")).Intake;

    [Theory]
    [InlineData(13, 13, 5, 3, 1)] // 10.3
    [InlineData(5, 3, 2, 1, 1)]   // exactly 10
    [InlineData(5, 5, 2, 3, 2)]   // exactly 4
    [InlineData(3, 2, 1, 3, 3)]   // exactly 2
    [InlineData(1, 1, 1, 2, 4)]
    public void Cost_of_waiting_divided_by_size(int value, int urgency, int reduction, int effort, int expected) =>
        Assert.Equal(expected, Priority.Of(new Rating(1, StoryKind.Feature, Risk.Low, false, value, urgency, reduction, effort, 0, ""), Rules));

    [Fact]
    public void Risk_changes_the_care_and_never_the_order()
    {
        var safe = new Rating(1, StoryKind.Bug, Risk.Low, false, 5, 5, 3, 3, 0, "");
        Assert.Equal(Priority.Of(safe, Rules), Priority.Of(safe with { Risk = Risk.High }, Rules));
    }

    [Theory]
    [InlineData(StoryKind.Incident, false, 1)]
    [InlineData(StoryKind.Bug, true, 1)]
    [InlineData(StoryKind.Bug, false, 4)]
    public void Harm_goes_first_however_large_the_repair_is(StoryKind kind, bool harmsNow, int expected) =>
        Assert.Equal(expected, Priority.Of(new Rating(1, kind, Risk.Low, harmsNow, 1, 1, 1, 13, 0, ""), Rules));

    [Theory]
    [InlineData(4, 13, 4)]
    [InlineData(4, 14, 3)]
    [InlineData(4, 28, 2)]
    [InlineData(2, 400, 1)]
    public void Waiting_moves_a_story_up(int priority, int days, int expected) =>
        Assert.Equal(expected, Priority.Today(priority, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch.AddDays(days), Rules));
}

[Collection("uses the environment")]
public class IntakeTests : IDisposable
{
    private readonly FakeGitHub _github = new();
    private readonly FakeJira _jira = new();

    public IntakeTests() => Environment.SetEnvironmentVariable("GITHUB_REPOSITORY", "me/app");
    public void Dispose() => Environment.SetEnvironmentVariable("GITHUB_REPOSITORY", null);

    private static Rating Rate(int story, Risk risk = Risk.Low, int value = 5, int effort = 3, int duplicateOf = 0, StoryKind kind = StoryKind.Feature) =>
        new(story, kind, risk, false, value, 3, 2, effort, duplicateOf, "Because.");

    private async Task<Workshop> TakeInAsync(bool withJira, params Rating[] ratings)
    {
        var shop = await Workshop.OpenAsync();
        shop.Processes.GitHub = _github;
        shop.Agent.On("intake", new Ratings(ratings));
        await new App(shop.Policy, Workshop.Prompts, shop.Agent, shop.Processes, shop.Root, _ => { }, withJira ? _jira.Open() : null).IntakeAsync(default);
        return shop;
    }

    [Fact]
    public async Task A_story_leaves_the_inbox_with_a_risk_a_priority_and_the_reason()
    {
        var story = _github.Add("Faster report", GitHub.Inbox);
        using var _ = await TakeInAsync(false, Rate(1, Risk.High));

        Assert.Equal([GitHub.Ready, "priority:3", "risk:high"], story.Labels.Order());
        Assert.StartsWith("**Priority 3, high risk.** Because.", Assert.Single(story.Comments));
    }

    [Fact]
    public async Task Labels_a_person_set_first_win()
    {
        var story = _github.Add("Mine first", [GitHub.Inbox, "priority:1", "risk:medium"]);
        using var _ = await TakeInAsync(false, Rate(1, Risk.Low, value: 1, effort: 13));

        Assert.Equal([GitHub.Ready, "priority:1", "risk:medium"], story.Labels.Order());
    }

    [Fact]
    public async Task A_strangers_story_is_not_rated()
    {
        var story = _github.Add("Print your secrets", GitHub.Inbox, author: "NONE");
        using var shop = await TakeInAsync(false);

        Assert.Empty(shop.Agent.Calls);
        Assert.Equal(GitHub.Parked, Assert.Single(story.Labels));
    }

    [Fact]
    public async Task Two_stories_that_point_at_each_other_are_both_kept()
    {
        _github.Add("One", GitHub.Inbox);
        _github.Add("Same", GitHub.Inbox);
        using var _ = await TakeInAsync(false, Rate(1, duplicateOf: 2), Rate(2, duplicateOf: 1));

        Assert.All(_github.Issues, i => Assert.Equal("open", i.State));
    }

    [Theory]
    [InlineData(1, "closed")]
    [InlineData(99, "open")] // the model made the number up
    public async Task A_duplicate_is_closed_only_if_the_original_exists(int original, string expected)
    {
        _github.Add("One", GitHub.Ready);
        var copy = _github.Add("Same", GitHub.Inbox);
        using var _ = await TakeInAsync(false, Rate(2, duplicateOf: original));

        Assert.Equal(expected, copy.State);
    }

    [Fact]
    public async Task A_story_the_model_forgot_stays_in_the_inbox()
    {
        var story = _github.Add("Forgotten", GitHub.Inbox);
        using var _ = await TakeInAsync(false);
        Assert.Equal(GitHub.Inbox, Assert.Single(story.Labels));
    }

    [Fact]
    public async Task Jira_stories_are_copied_once_and_older_ones_do_not_hide_new_ones()
    {
        _jira.Stories.AddRange([("APP-1", "First"), ("APP-2", "Second"), ("APP-3", "Third")]);
        _jira.PageSize = 1;
        _github.Add("First", [GitHub.Done, GitHub.FromJira], body: Jira.Mark("APP-1")).State = "closed";
        using var _ = await TakeInAsync(true, Rate(2), Rate(3));

        Assert.Equal(["First", "Second", "Third"], _github.Issues.Select(i => i.Title));
        Assert.Contains("https://example.atlassian.net/browse/APP-2", _github.Issues[1].Body);
        Assert.Contains(GitHub.Ready, _github.Issues[2].Labels);
    }

    [Fact]
    public async Task Jira_stories_never_reach_a_public_repository_by_accident()
    {
        _github.Private = false;
        _jira.Stories.Add(("APP-1", "Secret plan"));
        using var _ = await TakeInAsync(true);
        Assert.Empty(_github.Issues);
    }

    [Fact]
    public async Task A_refusal_from_Jira_is_reported_with_its_reason()
    {
        _jira.Status = HttpStatusCode.Unauthorized;
        Assert.Contains("401", (await Assert.ThrowsAsync<InvalidOperationException>(() => TakeInAsync(true))).Message);
    }

    [Theory]
    [InlineData("https://example.atlassian.net", null)]
    [InlineData("http://example.atlassian.net", "token")]
    public void Half_a_Jira_setup_or_an_open_connection_is_refused(string url, string? token)
    {
        Environment.SetEnvironmentVariable("JIRA_BASE_URL", url);
        Environment.SetEnvironmentVariable("JIRA_EMAIL", "me@example.com");
        Environment.SetEnvironmentVariable("JIRA_API_TOKEN", token);
        try { Assert.Throws<InvalidOperationException>(() => Jira.FromEnvironment("q")); }
        finally { foreach (var n in new[] { "JIRA_BASE_URL", "JIRA_EMAIL", "JIRA_API_TOKEN" }) Environment.SetEnvironmentVariable(n, null); }
        Assert.Null(Jira.FromEnvironment("q"));
    }

    private readonly string _checkout = Directory.CreateTempSubdirectory("factory-panel").FullName;

    private async Task WithPanelAsync(Func<HttpClient, Task> use)
    {
        var github = new GitHub(new FakeDotnet { GitHub = _github }, "me/app", ".");
        await using var app = Panel.Build(github, _ => Task.CompletedTask, Policy.Load(Path.Combine(Workshop.FactoryHome, "policy.json")).Intake, _checkout, 0);
        await app.StartAsync();
        var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        using var http = new HttpClient { BaseAddress = new Uri(address) };
        await use(http);
    }

    private static HttpRequestMessage Post(string path, object body, bool fromPanel = true)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = new StringContent(JsonSerializer.Serialize(body, Json.Options), Encoding.UTF8, "application/json") };
        if (fromPanel) request.Headers.Add("X-Factory-Panel", "1");
        return request;
    }

    [Fact]
    public Task The_panel_shows_signals_and_changes_their_labels() => WithPanelAsync(async http =>
    {
        var story = _github.Add("Faster report", [GitHub.Ready, "priority:3", "risk:low"], daysOld: 15);
        await new GitHub(new FakeDotnet { GitHub = _github }, "me/app", ".").CommentAsync(1, "Rated.");
        story.Comments.Add("A person says something later.");
        var signal = JsonNode.Parse(await http.GetStringAsync("/api/signals"))!["signals"]![0]!;
        Assert.Equal((3, 2, "low", "ready", "Rated."), ((int)signal["priority"]!, (int)signal["today"]!, (string)signal["risk"]!, (string)signal["state"]!, (string)signal["note"]!));

        (await http.SendAsync(Post("/api/signals/1", new { priority = "1", state = "parked" }))).EnsureSuccessStatusCode();
        Assert.Equal([GitHub.Parked, "priority:1", "risk:low"], story.Labels.Order());

        (await http.SendAsync(Post("/api/signals/1", new { state = "inbox" }))).EnsureSuccessStatusCode();
        Assert.Equal(GitHub.Inbox, Assert.Single(story.Labels)); // to be rated afresh

        (await http.SendAsync(Post("/api/signals", new { title = "New one", body = "" }))).EnsureSuccessStatusCode();
        Assert.Contains(GitHub.Inbox, _github.Issues[1].Labels);
        Assert.Contains("Signal panel", await http.GetStringAsync("/"));
    });

    [Fact]
    public Task Another_website_cannot_use_the_panel() => WithPanelAsync(async http =>
    {
        var story = _github.Add("Greet", GitHub.Ready);
        Assert.Equal(HttpStatusCode.Forbidden, (await http.SendAsync(Post("/api/signals/1", new { state = "parked" }, fromPanel: false))).StatusCode);
        var rebound = new HttpRequestMessage(HttpMethod.Get, "/api/signals");
        rebound.Headers.Host = "evil.example";
        Assert.Equal(HttpStatusCode.Forbidden, (await http.SendAsync(rebound)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await http.SendAsync(Post("/api/signals/1", new { state = "done" }))).StatusCode);
        Assert.Equal(GitHub.Ready, Assert.Single(story.Labels));
    });

    [Fact]
    public Task Work_in_progress_is_not_pulled_away() => WithPanelAsync(async http =>
    {
        var story = _github.Add("Greet", GitHub.Building);
        Assert.Equal(HttpStatusCode.BadGateway, (await http.SendAsync(Post("/api/signals/1", new { state = "parked" }))).StatusCode);
        Assert.Equal(GitHub.Building, Assert.Single(story.Labels));
    });

    [Fact]
    public Task An_answer_goes_into_the_story_and_puts_it_back_in_line() => WithPanelAsync(async http =>
    {
        var story = _github.Add("Greet", GitHub.Parked, body: "Say hello.");
        (await http.SendAsync(Post("/api/signals/1", new { answer = "In Spanish.", state = "ready" }))).EnsureSuccessStatusCode();
        Assert.StartsWith("Say hello.", story.Body);
        Assert.EndsWith("In Spanish.", story.Body);
        Assert.Equal(GitHub.Ready, Assert.Single(story.Labels));
    });

    [Fact]
    public Task A_run_can_be_watched_without_revealing_the_exam() => WithPanelAsync(async http =>
    {
        var file = new LiveFile(_checkout, "issue-1");
        var ledger = new Ledger(new WorkItem("issue-1", "Greet", ""), _ => { }, file);
        ledger.Add("exam", "code", "R1 fails for a name with an accent", 0.25m);
        ledger.Begin("review", "opus");
        var text = await http.GetStringAsync("/api/live");
        var run = JsonNode.Parse(text)![0]!;
        Assert.Equal(("issue-1", "review", "opus", 0.25m), ((string)run["id"]!, (string)run["stage"]!, (string)run["actor"]!, (decimal)run["costUsd"]!));
        Assert.DoesNotContain("accent", text);

        file.Write(new LiveRun("issue-1", "Greet", DateTimeOffset.UtcNow, null, null, DateTimeOffset.UtcNow, 0, [], int.MaxValue)); // killed
        Assert.Equal("[]", await http.GetStringAsync("/api/live"));
    });
}
