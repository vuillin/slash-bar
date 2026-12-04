using System.IO;
using System.Runtime.InteropServices;

namespace SlashBar.Modules.Apps;

public static class AppIndex {

    private const string AppsFolderPrefix = @"shell:AppsFolder\";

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
        var byName = new Dictionary<string, AppEntry>(StringComparer.OrdinalIgnoreCase);

        // .lnk first: on duplicate names, the Start Menu shortcut wins
        AddStartMenuShortcuts(byName);
        AddAppsFolder(byName);

        return byName.Values
            .OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static bool IsUninstaller(string name) =>
        name.Contains("uninstall", StringComparison.OrdinalIgnoreCase);


    // --- Start Menu .lnk shortcuts ---

    private static void AddStartMenuShortcuts(Dictionary<string, AppEntry> byName) {
        var roots = new[] {
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
        };

        var options = new EnumerationOptions {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true
        };

        foreach (var root in roots) {
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
                continue;

            foreach (var file in Directory.EnumerateFiles(root, "*.lnk", options)) {
                var name = Path.GetFileNameWithoutExtension(file);

                if (IsUninstaller(name))
                    continue;

                byName.TryAdd(name, new AppEntry(name, file));
            }
        }
    }


    // --- shell:AppsFolder (Store / packaged apps: Calculator, Settings, Terminal…) ---

    private static void AddAppsFolder(Dictionary<string, AppEntry> byName) {
        IReadOnlyList<(string Name, string Id)> items = [];

        // Shell COM objects expect an STA thread; Task.Run threads are MTA
        var thread = new Thread(() => {
            try {
                items = ReadAppsFolder();
            }
            catch (Exception ex) when (ex is COMException or InvalidCastException or Microsoft.CSharp.RuntimeBinder.RuntimeBinderException) {
                // Shell unavailable → keep .lnk results only
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        thread.Join(TimeSpan.FromSeconds(10));

        foreach (var (name, id) in items) {
            if (IsUninstaller(name))
                continue;

            // "shell:AppsFolder\<AppUserModelID>" opens via ShellExecute, like a .lnk
            byName.TryAdd(name, new AppEntry(name, AppsFolderPrefix + id));
        }
    }

    private static List<(string Name, string Id)> ReadAppsFolder() {
        var result = new List<(string Name, string Id)>();

        var shellType = Type.GetTypeFromProgID("Shell.Application");
        if (shellType is null)
            return result;

        dynamic shell = Activator.CreateInstance(shellType)!;
        try {
            dynamic? folder = shell.NameSpace("shell:AppsFolder");
            if (folder is null)
                return result;

            foreach (dynamic item in folder.Items()) {
                string? name = item.Name;
                string? id = item.Path;   // AppUserModelID, e.g. Microsoft.WindowsCalculator_8wekyb3d8bbwe!App

                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(id))
                    result.Add((name.Trim(), id.Trim()));
            }
        }
        finally {
            Marshal.FinalReleaseComObject(shell);
        }

        return result;
    }
}
