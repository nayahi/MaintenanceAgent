using MaintenanceAgent.Services;
using Xunit;

namespace MaintenanceAgent.Tests;

public class CliArgsTests
{
    [Fact]
    public void No_arguments_means_scan_only()
    {
        var options = CliArgs.Parse([]);

        Assert.False(options.CleanMode);
        Assert.False(options.DeepClean);
        Assert.Empty(options.RequestedTaskNames);
    }

    [Theory]
    [InlineData("--clean", false)]
    [InlineData("--CLEAN", false)]
    [InlineData("--deep-clean", true)]
    public void Clean_flags(string flag, bool deepClean)
    {
        var options = CliArgs.Parse([flag]);

        Assert.True(options.CleanMode);
        Assert.Equal(deepClean, options.DeepClean);
    }

    [Fact]
    public void Tasks_can_be_repeated_and_do_not_switch_cleaning_on()
    {
        var options = CliArgs.Parse(["--task", "docker", "--task", "onedrive"]);

        Assert.False(options.CleanMode);
        Assert.Equal(["docker", "onedrive"], options.RequestedTaskNames.Order());
    }
}
