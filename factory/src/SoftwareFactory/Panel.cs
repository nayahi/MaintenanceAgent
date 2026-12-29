using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace SoftwareFactory;

/// <summary>
/// The signal panel: every story, its risk, its place in line and what became of it. It holds no data of its own.
/// GitHub labels say where a story stands and the factory's run records say how it went, so nothing can disagree.
/// </summary>
public static class Panel
{
    private const string Header = "X-Factory-Panel";

    public sealed record NewStory(string Title, string Body);
    public sealed record Change(string? Priority, string? Risk, string? State, string? Answer = null);

    public static async Task<int> RunAsync(GitHub github, Func<CancellationToken, Task> intake, IntakeRules rules, string root, int port, CancellationToken ct)
    {
        await using var app = Build(github, intake, rules, root, port);
        await app.StartAsync(ct);
        Console.WriteLine($"The signal panel is at http://localhost:{port}. Press Ctrl+C to stop it.");
        await app.WaitForShutdownAsync(ct);
        return 0;
    }

    public static WebApplication Build(GitHub github, Func<CancellationToken, Task> intake, IntakeRules rules, string root, int port)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        // It acts with the GitHub login of whoever started it, so it listens on this machine only.
        builder.WebHost.ConfigureKestrel(o => o.ListenLocalhostOrLoopback(port));
        var app = builder.Build();
        app.Use(GuardAsync);

        var oneAtATime = new SemaphoreSlim(1);
        app.MapGet("/", () => Results.Stream(typeof(Panel).Assembly.GetManifestResourceStream("panel.html")!, "text/html; charset=utf-8"));
        app.MapGet("/api/signals", () => ReadAsync(github, rules, root));
        app.MapGet("/api/live", () => LiveFile.ReadAll(root));
        app.MapPost("/api/signals", async (NewStory story) => string.IsNullOrWhiteSpace(story.Title) ? Results.BadRequest("Give the story a title.")
            : Results.Ok(await github.OpenIssueAsync(story.Title.Trim(), story.Body.Trim(), GitHub.Inbox)));
        app.MapPost("/api/signals/{number:int}", (int number, Change change) => ApplyAsync(github, rules, number, change));
        app.MapPost("/api/intake", async (CancellationToken ct) =>
        {
            if (!await oneAtATime.WaitAsync(0, ct)) return Results.Conflict("The inbox is already being rated.");
            try { await intake(ct); return Results.NoContent(); }
            finally { oneAtATime.Release(); }
        });
        return app;
    }

    private static void ListenLocalhostOrLoopback(this Microsoft.AspNetCore.Server.Kestrel.Core.KestrelServerOptions options, int port)
    {
        // Port 0 asks for any free port, which only works for one address at a time.
        if (port == 0) options.Listen(System.Net.IPAddress.Loopback, 0); else options.ListenLocalhost(port);
    }

    /// <summary>Another website open in the same browser can reach localhost. It can neither fake the host name nor send the header.</summary>
    private static async Task GuardAsync(HttpContext context, RequestDelegate next)
    {
        var fromHere = context.Request.Host.Host is "localhost" or "127.0.0.1" or "[::1]";
        if (!fromHere || !HttpMethods.IsGet(context.Request.Method) && !context.Request.Headers.ContainsKey(Header))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }
        context.Response.Headers.ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'; script-src 'unsafe-inline'; connect-src 'self'; frame-ancestors 'none'; base-uri 'none'";
        context.Response.Headers.CacheControl = "no-store";
        try { await next(context); }
        catch (Exception ex) when (ex is InvalidOperationException or ParkException)
        {
            context.Response.StatusCode = StatusCodes.Status502BadGateway;
            await context.Response.WriteAsync(ex.Message);
        }
    }

    private static async Task<object> ReadAsync(GitHub github, IntakeRules rules, string root)
    {
        var notes = await github.LastNotesAsync();
        var now = DateTimeOffset.UtcNow;
        List<object> signals = [];
        foreach (var state in new[] { GitHub.Inbox, GitHub.Ready, GitHub.Building, GitHub.Parked })
            foreach (var i in await github.ListAsync(state))
                signals.Add(new
                {
                    i.Number, i.Title, i.Trusted, State = state.Split(':')[1], i.Priority, Risk = i.Risk?.ToString().ToLowerInvariant(),
                    Today = Priority.Today(i.Priority ?? Priority.Unrated, i.CreatedAt, now, rules),
                    Source = Jira.KeyIn(i.Body) ?? "GitHub", i.CreatedAt, Url = github.UrlOf(i.Number), Note = notes.GetValueOrDefault(i.Number),
                });
        return new { github.Repository, Priorities = rules.Bands.Count + 1, Signals = signals, Runs = Ledger.History(root) };
    }

    private static async Task<IResult> ApplyAsync(GitHub github, IntakeRules rules, int number, Change change)
    {
        // Only these exact labels can be set, so a request cannot put any other text on an issue.
        var priorities = Enumerable.Range(1, rules.Bands.Count + 1).Select(n => n.ToString(System.Globalization.CultureInfo.InvariantCulture));
        string[] risks = ["low", "medium", "high"], states = ["inbox", "ready", "parked"];
        if (change.Priority is { } p && !priorities.Contains(p) || change.Risk is { } r && !risks.Contains(r) || change.State is { } s && !states.Contains(s))
            return Results.BadRequest("Unknown value.");
        // First, because a story that is back in line can be picked up at any moment.
        if (!string.IsNullOrWhiteSpace(change.Answer)) await github.AnswerAsync(number, change.Answer);
        if (change.Priority is not null) await github.ReplaceLabelAsync(number, Priority.Label, change.Priority);
        if (change.Risk is not null) await github.ReplaceLabelAsync(number, "risk:", change.Risk);
        // Being sent back to the inbox asks for a new opinion, so the old one must not stand in its way.
        if (change.State == "inbox") foreach (var family in new[] { Priority.Label, "risk:" }) await github.ReplaceLabelAsync(number, family, null);
        if (change.State is not null) await github.ReplaceLabelAsync(number, "factory:", change.State);
        return Results.NoContent();
    }
}
