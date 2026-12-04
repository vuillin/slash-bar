using System.ComponentModel;
using System.Diagnostics;

namespace SlashBar.Modules.Apps;

public static class AppLauncher {

    private const int ErrorCancelled = 1223;


    public static ModuleResult Launch(AppEntry app) {
        try {
            Process.Start(new ProcessStartInfo {
                FileName = app.Path,
                UseShellExecute = true
            });
            return ModuleResult.None;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled) {
            // user clicked "No" on the UAC prompt → not an error
            return ModuleResult.None;
        }
        catch (Win32Exception) {
            return ModuleResult.Error($"Cannot open {app.Name}");
        }
    }


    public static ModuleResult LaunchBest(string query) {
        var best = FuzzyMatcher.Search(query, AppIndex.GetAll(), max: 1);
        if (best.Count == 0)
            return ModuleResult.Error("No app found");

        return Launch(best[0]);
    }
}