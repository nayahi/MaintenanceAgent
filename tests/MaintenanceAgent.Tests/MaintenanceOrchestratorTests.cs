using System.Net;
using System.Text;
using System.Text.Json;
using MaintenanceAgent.Models;
using MaintenanceAgent.Services;
using MaintenanceAgent.Services.Tasks;
using Xunit;

namespace MaintenanceAgent.Tests;

// Each test writes a stub executable and starts it. On Linux that can fail with "text file busy"
// if another test starts a process at the same moment, so these run on their own.
[CollectionDefinition(nameof(MaintenanceOrchestratorTests), DisableParallelization = true)]
public sealed class MaintenanceOrchestratorCollection;

// Runs the whole pipeline with a stub in place of PowerShell and a fake in place of the AI. The
// run is scan-only and no plugin task exists, so nothing on the machine can be cleaned.
[Collection(nameof(MaintenanceOrchestratorTests))]
public sealed class MaintenanceOrchestratorTests : IDisposable
{
    private const string ScanText = "C: scan text";
    private static readonly DateTime Now = new(2026, 6, 1, 9, 0, 0, DateTimeKind.Utc);

    private readonly string _directory = Directory.CreateTempSubdirectory("maintenance-tests").FullName;
    private readonly FakeAi _ai = new();

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    [Fact]
    public async Task The_warning_appears_above_the_AI_recommendations()
    {
        Record(daysAgo: 30, freeGB: 100);

        var (exitCode, report) = await RunAsync(Summary(freeGB: 40));

        Assert.Equal(0, exitCode);
        Assert.Contains(
            "**AI Model:** " + HuggingFaceClient.DefaultModel + "\n\n---\n\n" +
            "## Disk Space Warning\n\n" +
            "WARNING: C: has 40 GB free and is on course to be full in about 20 days. " +
            "It lost 60 GB over the last 30 days.\n\n---\n\n" +
            "## AI Recommendations\n\nKeep it tidy.\n",
            report);
    }

    [Fact]
    public async Task A_report_without_a_warning_keeps_its_layout()
    {
        var (exitCode, report) = await RunAsync(Summary(freeGB: 50));

        Assert.Equal(0, exitCode);
        Assert.Contains(
            "**AI Model:** " + HuggingFaceClient.DefaultModel + "\n\n---\n\n## AI Recommendations\n\n",
            report);
        Assert.DoesNotContain("Disk Space Warning", report);
        Assert.DoesNotContain("WARNING", report);
    }

    [Fact]
    public async Task The_warning_survives_an_AI_failure()
    {
        _ai.Status = HttpStatusCode.PaymentRequired;

        var (exitCode, report) = await RunAsync(Summary(freeGB: 12.5));

        Assert.Equal(0, exitCode);
        Assert.Contains("## Disk Space Warning\n\nWARNING: C: has only 12.5 GB free.\n", report);
        Assert.Contains("(AI advice unavailable this run: ", report);
    }

    [Fact]
    public async Task A_scan_without_a_summary_gets_a_report_but_no_warning_or_record()
    {
        Record(daysAgo: 30, freeGB: 100);

        var (exitCode, report) = await RunAsync(summaryLine: null);

        Assert.Equal(0, exitCode);
        Assert.Contains("## AI Recommendations", report);
        Assert.DoesNotContain("Disk Space Warning", report);
        Assert.Single(History().LoadAll());
    }

    [Fact]
    public async Task The_whole_history_is_used_despite_damaged_lines_and_one_record_is_added()
    {
        Record(daysAgo: 40, freeGB: 100);
        File.AppendAllText(Path.Combine(_directory, "history.jsonl"), "{\"Timestamp\":\n");
        for (var day = 18; day > 6; day--)
            Record(daysAgo: day, freeGB: 41);

        var (_, report) = await RunAsync(Summary(freeGB: 40));

        Assert.Contains("It lost 60 GB over the last 40 days.", report);
        Assert.Equal(14, History().LoadAll().Count);
    }

    [Fact]
    public async Task The_warning_is_not_sent_to_the_AI()
    {
        Record(daysAgo: 30, freeGB: 100);

        await RunAsync(Summary(freeGB: 10));

        var request = Assert.Single(_ai.Requests);
        Assert.Contains(ScanText, request);
        Assert.DoesNotContain("WARNING", request);
        Assert.DoesNotContain("on course to be full", request);
    }

    private HistoryStore History() => new(_directory);

    private void Record(double daysAgo, double freeGB) =>
        History().AppendRun(new RunRecord(Now.AddDays(-daysAgo), false, "model", freeGB, freeGB, 0, [], "advice"));

    private static string Summary(double freeGB) =>
        "RUN_SUMMARY_JSON:" + JsonSerializer.Serialize(new RunSummary(Now, false, freeGB, freeGB, 0, []));

    private async Task<(int ExitCode, string Report)> RunAsync(string? summaryLine)
    {
        File.WriteAllText(Path.Combine(_directory, "scan.txt"), $"{ScanText}\n{summaryLine}\n");
        var history = History();
        using var http = new HttpClient(_ai);
        var orchestrator = new MaintenanceOrchestrator(
            new PowerShellRunner(WriteStub(), "unused.ps1"),
            new NoTasks(),
            history,
            new HuggingFaceClient(http),
            new MaintenanceTools(history),
            new ReportWriter(_directory),
            _ => { });

        var options = new MaintenanceRunOptions(CleanMode: false, DeepClean: false, new HashSet<string>());
        var exitCode = await orchestrator.RunAsync(options, CancellationToken.None);

        var report = File.ReadAllText(Assert.Single(Directory.GetFiles(_directory, "WeeklyAIReport_*.md")));
        return (exitCode, report.ReplaceLineEndings("\n"));
    }

    // Stands in for pwsh: ignores its arguments and prints scan.txt.
    private string WriteStub()
    {
        if (OperatingSystem.IsWindows())
        {
            var batch = Path.Combine(_directory, "pwsh.cmd");
            File.WriteAllText(batch, "@type \"%~dp0scan.txt\"\r\n");
            return batch;
        }

        var shell = Path.Combine(_directory, "pwsh.sh");
        File.WriteAllText(shell, "#!/bin/sh\ncat \"$(dirname \"$0\")/scan.txt\"\n");
        File.SetUnixFileMode(shell, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        return shell;
    }

    private sealed class NoTasks : IMaintenanceTaskFactory
    {
        public IEnumerable<IMaintenanceTask> CreateTasks(MaintenanceRunOptions options) => [];
    }

    private sealed class FakeAi : HttpMessageHandler
    {
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        public List<string> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requests.Add(await request.Content!.ReadAsStringAsync(ct));
            const string body = """{"choices":[{"message":{"role":"assistant","content":"Keep it tidy."}}]}""";
            return new HttpResponseMessage(Status) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        }
    }
}
