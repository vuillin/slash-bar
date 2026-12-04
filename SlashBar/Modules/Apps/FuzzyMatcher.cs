namespace SlashBar.Modules.Apps;

public static class FuzzyMatcher {

    private static readonly char[] WordSeparators = [' ', '-', '_', '.', '(', ')'];


    // 0 = no match. Higher = better.
    public static int Score(string query, string name) {
        query = query.Trim();
        if (query.Length == 0 || name.Length == 0)
            return 0;

        if (name.Equals(query, StringComparison.OrdinalIgnoreCase))
            return 1000;

        if (name.StartsWith(query, StringComparison.OrdinalIgnoreCase))
            return 800 - LengthPenalty(name);

        if (AnyWordStartsWith(name, query))
            return 600 - LengthPenalty(name);

        if (Initials(name).StartsWith(query, StringComparison.OrdinalIgnoreCase))
            return 500;

        if (name.Contains(query, StringComparison.OrdinalIgnoreCase))
            return 300 - LengthPenalty(name);

        if (query.Length >= 2 && IsSubsequence(query, name))
            return 100;

        return 0;
    }


    public static IReadOnlyList<AppEntry> Search(string query, IReadOnlyList<AppEntry> apps, int max = 5) =>
        apps
            .Select(app => (App: app, Score: Score(query, app.Name)))
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.App.Name, StringComparer.OrdinalIgnoreCase)
            .Take(max)
            .Select(x => x.App)
            .ToList();


    private static int LengthPenalty(string name) =>
        Math.Min(name.Length, 99);


    private static string[] Words(string name) =>
        name.Split(WordSeparators, StringSplitOptions.RemoveEmptyEntries);


    private static bool AnyWordStartsWith(string name, string query) =>
        Words(name).Any(w => w.StartsWith(query, StringComparison.OrdinalIgnoreCase));


        // "Visual Studio Code" → "VSC"
    private static string Initials(string name) =>
        string.Concat(Words(name).Select(w => w[0]));


    // "vscd" in "Visual Studio Code": v…s…c…d, in order
    private static bool IsSubsequence(string query, string name) {
        var i = 0;
        foreach (var ch in name) {
            if (char.ToLowerInvariant(ch) == char.ToLowerInvariant(query[i])) {
                i++;
                if (i == query.Length)
                    return true;
            }
        }
        return false;
    }

}