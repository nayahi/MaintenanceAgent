namespace SoftwareFactory;

/// <summary>
/// Stands where other factories put "ask a human". Any stage may raise a question; one model rules on it, and a
/// different model hears the appeal when the first is unsure, calls the choice irreversible, or wants to stop.
/// Only a hard stop from the policy list, confirmed by both, parks the item.
/// </summary>
public sealed class DecisionDesk(Policy policy, Crew crew, Ledger ledger, string directory)
{
    public Task<Ruling> RuleAsync(Question question, string context, CancellationToken ct) => ResolveAsync([question], context, ct);

    /// <summary>Questions raised together are ruled on together: cheaper, and the answers fit each other.</summary>
    /// <returns>The last ruling.</returns>
    public async Task<Ruling> ResolveAsync(IReadOnlyList<Question> questions, string context, CancellationToken ct)
    {
        Ruling? last = null;
        var open = questions.Select((q, i) => (Number: i + 1, Question: q)).ToList();
        while (open.Count > 0)
        {
            var values = Values(string.Join("\n\n", open.Select(o => Describe(o.Number, o.Question))), context);
            var rulings = (await crew.AskAsync<Rulings>("decide", directory, values, ct)).Items;
            var answered = open.Where(o => rulings.Any(r => r.Question == o.Number)).ToList();
            if (answered.Count == 0) throw new ParkException("The Decision Desk left every question unanswered.");
            foreach (var (number, question) in answered)
                last = await SettleAsync(question, rulings.First(r => r.Question == number), context, ct);
            open = open.Except(answered).ToList();
        }
        return last ?? new Ruling(0, "", "", 1, true, "none", "");
    }

    private async Task<Ruling> SettleAsync(Question question, Ruling first, string context, CancellationToken ct)
    {
        var (ruling, decidedBy) = (first, policy.Roles["decide"].Model);
        if (IsHardStop(first) || !first.Reversible || first.Confidence < policy.Decisions.AppealBelowConfidence)
        {
            var values = Values(Describe(1, question), context);
            values["firstRuling"] = $"{first.Choice}\nWhy: {first.Rationale}\nConfidence: {first.Confidence:0.00}. Hard stop: {first.HardStop}.";
            ruling = await crew.AskAsync<Ruling>("appeal", directory, values, ct);
            decidedBy = $"{policy.Roles["appeal"].Model}, on appeal from {policy.Roles["decide"].Model}";
        }
        ledger.Add(Record(question, ruling, decidedBy));
        if (IsHardStop(first) && IsHardStop(ruling))
            throw new ParkException($"Needs a person ({ruling.HardStop}): {question.Text} {ruling.Rationale}");
        return ruling;
    }

    private Dictionary<string, string> Values(string questions, string context) => new()
    {
        ["questions"] = questions,
        ["context"] = context,
        ["decisions"] = ledger.DecisionsAsText(),
        ["hardStops"] = string.Join(", ", policy.Decisions.HardStops),
    };

    private static string Describe(int number, Question q) =>
        $"Question {number}: {q.Text}\nSuggested options: {(q.Options.Count == 0 ? "none" : string.Concat(q.Options.Select(o => $"\n- {o}")))}";

    private bool IsHardStop(Ruling ruling) => policy.Decisions.HardStops.Contains(ruling.HardStop, StringComparer.OrdinalIgnoreCase);

    private static DecisionRecord Record(Question q, Ruling r, string by) =>
        new(q.Text, r.Choice, r.Rationale, r.Confidence, r.Reversible, by, r.Consequences);
}
