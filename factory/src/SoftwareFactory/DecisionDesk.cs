namespace SoftwareFactory;

/// <summary>
/// Stands where other factories put "ask a human". Any stage may raise a question; one model rules on it, and a
/// different model hears the appeal when the first is unsure, calls the choice irreversible, or wants to stop.
/// Only a hard stop from the policy list, confirmed by both, parks the item.
/// </summary>
public sealed class DecisionDesk(Policy policy, Crew crew, Ledger ledger, string directory)
{
    public async Task ResolveAsync(IEnumerable<Question> questions, string context, CancellationToken ct)
    {
        foreach (var question in questions)
            await RuleAsync(question, context, ct);
    }

    public async Task<Ruling> RuleAsync(Question question, string context, CancellationToken ct)
    {
        var values = new Dictionary<string, string>
        {
            ["question"] = question.Text,
            ["options"] = question.Options.Count == 0 ? "None were suggested." : string.Join('\n', question.Options.Select(o => $"- {o}")),
            ["context"] = context,
            ["decisions"] = ledger.DecisionsAsText(),
            ["hardStops"] = string.Join(", ", policy.Decisions.HardStops),
            ["firstRuling"] = "",
        };
        var ruling = await crew.AskAsync<Ruling>("decide", directory, values, ct);
        var decidedBy = policy.Roles["decide"].Model;

        if (IsHardStop(ruling) || !ruling.Reversible || ruling.Confidence < policy.Decisions.AppealBelowConfidence)
        {
            var first = ruling;
            values["firstRuling"] = $"{first.Choice}\nWhy: {first.Rationale}\nConfidence: {first.Confidence:0.00}. Hard stop: {first.HardStop}.";
            ruling = await crew.AskAsync<Ruling>("appeal", directory, values, ct);
            decidedBy = $"{policy.Roles["appeal"].Model}, on appeal from {policy.Roles["decide"].Model}";
            if (IsHardStop(first) && IsHardStop(ruling))
            {
                ledger.Add(Record(question, ruling, decidedBy));
                throw new ParkException($"Needs a person ({ruling.HardStop}): {question.Text} {ruling.Rationale}");
            }
        }
        ledger.Add(Record(question, ruling, decidedBy));
        return ruling;
    }

    private bool IsHardStop(Ruling ruling) => policy.Decisions.HardStops.Contains(ruling.HardStop, StringComparer.OrdinalIgnoreCase);

    private static DecisionRecord Record(Question q, Ruling r, string by) =>
        new(q.Text, r.Choice, r.Rationale, r.Confidence, r.Reversible, by, r.Consequences);
}
