using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SoftwareFactory;

/// <summary>Adapter to Jira Cloud: finds stories and answers on them. Nothing outside this class knows Jira's words.</summary>
public sealed partial class Jira(HttpClient http, string query)
{
    public sealed record Story(string Key, string Title, string Body, string Url);

    [GeneratedRegex(@"<!-- factory: jira ([A-Z][A-Z0-9_]*-\d+) -->")]
    private static partial Regex Marker();

    public static string Mark(string key) => $"<!-- factory: jira {key} -->";
    public static string? KeyIn(string issueBody) => Marker().Match(issueBody) is { Success: true } m ? m.Groups[1].Value : null;

    /// <returns>Null when Jira is not set up on this machine.</returns>
    public static Jira? FromEnvironment(string query)
    {
        string?[] settings = [.. new[] { "JIRA_BASE_URL", "JIRA_EMAIL", "JIRA_API_TOKEN" }.Select(Environment.GetEnvironmentVariable)];
        if (settings.All(string.IsNullOrEmpty)) return null;
        if (settings.Any(string.IsNullOrEmpty) || !Uri.TryCreate(settings[0]!.TrimEnd('/') + "/", UriKind.Absolute, out var url) || url.Scheme != Uri.UriSchemeHttps)
            throw new InvalidOperationException("For Jira, set JIRA_BASE_URL (https), JIRA_EMAIL and JIRA_API_TOKEN, or none of them.");
        var http = new HttpClient { BaseAddress = url, Timeout = TimeSpan.FromSeconds(60) };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{settings[1]}:{settings[2]}")));
        return new Jira(http, query);
    }

    /// <summary>Reads on past stories that were brought in before, or they would hide the new ones for good.</summary>
    public async Task<IReadOnlyList<Story>> FindNewAsync(IReadOnlySet<string> known, int max, CancellationToken ct)
    {
        List<Story> found = [];
        string? page = null;
        do
        {
            // Version 2 returns the description as text; version 3 returns a document tree.
            var body = new Dictionary<string, object> { ["jql"] = query, ["maxResults"] = 100, ["fields"] = new[] { "summary", "description" } };
            if (page is not null) body["nextPageToken"] = page;
            var answer = await SendAsync("rest/api/2/search/jql", body, ct);
            foreach (var issue in answer.GetProperty("issues").EnumerateArray())
            {
                var key = issue.GetProperty("key").GetString()!;
                if (known.Contains(key)) continue;
                var fields = issue.GetProperty("fields");
                found.Add(new Story(key, fields.GetProperty("summary").GetString() ?? key,
                    fields.TryGetProperty("description", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString()! : "", $"{http.BaseAddress}browse/{key}"));
                if (found.Count == max) return found;
            }
            page = answer.TryGetProperty("nextPageToken", out var next) ? next.GetString() : null;
        } while (page is not null);
        return found;
    }

    public Task CommentAsync(string key, string text, CancellationToken ct = default) =>
        SendAsync($"rest/api/2/issue/{key}/comment", new { body = text }, ct);

    private async Task<JsonElement> SendAsync(string path, object body, CancellationToken ct)
    {
        try
        {
            using var response = await http.PostAsJsonAsync(path, body, ct);
            var text = await response.Content.ReadAsStringAsync(ct);
            return response.IsSuccessStatusCode ? JsonDocument.Parse(text).RootElement
                : throw new InvalidOperationException($"Jira {path} answered {(int)response.StatusCode}: {text[..Math.Min(text.Length, 500)]}");
        }
        catch (HttpRequestException ex) { throw new InvalidOperationException($"Jira cannot be reached: {ex.Message}"); }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested) { throw new InvalidOperationException("Jira did not answer within 60 seconds."); }
    }
}
