namespace SoftwareFactory;

/// <summary>Finds added code that repeats code found elsewhere. Moving code is fine: then it exists once.</summary>
public static class Duplicates
{
    private sealed record Line(string File, int Number, string Text);

    public static IReadOnlyList<string> Find(IEnumerable<PatchLine> added, IReadOnlyDictionary<string, string[]> files, int minLines)
    {
        var isNew = added.Select(l => (l.File, l.Number)).ToHashSet();
        var blocks = files.SelectMany(f => Blocks(f.Key, f.Value, minLines)).ToList();
        var places = blocks.ToLookup(b => string.Join('\n', b.Select(l => l.Text)));

        List<string> found = [];
        var reported = new HashSet<(string, int)>();
        foreach (var block in blocks)
        {
            if (!block.All(l => isNew.Contains((l.File, l.Number))) || block.Any(l => reported.Contains((l.File, l.Number)))) continue;
            // A run of similar lines overlaps with itself; only a separate place is a second copy.
            var copy = places[string.Join('\n', block.Select(l => l.Text))]
                .FirstOrDefault(o => o[0].File != block[0].File || o[^1].Number < block[0].Number || o[0].Number > block[^1].Number);
            if (copy is null) continue;
            found.Add($"{block[0].File}:{block[0].Number} repeats {copy[0].File}:{copy[0].Number}");
            foreach (var l in block.Concat(copy)) reported.Add((l.File, l.Number));
        }
        return found;
    }

    private static IEnumerable<Line[]> Blocks(string file, string[] text, int size)
    {
        var lines = text.Select((t, i) => new Line(file, i + 1, string.Join(' ', t.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))))
            .Where(l => SaysSomething(l.Text)).ToArray();
        for (var i = 0; i + size <= lines.Length; i++) yield return lines[i..(i + size)];
    }

    // Braces, imports and comments repeat everywhere and prove nothing.
    private static bool SaysSomething(string line) =>
        line.Any(char.IsLetterOrDigit) && !new[] { "using ", "namespace ", "//", "#", "/*", "*" }.Any(p => line.StartsWith(p, StringComparison.Ordinal));
}
