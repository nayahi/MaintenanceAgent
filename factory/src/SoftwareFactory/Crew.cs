using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SoftwareFactory;

/// <summary>Ends work on one item. The queue moves on to the next one; nothing waits for a person.</summary>
public sealed class ParkException(string reason) : Exception(reason);

/// <summary>Prompts come from the orchestrator's own checkout, so a builder cannot rewrite its instructions.</summary>
public sealed partial class PromptBook(string directory)
{
    [GeneratedRegex(@"\{\{(\w+)\}\}")]
    private static partial Regex Placeholder();

    public string Render(string role, IReadOnlyDictionary<string, string> values)
    {
        var shared = File.ReadAllText(Path.Combine(directory, "_shared.md"));
        var template = File.ReadAllText(Path.Combine(directory, $"{role}.md"));
        // One pass over the template: text that came from an issue is never expanded a second time.
        return shared + "\n\n" + Placeholder().Replace(template, m => values.TryGetValue(m.Groups[1].Value, out var v) ? v
            : throw new InvalidOperationException($"Prompt '{role}' needs a value for '{m.Groups[1].Value}'."));
    }
}

/// <summary>Runs a role, enforces the money and time limits, and records the result.</summary>
public sealed class Crew(Policy policy, PromptBook prompts, IAgent agent, Ledger ledger)
{
    private const int Tries = 2;

    public async Task<T> AskAsync<T>(string role, string directory, IReadOnlyDictionary<string, string> values,
        CancellationToken ct, Rung? rung = null)
    {
        var config = policy.Roles[role];
        if (rung is not null) config = config with { Model = rung.Model, Effort = rung.Effort };
        var prompt = prompts.Render(role, values);

        for (var attempt = 1; ; attempt++)
        {
            var left = policy.Limits.MaxRunUsd - ledger.CostUsd;
            if (left < 0.05m) throw new ParkException($"The run used its budget of ${policy.Limits.MaxRunUsd:0.00} before '{role}'.");

            var clock = Stopwatch.StartNew();
            try
            {
                var reply = await agent.RunAsync(new AgentRequest(role, config, prompt, Schema.For<T>(), directory,
                    Math.Min(config.MaxUsd, left), TimeSpan.FromMinutes(policy.Limits.StageTimeoutMinutes)), ct);
                var value = JsonSerializer.Deserialize<T>(reply.Json, Json.Options)
                    ?? throw new AgentException("The reply was null.", reply.CostUsd);
                ledger.Add(role, config.Model, "answered", reply.CostUsd, clock.Elapsed);
                return value;
            }
            catch (Exception ex) when (ex is AgentException or JsonException)
            {
                ledger.Add(role, config.Model, $"failed: {ex.Message}", (ex as AgentException)?.CostUsd ?? 0, clock.Elapsed);
                if (attempt >= Tries) throw new ParkException($"'{role}' gave no usable answer after {Tries} tries. Last error: {ex.Message}");
            }
        }
    }
}
