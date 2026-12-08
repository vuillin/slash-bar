using System.IO;
using System.Text;

namespace SlashBar.Modules;

/// <summary>
/// Crash journal: %LocalAppData%\SlashBar\logs\crash.log.
/// Never throws: a logger that crashes would make the crash worse.
/// </summary>
public static class CrashLog {

    private const long MaxBytes = 1024 * 1024; // ~1 MB, then rotate to crash.log.old

    private static readonly object _lock = new();

    private static readonly string AppVersion =
        typeof(CrashLog).Assembly.GetName().Version?.ToString(3) ?? "?";

    public static string LogDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SlashBar", "logs");

    public static string FilePath { get; } = Path.Combine(LogDirectory, "crash.log");


    /// <summary>Appends an exception to the journal.</summary>
    /// <param name="source">Where it was caught: "Dispatcher", "AppDomain", "Task"...</param>
    public static void Write(string source, Exception? ex) {
        try {
            var sb = new StringBuilder();
            sb.AppendLine($"===== {DateTime.Now:yyyy-MM-dd HH:mm:ss} · {source} · v{AppVersion} =====");
            sb.AppendLine(ex?.ToString() ?? "(no exception object)");
            sb.AppendLine();

            lock (_lock) {
                Directory.CreateDirectory(LogDirectory);
                RotateIfTooBig();
                File.AppendAllText(FilePath, sb.ToString());
            }
        } catch {
            
        }
    }


    private static void RotateIfTooBig() {
        var info = new FileInfo(FilePath);
        if (!info.Exists || info.Length < MaxBytes)
            return;

        File.Move(FilePath, FilePath + ".old", overwrite: true);
    }
}
