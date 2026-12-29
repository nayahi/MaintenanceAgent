namespace SoftwareFactory;

/// <summary>
/// Turns a model's ratings into an order of work. The formula is weighted shortest job first: what waiting
/// costs, divided by the size of the job. The risk of making the change is absent on purpose: it decides how
/// carefully, not when. Harm that the code does today is the opposite case, and no amount of effort may push it back.
/// </summary>
public static class Priority
{
    public const string Label = "priority:";
    /// <summary>For work that was queued without a rating.</summary>
    public const int Unrated = 3;

    public static double Score(Rating r) => (double)(r.Value + r.Urgency + r.RiskReduction) / Math.Max(1, r.Effort);

    public static int Of(Rating rating, IntakeRules rules)
    {
        if (rating.Kind == StoryKind.Incident || rating.HarmsNow) return 1;
        var score = Score(rating);
        return rules.Bands.TakeWhile(lowest => score < lowest).Count() + 1;
    }

    /// <summary>What decides the order today. Waiting moves a story up, so small wishes are not starved for ever.</summary>
    public static int Today(int priority, DateTimeOffset since, DateTimeOffset now, IntakeRules rules) =>
        Math.Max(1, priority - (int)((now - since).TotalDays / rules.AgeDays));
}
