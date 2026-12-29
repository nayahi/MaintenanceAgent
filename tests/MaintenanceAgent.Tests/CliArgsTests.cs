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

    private const string MissingValue =
        "ERROR: --task needs a task name. Run --list-tasks to see available names.";

    private static string UnknownName(string name) =>
        $"ERROR: --task '{name}' does not match any registered task. Run --list-tasks to see available names.";

    private static IReadOnlyList<string> TaskErrors(params string[] args) =>
        CliArgs.FindTaskErrors(args, ["docker", "onedrive"]);

    [Theory]
    [InlineData("--task")]
    [InlineData("--clean", "--task")]
    [InlineData("--deep-clean", "--task")]
    [InlineData("--task", "--clean")]
    [InlineData("--task", "--deep-clean")]
    [InlineData("--task", "--task", "docker")]
    [InlineData("--task", "docker", "--task")]
    [InlineData("--task", "")]
    [InlineData("--task", "   ")]
    [InlineData("--task", "--task")]
    [InlineData("--TASK", "--clean")]
    public void A_task_flag_without_a_value_is_an_error(params string[] args)
    {
        Assert.Equal([MissingValue], TaskErrors(args));
    }

    [Theory]
    [InlineData("dokcer", "--task", "dokcer")]
    [InlineData("DokCer", "--TASK", "DokCer")]
    [InlineData("dokcer", "--clean", "--task", "dokcer")]
    [InlineData("dokcer", "--task", "docker", "--task", "dokcer")]
    [InlineData("dokcer", "--task", "dokcer", "--task", "DOKCER")]
    public void An_unknown_task_name_is_an_error(string reported, params string[] args)
    {
        Assert.Equal([UnknownName(reported)], TaskErrors(args));
    }

    [Fact]
    public void Each_unknown_task_name_gets_its_own_error()
    {
        Assert.Equal(
            [UnknownName("dokcer"), UnknownName("onedirve")],
            TaskErrors("--task", "dokcer", "--task", "onedirve"));
    }

    [Fact]
    public void A_missing_value_and_an_unknown_name_are_both_reported()
    {
        Assert.Equal([MissingValue, UnknownName("dokcer")], TaskErrors("--task", "dokcer", "--task"));
    }

    [Theory]
    [InlineData(false, "docker", "--task", "docker")]
    [InlineData(false, "DOCKER", "--task", "DOCKER")]
    [InlineData(false, "docker,onedrive", "--task", "docker", "--task", "onedrive")]
    [InlineData(true, "docker", "--task", "docker", "--clean")]
    [InlineData(true, "docker", "--clean", "--task", "docker")]
    [InlineData(false, "")]
    [InlineData(true, "", "--clean")]
    [InlineData(true, "", "--deep-clean")]
    public void Valid_command_lines_have_no_task_errors(bool cleanMode, string tasks, params string[] args)
    {
        var options = CliArgs.Parse(args);

        Assert.Empty(TaskErrors(args));
        Assert.Equal(cleanMode, options.CleanMode);
        Assert.Equal(tasks.Split(',', StringSplitOptions.RemoveEmptyEntries), options.RequestedTaskNames.Order());
    }

    [Fact]
    public void A_flag_is_never_taken_as_a_task_name()
    {
        Assert.Empty(CliArgs.Parse(["--task", "--clean"]).RequestedTaskNames);
    }
}
