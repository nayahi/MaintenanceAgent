using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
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
// run is scan-only and the only plugin task is an in-memory fake, so nothing on the machine can be
// cleaned.
[Collection(nameof(MaintenanceOrchestratorTests))]
public sealed class MaintenanceOrchestratorTests : IDisposable
{
    private const string ScanText = "C: scan text";
    private static readonly DateTime Now = new(2026, 6, 1, 9, 0, 0, DateTimeKind.Utc);

    // Long enough that a request answered at once never hits it, even on a slow machine.
    private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(2);

    private readonly string _directory = Directory.CreateTempSubdirectory("maintenance-tests").FullName;
    private readonly FakeAi _ai = new();
    private readonly StringWriter _stdout = new();
    private readonly StringWriter _stderr = new();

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

    [Fact]
    public async Task A_request_timeout_is_treated_like_any_other_AI_failure()
    {
        Record(daysAgo: 30, freeGB: 100);
        _ai.Replies.Enqueue(FakeAi.Hang);

        var (exitCode, report) = await RunAsync(Summary(freeGB: 40), RequestTimeout, new FakeTasks());

        Assert.Equal(0, exitCode);
        var placeholder = TimeoutPlaceholder();
        Assert.Contains("**AI Model:** none\n", report);
        Assert.Contains("## AI Recommendations\n\n" + placeholder + "\n", report);
        Assert.Contains("## Disk Space Warning\n\nWARNING: C: has 40 GB free", report);
        Assert.Contains("## Historical Insights (fed to the AI for this run)", report);
        Assert.Contains(ScanText, report);
        Assert.Contains("[fake-task] OK: pretended", report);
        Assert.Matches("AI RECOMMENDATIONS[^\r\n]*\r?\n" + Regex.Escape(placeholder), _stdout.ToString());

        var records = History().LoadAll();
        Assert.Equal(2, records.Count);
        Assert.Equal("none", records[^1].Model);
        Assert.Equal(placeholder, records[^1].Advice);
        Assert.Equal(new CategoryResult("fake-task", "Plugin", 5, 3), Assert.Single(records[^1].Categories));
        Assert.Single(_ai.Requests);
    }

    [Fact]
    public async Task A_request_timeout_without_a_summary_still_writes_the_report()
    {
        _ai.Replies.Enqueue(FakeAi.Hang);

        var (exitCode, report) = await RunAsync(summaryLine: null, RequestTimeout);

        Assert.Equal(0, exitCode);
        Assert.Contains(TimeoutPlaceholder(), report);
        Assert.Empty(History().LoadAll());
    }

    [Fact]
    public async Task A_timeout_after_a_tool_call_ends_the_AI_requests()
    {
        _ai.Replies.Enqueue(FakeAi.ToolCall);
        _ai.Replies.Enqueue(FakeAi.Hang);

        var (exitCode, report) = await RunAsync(Summary(freeGB: 50), RequestTimeout);

        Assert.Equal(0, exitCode);
        Assert.Contains(TimeoutPlaceholder(), report);
        Assert.Equal("none", Assert.Single(History().LoadAll()).Model);
        Assert.Equal(2, _ai.Requests.Count);
    }

    [Fact]
    public async Task A_timeout_on_a_fallback_model_ends_the_AI_requests()
    {
        _ai.Replies.Enqueue(FakeAi.ModelNotSupported);
        _ai.Replies.Enqueue(FakeAi.Hang);

        var (exitCode, report) = await RunAsync(Summary(freeGB: 50), RequestTimeout);

        Assert.Equal(0, exitCode);
        Assert.Contains(TimeoutPlaceholder(), report);
        Assert.Equal("none", Assert.Single(History().LoadAll()).Model);
        Assert.Equal(2, _ai.Requests.Count);
    }

    [Fact]
    public async Task A_run_cancelled_before_the_AI_request_stops()
    {
        using var run = new CancellationTokenSource();

        // The plugin task cancels, so the scan has finished by then.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => RunOrchestratorAsync(Summary(freeGB: 50), tasks: new FakeTasks(run.Cancel), ct: run.Token));

        AssertNothingWasSaved();
    }

    [Fact]
    public async Task A_run_cancelled_during_the_AI_request_stops()
    {
        using var run = new CancellationTokenSource();
        _ai.Replies.Enqueue(ct =>
        {
            run.Cancel();
            return FakeAi.Hang(ct);
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => RunOrchestratorAsync(Summary(freeGB: 50), ct: run.Token));

        AssertNothingWasSaved();
        Assert.Single(_ai.Requests);
    }

    [Fact]
    public async Task A_run_cancelled_while_a_request_times_out_stops()
    {
        using var run = new CancellationTokenSource();
        _ai.Replies.Enqueue(async ct =>
        {
            try
            {
                return await FakeAi.Hang(ct);
            }
            catch (OperationCanceledException)
            {
                // The request has timed out; now the whole run is cancelled too.
                run.Cancel();
                throw;
            }
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => RunOrchestratorAsync(Summary(freeGB: 50), RequestTimeout, ct: run.Token));

        AssertNothingWasSaved();
    }

    [Fact]
    public async Task A_run_cancelled_as_the_AI_answers_with_an_error_stops()
    {
        using var run = new CancellationTokenSource();
        // Cancelled while the reply is being received, too late for HttpClient to report it itself.
        _ai.Replies.Enqueue(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.PaymentRequired)
        {
            Content = new CancellingContent(run)
        }));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => RunOrchestratorAsync(Summary(freeGB: 50), ct: run.Token));

        AssertNothingWasSaved();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_run_cancelled_during_a_task_starts_no_further_task(bool taskThrows)
    {
        using var run = new CancellationTokenSource();
        var nextRan = false;
        var tasks = new TaskList(
            new FakeTask("cancelled", () =>
            {
                run.Cancel();
                if (taskThrows)
                    throw new InvalidOperationException("broke while stopping");
            }),
            new FakeTask("next", () => nextRan = true));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => RunOrchestratorAsync(Summary(freeGB: 50), tasks: tasks, ct: run.Token));

        Assert.False(nextRan);
        AssertNothingWasSaved();
    }

    [Fact]
    public async Task A_run_cancelled_after_the_scan_starts_no_task()
    {
        using var run = new CancellationTokenSource();
        var ran = false;
        var tasks = new TaskList(new FakeTask("never", () => ran = true)) { OnCreate = run.Cancel };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => RunOrchestratorAsync(Summary(freeGB: 50), tasks: tasks, ct: run.Token));

        Assert.False(ran);
        AssertNothingWasSaved();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_failed_task_is_reported_and_the_run_continues(bool cancellationOfItsOwn)
    {
        var tasks = new TaskList(
            new FakeTask("broken", () => throw (cancellationOfItsOwn
                ? new OperationCanceledException("gave up")
                : new InvalidOperationException("gave up"))),
            new FakeTask("next", () => { }));

        var (exitCode, report) = await RunAsync(Summary(freeGB: 50), tasks: tasks);

        Assert.Equal(0, exitCode);
        Assert.Contains("[broken] FAILED: gave up", report);
        Assert.Contains("[next] OK", report);
        Assert.Single(History().LoadAll());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task An_HTTP_or_network_failure_is_reported_and_recorded(bool networkFailure)
    {
        if (networkFailure)
            _ai.Replies.Enqueue(_ => throw new HttpRequestException("connection refused"));
        else
            _ai.Status = HttpStatusCode.PaymentRequired;

        var (exitCode, report) = await RunAsync(Summary(freeGB: 50));

        Assert.Equal(0, exitCode);
        Assert.Contains("**AI Model:** none\n", report);
        var record = Assert.Single(History().LoadAll());
        Assert.Equal("none", record.Model);
        Assert.StartsWith("(AI advice unavailable this run: ", record.Advice);
        Assert.Contains(record.Advice, report);
    }

    [Fact]
    public async Task The_fallback_model_that_answers_is_reported_and_recorded()
    {
        _ai.Replies.Enqueue(FakeAi.ModelNotSupported);

        var (_, report) = await RunAsync(Summary(freeGB: 50));

        var fallback = HuggingFaceClient.FallbackModels[1];
        Assert.Contains($"**AI Model:** {fallback}\n", report);
        var record = Assert.Single(History().LoadAll());
        Assert.Equal(fallback, record.Model);
        Assert.Equal("Keep it tidy.", record.Advice);
    }

    // The .NET wording is not ours to assert: take the reason from stderr and expect it elsewhere.
    private string TimeoutPlaceholder()
    {
        var line = Regex.Match(_stderr.ToString(), @"^Hugging Face API error: (.+?)\r?$", RegexOptions.Multiline);
        Assert.True(line.Success, "stderr has no 'Hugging Face API error:' line with a reason.");
        return $"(AI advice unavailable this run: {line.Groups[1].Value})";
    }

    private void AssertNothingWasSaved()
    {
        Assert.Empty(Directory.GetFiles(_directory, "WeeklyAIReport_*.md"));
        Assert.Empty(History().LoadAll());
    }

    private HistoryStore History() => new(_directory);

    private void Record(double daysAgo, double freeGB) =>
        History().AppendRun(new RunRecord(Now.AddDays(-daysAgo), false, "model", freeGB, freeGB, 0, [], "advice"));

    private static string Summary(double freeGB) =>
        "RUN_SUMMARY_JSON:" + JsonSerializer.Serialize(new RunSummary(Now, false, freeGB, freeGB, 0, []));

    private async Task<(int ExitCode, string Report)> RunAsync(
        string? summaryLine, TimeSpan? requestTimeout = null, IMaintenanceTaskFactory? tasks = null)
    {
        var exitCode = await RunOrchestratorAsync(summaryLine, requestTimeout, tasks);

        var report = File.ReadAllText(Assert.Single(Directory.GetFiles(_directory, "WeeklyAIReport_*.md")));
        return (exitCode, report.ReplaceLineEndings("\n"));
    }

    private async Task<int> RunOrchestratorAsync(
        string? summaryLine,
        TimeSpan? requestTimeout = null,
        IMaintenanceTaskFactory? tasks = null,
        CancellationToken ct = default)
    {
        File.WriteAllText(Path.Combine(_directory, "scan.txt"), $"{ScanText}\n{summaryLine}\n");
        var history = History();
        using var http = new HttpClient(_ai);
        if (requestTimeout is { } timeout)
            http.Timeout = timeout;
        var orchestrator = new MaintenanceOrchestrator(
            new PowerShellRunner(WriteStub(), "unused.ps1"),
            tasks ?? new NoTasks(),
            history,
            new HuggingFaceClient(http),
            new MaintenanceTools(history),
            new ReportWriter(_directory),
            _ => { });

        var options = new MaintenanceRunOptions(CleanMode: false, DeepClean: false, new HashSet<string>());

        // Console is process-wide; this is safe only because this collection runs on its own.
        var (stdout, stderr) = (Console.Out, Console.Error);
        Console.SetOut(_stdout);
        Console.SetError(_stderr);
        try
        {
            return await orchestrator.RunAsync(options, ct);
        }
        finally
        {
            Console.SetOut(stdout);
            Console.SetError(stderr);
        }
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

    // A factory whose one task only reports an outcome.
    private sealed class FakeTasks(Action? onRun = null) : IMaintenanceTaskFactory, IMaintenanceTask
    {
        public string Name => "fake-task";
        public string Description => "Does nothing.";
        public bool IsOptIn => true;

        public IEnumerable<IMaintenanceTask> CreateTasks(MaintenanceRunOptions options) => [this];

        public Task<MaintenanceTaskOutcome> RunAsync(MaintenanceTaskContext context, CancellationToken ct)
        {
            onRun?.Invoke();
            return Task.FromResult(new MaintenanceTaskOutcome(Name, "Plugin", 5, 3, Success: true, Log: "pretended"));
        }
    }

    private sealed class CancellingContent(CancellationTokenSource run) : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            run.Cancel();
            return Task.CompletedTask;
        }

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }

    private sealed class TaskList(params IMaintenanceTask[] tasks) : IMaintenanceTaskFactory
    {
        public Action? OnCreate { get; init; }

        public IEnumerable<IMaintenanceTask> CreateTasks(MaintenanceRunOptions options)
        {
            OnCreate?.Invoke();
            return tasks;
        }
    }

    private sealed class FakeTask(string name, Action onRun) : IMaintenanceTask
    {
        public string Name => name;
        public string Description => "Does nothing to the machine.";
        public bool IsOptIn => true;

        public Task<MaintenanceTaskOutcome> RunAsync(MaintenanceTaskContext context, CancellationToken ct)
        {
            onRun();
            return Task.FromResult(new MaintenanceTaskOutcome(Name, "Plugin", 0, null, Success: true));
        }
    }

    // Answers each request with the next queued reply, and with advice once the queue is empty.
    private sealed class FakeAi : HttpMessageHandler
    {
        public HttpStatusCode Status { get; set; } = HttpStatusCode.OK;
        public Queue<Func<CancellationToken, Task<HttpResponseMessage>>> Replies { get; } = new();
        public List<string> Requests { get; } = [];

        // Never answers: ends only when the client times out or the run is cancelled.
        public static async Task<HttpResponseMessage> Hang(CancellationToken ct)
        {
            await Task.Delay(Timeout.Infinite, ct);
            throw new InvalidOperationException("Unreachable.");
        }

        public static Task<HttpResponseMessage> ToolCall(CancellationToken ct) => Json(HttpStatusCode.OK,
            """{"choices":[{"message":{"role":"assistant","tool_calls":[{"id":"1","type":"function","function":{"name":"get_disk_space_forecast","arguments":"{}"}}]}}]}""");

        public static Task<HttpResponseMessage> ModelNotSupported(CancellationToken ct) => Json(HttpStatusCode.BadRequest,
            """{"error":{"code":"model_not_supported","message":"not supported"}}""");

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Requests.Add(await request.Content!.ReadAsStringAsync(ct));
            if (Replies.TryDequeue(out var reply))
                return await reply(ct);

            return await Json(Status, """{"choices":[{"message":{"role":"assistant","content":"Keep it tidy."}}]}""");
        }

        private static Task<HttpResponseMessage> Json(HttpStatusCode status, string body) =>
            Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
    }
}
