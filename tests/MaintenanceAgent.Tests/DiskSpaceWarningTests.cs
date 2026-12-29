using System.Globalization;
using MaintenanceAgent.Models;
using MaintenanceAgent.Services;
using Xunit;

namespace MaintenanceAgent.Tests;

public sealed class DiskSpaceWarningTests
{
    private static readonly DateTime Now = new(2026, 6, 1, 9, 0, 0, DateTimeKind.Utc);

    private static RunRecord Run(double daysAgo, double freeGB, bool clean = false) =>
        new(Now.AddDays(-daysAgo), clean, "model", freeGB, freeGB, 0, [], "advice");

    private static string? Build(double freeNowGB, params RunRecord[] history) =>
        DiskSpaceWarning.Build(history, Now, freeNowGB);

    private static string Forecast(string free, string days, string lost, string span) =>
        $"WARNING: C: has {free} GB free and is on course to be full in about {days} days. " +
        $"It lost {lost} GB over the last {span} days.";

    private static string LowSpace(string free) => $"WARNING: C: has only {free} GB free.";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Warns_when_the_disk_will_be_full_soon(bool clean)
    {
        Assert.Equal(Forecast("40", "20", "60", "30"), Build(40, Run(30, 100, clean)));
    }

    [Theory]
    [InlineData(30, 200, 170)]
    [InlineData(30, 100, 120)]
    [InlineData(30, 50, 50)]
    [InlineData(2, 60, 50)]
    public void Says_nothing_when_there_is_no_reason_to(double daysAgo, double before, double now)
    {
        Assert.Null(Build(now, Run(daysAgo, before)));
    }

    [Fact]
    public void Says_nothing_on_a_first_run_with_enough_space()
    {
        Assert.Null(Build(50));
    }

    [Theory]
    [InlineData(6, true)]
    [InlineData(56, true)]
    [InlineData(5.999, false)]
    [InlineData(56.001, false)]
    [InlineData(-10, false)]
    public void Only_runs_from_6_to_56_days_back_set_the_rate(double daysAgo, bool used)
    {
        Assert.Equal(used, Build(40, Run(daysAgo, 400)) is not null);
    }

    [Theory]
    [InlineData(40, 80, 28)]
    [InlineData(30.3, 90.9, 56)]
    [InlineData(20.1, 60.3, 56)]
    public void Exactly_28_days_left_warns(double now, double before, double daysAgo)
    {
        Assert.Contains("full in about 28 days", Build(now, Run(daysAgo, before)));
    }

    [Fact]
    public void Just_over_28_days_left_does_not_warn()
    {
        Assert.Null(Build(40, Run(28.01, 80)));
    }

    [Fact]
    public void Fractional_days_are_kept_until_the_text_is_written()
    {
        // 30 GB over 10.6 days leaves 14.13 days: span prints as 11, days left as 14.
        Assert.Equal(Forecast("40", "14", "30", "11"), Build(40, Run(10.6, 70)));
    }

    [Fact]
    public void The_earliest_run_in_range_is_the_baseline_whatever_the_order()
    {
        var history = new List<RunRecord> { Run(10, 45), Run(60, 500), Run(40, 100), Run(2, 41) };
        history.AddRange(Enumerable.Range(0, 12).Select(i => Run(7 + i, 42)));

        Assert.Equal(Forecast("40", "27", "60", "40"), Build(40, [.. history]));
    }

    [Fact]
    public void Timestamps_of_different_kinds_are_compared_as_instants()
    {
        var baseline = Run(6, 100) with { Timestamp = Now.AddDays(-6).ToLocalTime() };

        Assert.Equal(Forecast("40", "4", "60", "6"), Build(40, baseline));
    }

    [Theory]
    [InlineData(12.5, "12.5")]
    [InlineData(19.94, "19.9")]
    [InlineData(0, "0")]
    public void Warns_below_20_GB_with_no_history(double now, string shown)
    {
        Assert.Equal(LowSpace(shown), Build(now));
    }

    [Theory]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(15.5)]
    public void Warns_below_20_GB_when_space_is_stable_or_growing(double before)
    {
        Assert.Equal(LowSpace("15"), Build(15, Run(30, before)));
    }

    [Fact]
    public void Exactly_20_GB_free_does_not_warn()
    {
        Assert.Null(Build(20));
    }

    [Fact]
    public void Warns_below_20_GB_when_the_forecast_is_far_off()
    {
        Assert.Equal(LowSpace("15"), Build(15, Run(30, 16)));
    }

    [Fact]
    public void Numbers_use_a_dot_whatever_the_system_locale()
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");

            Assert.Equal(Forecast("40.3", "20", "60.2", "30"), Build(40.26, Run(30, 100.5)));
            Assert.Equal(LowSpace("12.5"), Build(12.5));
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }
}
