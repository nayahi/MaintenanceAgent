using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace SoftwareFactory;

public static class Json
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };
}

/// <param name="AtLeast">The risk already established for this item. Later stages may raise it, never lower it.</param>
public sealed record WorkItem(string Id, string Title, string Body, bool MaySplit = true, Risk AtLeast = Risk.Low);

public enum Risk { Low, Medium, High }
public enum TriageVerdict { Build, Wayfind, Reject }
public enum ScenarioStatus { Pass, Fail, Unverifiable, Invalid }
public enum ReviewVerdict { Approve, Changes }
public enum Severity { Important, Nit }
public enum StoryKind { Incident, Bug, Feature, Chore }

public sealed record Question(string Text, IReadOnlyList<string> Options);
public sealed record Triage(TriageVerdict Verdict, string Reason, Risk Risk, IReadOnlyList<Question> Questions);
public sealed record Ruling(int Question, string Choice, string Rationale, double Confidence, bool Reversible, string HardStop, string Consequences);
public sealed record Rulings(IReadOnlyList<Ruling> Items);
public sealed record Requirement(string Id, string Text);
public sealed record Spec(string Summary, IReadOnlyList<Requirement> Requirements, IReadOnlyList<string> OutOfScope, IReadOnlyList<string> Concerns, IReadOnlyList<Question> Questions);
public sealed record Scenario(string Id, string RequirementId, string Title, string Given, string When, string Then);
public sealed record Holdouts(IReadOnlyList<Scenario> Scenarios);
public sealed record Slice(string Title, string Goal, IReadOnlyList<string> RequirementIds);
/// <summary>One choice of structure: the pressure behind it, the pattern ("none" is a fine answer) and the plainer option it was weighed against.</summary>
public sealed record DesignChoice(string Problem, string Pattern, string Why, string Simpler);
public sealed record Plan(string Approach, IReadOnlyList<DesignChoice> Design, IReadOnlyList<string> Rejected, IReadOnlyList<string> Risks, IReadOnlyList<Slice> Slices, IReadOnlyList<Question> Questions);
public sealed record Rebuttal(string Finding, string Reason);
public sealed record BuildReport(string Summary, IReadOnlyList<Rebuttal> Rebuttals, IReadOnlyList<Question> Assumptions);
public sealed record ScenarioResult(string Id, ScenarioStatus Status, string Observed);
public sealed record Verification(IReadOnlyList<ScenarioResult> Results);
public sealed record Finding(Severity Severity, string File, string Problem, string Fix);
public sealed record Review(ReviewVerdict Verdict, string Summary, IReadOnlyList<Finding> Findings);
public sealed record MapTicket(string Title, Question Question);
public sealed record WayMap(string Destination, IReadOnlyList<MapTicket> Tickets, IReadOnlyList<string> OutOfScope);
public sealed record ChildItem(string Title, string Body);
public sealed record Route(IReadOnlyList<ChildItem> Items);
public sealed record Rating(int Story, StoryKind Kind, Risk Risk, bool HarmsNow, int Value, int Urgency, int RiskReduction, int Effort, int DuplicateOf, string Reason);
public sealed record Ratings(IReadOnlyList<Rating> Items);
public sealed record Proposal(string Title, string Evidence, string Change);
public sealed record Retro(string Summary, IReadOnlyList<Proposal> Proposals);

/// <summary>Builds strict JSON Schemas, so a stage's reply is a typed value and never prose to be guessed at.</summary>
public static class Schema
{
    private static JsonObject Text() => new() { ["type"] = "string" };
    private static JsonObject Rule() => Obj(("question", Integer()), ("choice", Text()), ("rationale", Text()),
        ("confidence", Number()), ("reversible", Flag()), ("hardStop", OneOf("none", "credential", "payment", "legal", "irreversibleExternal")), ("consequences", Text()));
    private static JsonObject Flag() => new() { ["type"] = "boolean" };
    private static JsonObject Number() => new() { ["type"] = "number" };
    private static JsonObject Integer() => new() { ["type"] = "integer" };
    private static JsonObject Score() => new() { ["type"] = "integer", ["enum"] = new JsonArray(1, 2, 3, 5, 8, 13) };
    private static JsonObject List(JsonObject item) => new() { ["type"] = "array", ["items"] = item };
    private static JsonObject OneOf(params string[] values) =>
        new() { ["type"] = "string", ["enum"] = new JsonArray(values.Select(v => (JsonNode)v).ToArray()) };
    private static JsonObject OneOf<T>() where T : struct, Enum =>
        OneOf(Enum.GetNames<T>().Select(JsonNamingPolicy.CamelCase.ConvertName).ToArray());
    private static JsonObject Obj(params (string Name, JsonObject Type)[] fields) => new()
    {
        ["type"] = "object",
        ["additionalProperties"] = false,
        ["required"] = new JsonArray(fields.Select(f => (JsonNode)f.Name).ToArray()),
        ["properties"] = new JsonObject(fields.Select(f => KeyValuePair.Create(f.Name, (JsonNode?)f.Type))),
    };

    private static JsonObject Ask() => Obj(("text", Text()), ("options", List(Text())));

    private static readonly Dictionary<Type, Func<JsonObject>> All = new()
    {
        [typeof(Triage)] = () => Obj(("verdict", OneOf<TriageVerdict>()), ("reason", Text()), ("risk", OneOf<Risk>()), ("questions", List(Ask()))),
        [typeof(Ruling)] = Rule,
        [typeof(Rulings)] = () => Obj(("items", List(Rule()))),
        [typeof(Spec)] = () => Obj(("summary", Text()), ("requirements", List(Obj(("id", Text()), ("text", Text())))),
            ("outOfScope", List(Text())), ("concerns", List(Text())), ("questions", List(Ask()))),
        [typeof(Holdouts)] = () => Obj(("scenarios", List(Obj(("id", Text()), ("requirementId", Text()), ("title", Text()),
            ("given", Text()), ("when", Text()), ("then", Text()))))),
        [typeof(Plan)] = () => Obj(("approach", Text()),
            ("design", List(Obj(("problem", Text()), ("pattern", Text()), ("why", Text()), ("simpler", Text())))), ("rejected", List(Text())), ("risks", List(Text())),
            ("slices", List(Obj(("title", Text()), ("goal", Text()), ("requirementIds", List(Text()))))), ("questions", List(Ask()))),
        [typeof(BuildReport)] = () => Obj(("summary", Text()), ("rebuttals", List(Obj(("finding", Text()), ("reason", Text())))), ("assumptions", List(Ask()))),
        [typeof(Verification)] = () => Obj(("results", List(Obj(("id", Text()), ("status", OneOf<ScenarioStatus>()), ("observed", Text()))))),
        [typeof(Review)] = () => Obj(("verdict", OneOf<ReviewVerdict>()), ("summary", Text()),
            ("findings", List(Obj(("severity", OneOf<Severity>()), ("file", Text()), ("problem", Text()), ("fix", Text()))))),
        [typeof(WayMap)] = () => Obj(("destination", Text()), ("tickets", List(Obj(("title", Text()), ("question", Ask())))), ("outOfScope", List(Text()))),
        [typeof(Route)] = () => Obj(("items", List(Obj(("title", Text()), ("body", Text()))))),
        [typeof(Ratings)] = () => Obj(("items", List(Obj(("story", Integer()), ("kind", OneOf<StoryKind>()), ("risk", OneOf<Risk>()), ("harmsNow", Flag()),
            ("value", Score()), ("urgency", Score()), ("riskReduction", Score()), ("effort", Score()), ("duplicateOf", Integer()), ("reason", Text()))))),
        [typeof(Retro)] = () => Obj(("summary", Text()), ("proposals", List(Obj(("title", Text()), ("evidence", Text()), ("change", Text()))))),
    };

    public static string For<T>() => All[typeof(T)]().ToJsonString();
}
