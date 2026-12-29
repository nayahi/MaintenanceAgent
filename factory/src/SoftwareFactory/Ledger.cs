using System.Globalization;
using System.Text;
using System.Text.Json;

namespace SoftwareFactory;

public sealed record StageEvent(string Stage, string Actor, string Outcome, decimal CostUsd, double Seconds);
public sealed record DecisionRecord(string Question, string Choice, string Rationale, double? Confidence, bool Reversible, string DecidedBy, string Consequences);
public sealed record RunRecord(string Id, string Title, DateTimeOffset StartedAt, string Outcome, string Detail, string Risk, int Failures,
    decimal CostUsd, double Minutes, IReadOnlyList<StageEvent> Events, IReadOnlyList<DecisionRecord> Decisions, IReadOnlyList<DesignChoice>? Design = null);

/// <summary>
/// What happened, who decided, what it cost. Held in memory while a builder can still run, because it also
/// holds the hidden scenarios; written next to the code once the builders are done.
/// </summary>
public sealed class Ledger(WorkItem item, Action<string> log, LiveFile? live = null)
{
    private readonly DateTimeOffset _start = DateTimeOffset.UtcNow;
    private readonly List<StageEvent> _events = [];
    private readonly List<DecisionRecord> _decisions = [];

    public decimal CostUsd => _events.Sum(e => e.CostUsd);
    public IReadOnlyList<DecisionRecord> Decisions => _decisions;
    public IReadOnlyList<DesignChoice> Design { get; set; } = [];
    public Dictionary<string, string> Documents { get; } = [];

    public void Begin(string stage, string actor) => Show(stage, actor);

    public void Add(string stage, string actor, string outcome, decimal cost = 0, TimeSpan took = default)
    {
        _events.Add(new StageEvent(stage, actor, outcome, cost, Math.Round(took.TotalSeconds, 1)));
        Show(null, null);
        log(string.Create(CultureInfo.InvariantCulture, $"[{item.Id}] {stage,-9} {actor,-8} {outcome}  (${cost:0.00}, total ${CostUsd:0.00})"));
    }

    public void Add(DecisionRecord decision)
    {
        _decisions.Add(decision);
        log($"[{item.Id}] decision  {decision.DecidedBy}: {decision.Question} -> {decision.Choice}");
    }

    private void Show(string? stage, string? actor) => live?.Write(new LiveRun(item.Id, item.Title, _start, stage, actor, DateTimeOffset.UtcNow,
        // Outcomes stay out: they can describe the hidden exam, and a builder that is still working could read this file.
        CostUsd, _events.Select(e => e with { Outcome = "" }).ToList(), Environment.ProcessId));

    public string DecisionsAsText() => _decisions.Count == 0 ? "None."
        : string.Join('\n', _decisions.Select(d => $"- {d.Question}\n  Decided: {d.Choice}. {d.Rationale}"));

    public RunRecord Close(string outcome, string detail, Risk risk, int failures) => new(item.Id, item.Title, _start, outcome, detail,
        risk.ToString().ToLowerInvariant(), failures, CostUsd, Math.Round((DateTimeOffset.UtcNow - _start).TotalMinutes, 1), _events, _decisions, Design);

    public void Write(string directory, RunRecord record)
    {
        Directory.CreateDirectory(directory);
        File.WriteAllText(Path.Combine(directory, "run.json"), JsonSerializer.Serialize(record, Json.Options) + "\n");
        File.WriteAllText(Path.Combine(directory, "report.md"), Report(record));
        foreach (var (name, content) in Documents)
            File.WriteAllText(Path.Combine(directory, name), content.TrimEnd() + "\n");
    }

    public static string Report(RunRecord run)
    {
        var text = new StringBuilder();
        text.AppendLine($"# {run.Title}\n");
        text.AppendLine(CultureInfo.InvariantCulture, $"**{run.Outcome}** · risk {run.Risk} · {run.Failures} rejected attempt(s) · {run.Minutes:0.0} min · ${run.CostUsd:0.00} at API list price\n");
        if (run.Detail.Length > 0) text.AppendLine(run.Detail + "\n");
        if (run.Design is { Count: > 0 })
        {
            text.AppendLine("## Design\n\n| Problem | Pattern | Why | Simpler option |\n| --- | --- | --- | --- |");
            foreach (var d in run.Design) text.AppendLine($"| {Cell(d.Problem)} | {Cell(d.Pattern)} | {Cell(d.Why)} | {Cell(d.Simpler)} |");
            text.AppendLine();
        }
        text.AppendLine("## Decisions made without a human\n");
        if (run.Decisions.Count == 0) text.AppendLine("None were needed.");
        foreach (var d in run.Decisions)
        {
            text.AppendLine(CultureInfo.InvariantCulture, $"### {d.Question}\n\n**{d.Choice}** ({d.DecidedBy}, {(d.Confidence is { } c ? $"confidence {c.ToString("0.00", CultureInfo.InvariantCulture)}" : "confidence not rated")}, {(d.Reversible ? "reversible" : "not reversible")})\n");
            text.AppendLine($"{d.Rationale}\n\nConsequences: {d.Consequences}\n");
        }
        text.AppendLine("## Stages\n\n| Stage | Actor | Outcome | Cost | Seconds |\n| --- | --- | --- | ---: | ---: |");
        foreach (var e in run.Events)
            text.AppendLine(CultureInfo.InvariantCulture, $"| {e.Stage} | {e.Actor} | {Cell(e.Outcome)} | ${e.CostUsd:0.00} | {e.Seconds:0} |");
        return text.ToString();
    }

    private static string Cell(string text) => text.ReplaceLineEndings(" ").Replace("|", "\\|");

    public static string BuiltIn(string repository) => Path.Combine(repository, "factory", "ledger");
    public static string UnfinishedIn(string repository) => Path.Combine(repository, ".factory", "unfinished");

    /// <summary>Every run this checkout knows about: the finished ones came with the code, the others ran on this machine.</summary>
    public static IReadOnlyList<RunRecord> History(string repository) =>
        LoadAll(BuiltIn(repository)).Concat(LoadAll(UnfinishedIn(repository))).OrderBy(r => r.StartedAt).ToList();

    private static IReadOnlyList<RunRecord> LoadAll(string root) => !Directory.Exists(root) ? []
        : Directory.EnumerateFiles(root, "run.json", SearchOption.AllDirectories)
            .Select(f => JsonSerializer.Deserialize<RunRecord>(File.ReadAllText(f), Json.Options)!)
            .OrderBy(r => r.StartedAt).ToList();
}
