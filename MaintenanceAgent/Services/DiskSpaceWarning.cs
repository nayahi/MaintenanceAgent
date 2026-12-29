using System.Globalization;
using MaintenanceAgent.Models;

namespace MaintenanceAgent.Services;

// Decides whether the weekly report should say that C: is filling up. It warns when a straight line
// from an earlier run says the disk will be full soon, or else when little space is left now.
public static class DiskSpaceWarning
{
    private const int    MaxDaysLeft     = 28;
    private const double LowFreeGB       = 20;
    private const int    MinBaselineDays = 6;
    private const int    MaxBaselineDays = 56;

    public static string? Build(IEnumerable<RunRecord> history, DateTime runTimestamp, double freeNowGB)
    {
        // Compared in UTC so that a clock change between two runs does not shift the span by an hour.
        TimeSpan Age(RunRecord run) => runTimestamp.ToUniversalTime() - run.Timestamp.ToUniversalTime();

        var baseline = history
            .Where(r => Age(r) >= TimeSpan.FromDays(MinBaselineDays) && Age(r) <= TimeSpan.FromDays(MaxBaselineDays))
            .MinBy(r => r.Timestamp.ToUniversalTime());

        if (baseline != null && freeNowGB < baseline.DriveFreeGBAfter)
        {
            var span = Age(baseline);
            // decimal, so that exactly 28 days left is not pushed over the limit by binary rounding
            var lostGB   = (decimal)baseline.DriveFreeGBAfter - (decimal)freeNowGB;
            var daysLeft = (decimal)freeNowGB * span.Ticks / (lostGB * TimeSpan.TicksPerDay);

            if (daysLeft <= MaxDaysLeft)
                return string.Create(CultureInfo.InvariantCulture,
                    $"WARNING: C: has {freeNowGB:0.#} GB free and is on course to be full in about {daysLeft:0} days. It lost {lostGB:0.#} GB over the last {span.TotalDays:0} days.");
        }

        return freeNowGB < LowFreeGB
            ? string.Create(CultureInfo.InvariantCulture, $"WARNING: C: has only {freeNowGB:0.#} GB free.")
            : null;
    }
}
