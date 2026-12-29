using System.Globalization;
using System.Text.Json;

namespace SoftwareFactory;

public sealed record AgentRequest(string Role, RoleConfig Config, string Prompt, string Schema, string Directory, decimal BudgetUsd, TimeSpan Timeout);
public sealed record AgentReply(string Json, decimal CostUsd, int Turns);

public class AgentException(string message, decimal costUsd = 0) : Exception(message)
{
    public decimal CostUsd { get; } = costUsd;
}

public interface IAgent
{
    Task<AgentReply> RunAsync(AgentRequest request, CancellationToken ct);
}

/// <summary>Runs one stage as one headless Claude Code process: fresh context, typed answer, own budget.</summary>
public sealed class ClaudeAgent(IProcessRunner processes) : IAgent
{
    public async Task<AgentReply> RunAsync(AgentRequest request, CancellationToken ct)
    {
        List<string> args =
        [
            "-p",
            "--model", request.Config.Model,
            "--effort", request.Config.Effort,
            "--output-format", "json",
            "--json-schema", request.Schema,
            "--max-budget-usd", request.BudgetUsd.ToString("0.00", CultureInfo.InvariantCulture),
            // Restricted: file tools stay inside the worktree, and settings or hooks an agent wrote are not loaded.
            "--restricted",
            "--strict-mcp-config",
            // dontAsk: anything not allowed is refused at once. A prompt nobody can answer would hang the line.
            "--permission-mode", "dontAsk",
            // A saved transcript would let the builder read the verifier's hidden scenarios.
            "--no-session-persistence",
            "--tools", string.Join(',', request.Config.Tools),
        ];
        if (request.Config.Allow.Count > 0) args.AddRange(["--allowedTools", string.Join(',', request.Config.Allow)]);

        // The prompt goes over stdin: it does not fit a Windows command line, and it stays out of process listings.
        var result = await processes.RunAsync("claude", args, request.Directory, request.Prompt, request.Timeout, ct: ct);
        return Parse(result);
    }

    public static AgentReply Parse(ProcessResult result)
    {
        JsonElement root;
        try { root = JsonDocument.Parse(result.StdOut).RootElement; }
        catch (JsonException) { throw new AgentException($"No JSON from the agent (exit {result.ExitCode}): {Tail(result.Combined)}"); }

        var cost = root.TryGetProperty("total_cost_usd", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetDecimal() : 0m;
        var turns = root.TryGetProperty("num_turns", out var t) && t.ValueKind == JsonValueKind.Number ? t.GetInt32() : 0;
        var failed = root.TryGetProperty("is_error", out var e) && e.ValueKind == JsonValueKind.True;
        if (failed || !root.TryGetProperty("structured_output", out var output) || output.ValueKind != JsonValueKind.Object)
        {
            var why = root.TryGetProperty("subtype", out var s) ? s.ToString() : "unknown";
            var text = root.TryGetProperty("result", out var r) ? r.ToString() : "";
            throw new AgentException($"The agent did not finish ({why}): {Tail(text)}", cost);
        }
        return new AgentReply(output.GetRawText(), cost, turns);
    }

    private static string Tail(string text) => text.Length <= 1500 ? text.Trim() : "..." + text[^1500..].Trim();
}
