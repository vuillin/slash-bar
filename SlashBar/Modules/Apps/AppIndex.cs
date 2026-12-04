using System.IO;

namespace SlashBar.Modules.Apps;

public static class AppIndex {

    private static readonly object Gate = new();
    private static IReadOnlyList<AppEntry>? _apps;

    public static IReadOnlyList<AppEntry> GetAll() {
        lock (Gate)
            return _apps ??= Scan();
    }

    public static void Invalidate() {
        lock (Gate)
            _apps = null;   
    }

    private static IReadOnlyList<AppEntry> Scan() {
        var roots = new [] {
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
        };

        var options = new EnumerationOptions {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true
        };

        var byName = new Dictionary<string, AppEntry>(StringComparer.OrdinalIgnoreCase);

        foreach (var root in roots) {
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
                continue;

            foreach (var file in Directory.EnumerateFiles(root, "*.lnk", options)) {
                var name = Path.GetFileNameWithoutExtension(file);

                if (name.Contains("uninstall", StringComparison.OrdinalIgnoreCase))
                    continue;

                byName.TryAdd(name, new AppEntry(name, file));
            }
        }

        return byName.Values
            .OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

}