using MaintenanceAgent.Models;
using MaintenanceAgent.Services;
using Xunit;

namespace MaintenanceAgent.Tests;

public sealed class HistoryTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("maintenance-tests").FullName;

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private static RunRecord Run(double freeAfter, string advice = "", params CategoryResult[] categories) =>
        new(DateTime.UnixEpoch, true, "model", 10, freeAfter, 0, [.. categories], advice);

    [Fact]
    public void Runs_come_back_in_order_and_a_damaged_line_is_skipped()
    {
        var store = new HistoryStore(_directory);
        store.AppendRun(Run(1));
        File.AppendAllText(Path.Combine(_directory, "history.jsonl"), "{ cut off" + Environment.NewLine);
        store.AppendRun(Run(2));

        Assert.Equal([1d, 2d], store.LoadAll().Select(r => r.DriveFreeGBAfter));
        Assert.Equal([2d], store.LoadRecent(1).Select(r => r.DriveFreeGBAfter));
    }

    [Fact]
    public void Insights_average_only_the_runs_that_freed_something()
    {
        var summary = InsightsBuilder.BuildSummary([
            Run(1, "Clear the npm cache", new CategoryResult("npm cache", "Safe", 100, 100)),
            Run(2, "", new CategoryResult("npm cache", "Safe", 50, null))]);

        Assert.Contains("npm cache: avg 100 MB freed across 1 clean(s); recommended 1/2 run(s)", summary);
        Assert.Null(InsightsBuilder.BuildSummary([]));
    }
}
