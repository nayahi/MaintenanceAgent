using MaintenanceAgent.Services;
using Xunit;

namespace MaintenanceAgent.Tests;

public class CliArgsTests
{
    private const string MissingName =
        "ERROR: --task needs a task name. Run --list-tasks to see available names.";

    private static readonly HashSet<string> Registered =
        new(["docker", "onedrive"], StringComparer.OrdinalIgnoreCase);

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

    [Theory]
    [InlineData("--task docker --clean", false)]
    [InlineData("--clean --task docker", false)]
    [InlineData("--task docker --deep-clean", true)]
    [InlineData("--deep-clean --task docker", true)]
    public void A_task_can_be_combined_with_cleaning_in_any_order(string line, bool deepClean)
    {
        var options = CliArgs.Parse(line.Split(' '));

        Assert.True(options.CleanMode);
        Assert.Equal(deepClean, options.DeepClean);
        Assert.Equal("docker", Assert.Single(options.RequestedTaskNames));
    }

    private static string FollowedBy(string argument) =>
        $"ERROR: --task needs a task name, but was followed by '{argument}'. Run --list-tasks to see available names.";

    private static string Unknown(string value) =>
        $"ERROR: --task '{value}' does not match any registered task. Run --list-tasks to see available names.";

    // Split keeps empty entries, so a trailing space stands for an empty-string argument.
    private static IReadOnlyList<string> TaskErrors(string line) =>
        CliArgs.FindTaskErrors(line.Split(' '), Registered);

    [Theory]
    [InlineData("--task")]
    [InlineData("--TASK")]
    [InlineData("--clean --task")]
    [InlineData("--task docker --task")]
    public void A_task_flag_at_the_end_needs_a_name(string line) =>
        Assert.Equal([MissingName], TaskErrors(line));

    [Theory]
    [InlineData("--task --clean", "--clean")]
    [InlineData("--Task --clean", "--clean")]
    [InlineData("--task --CLEAN", "--CLEAN")]
    [InlineData("--task --deep-clean", "--deep-clean")]
    [InlineData("--task --task docker", "--task")]
    public void A_task_flag_followed_by_an_option_quotes_the_option(string line, string argument) =>
        Assert.Equal([FollowedBy(argument)], TaskErrors(line));

    [Theory]
    [InlineData("--task dokcer", "dokcer")]
    [InlineData("--task Dokcer --clean", "Dokcer")]
    [InlineData("--task docker --task dokcer", "dokcer")]
    [InlineData("--task -docker", "-docker")]
    [InlineData("--task ", "")]
    public void An_unknown_task_name_is_quoted_as_typed(string line, string value) =>
        Assert.Equal([Unknown(value)], TaskErrors(line));

    [Fact]
    public void Each_different_task_error_is_reported_once_in_command_line_order() =>
        Assert.Equal(
            [Unknown("dokcer"), FollowedBy("--task"), MissingName],
            TaskErrors("--task dokcer --task dokcer --task --task"));

    [Theory]
    [InlineData("--task docker")]
    [InlineData("--task onedrive")]
    [InlineData("--task docker --task onedrive")]
    [InlineData("--task docker --task docker")]
    [InlineData("--task DOCKER")]
    [InlineData("--TASK OneDrive")]
    [InlineData("--task docker --clean")]
    [InlineData("--deep-clean --task docker")]
    [InlineData("--clean")]
    [InlineData("--deep-clean")]
    public void Valid_command_lines_have_no_task_errors(string line) =>
        Assert.Empty(TaskErrors(line));

    [Fact]
    public void No_arguments_has_no_task_errors() =>
        Assert.Empty(CliArgs.FindTaskErrors([], Registered));
}
