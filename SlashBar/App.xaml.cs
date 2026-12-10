using System.Windows;
using System.Windows.Threading;
using SlashBar.Modules;
using SlashBar.Modules.Awake;
using SlashBar.Modules.Clipboard;
using SlashBar.Modules.Color;
using SlashBar.Modules.Memo;
using SlashBar.Modules.Pin;
using SlashBar.Modules.Calendar;
using SlashBar.Modules.Settings;
using SlashBar.Modules.Weather;
using SlashBar.Modules.Native;

namespace SlashBar;

public partial class App : System.Windows.Application {

    private TrayIcon? _tray;

    // local = one instance per Windows session
    private const string InstanceMutexName = @"Local\SlashBar-5F3A9C2E-8B1D-4E7A-9C6F-2D4B8E1A7C30";
    private Mutex? _instanceMutex;

    private const string ShowEventName = @"Local\SlashBar-Show-5F3A9C2E-8B1D-4E7A-9C6F-2D4B8E1A7C30";
    private EventWaitHandle? _showEvent;
    private RegisteredWaitHandle? _showWait;

    // anti-loop guard for UI errors (used by OnDispatcherUnhandledException)
    private int _uiErrorCount;
    private DateTime _uiErrorWindowStart;

    protected override void OnStartup(StartupEventArgs e) {
        RegisterCrashHandlers(); // first: also covers ThemeBook, TrayIcon, ...

        if (!TryClaimSingleInstance()) {
            NativeMethods.AllowSetForegroundWindow(NativeMethods.AsfwAny);
            if (EventWaitHandle.TryOpenExisting(ShowEventName, out var show)) {
                using (show)
                    show.Set();
            }

            StartupUri = null;
            Shutdown();
            return;
        }

        ListenForShowRequests();

        ThemeBook.Apply();
        ThemeBook.StartWatching();
        base.OnStartup(e);
        _tray = new TrayIcon();
        Task.Run(() => SlashBar.Modules.Apps.AppIndex.GetAll());
    }

    protected override void OnExit(ExitEventArgs e) {

        if (_instanceMutex is null) {
            base.OnExit(e);
            return;
        }

        _tray?.Dispose();

        AwakeSession.Disable();
        PinSession.UnpinAll();
        ClipboardHistory.Watcher.Stop();
        ColorPanelWindow.Shutdown();
        FlushStores();

        _showWait?.Unregister(null);
        _showEvent?.Dispose();

        _instanceMutex.ReleaseMutex();
        _instanceMutex.Dispose();

        base.OnExit(e);
    }


    // ---------- Crash handling ----------

    private void RegisterCrashHandlers() {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
    }

    /// <summary>True if we are the first SlashBar. False if one is already running.</summary>
    private bool TryClaimSingleInstance() {
        _instanceMutex = new Mutex(initiallyOwned: true, InstanceMutexName, out bool createdNew);
        if (createdNew)
            return true;

        _instanceMutex.Dispose();
        _instanceMutex = null;
        return false;
    }

    private void ListenForShowRequests() {
        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        _showWait = ThreadPool.RegisterWaitForSingleObject(
            _showEvent,
            (_, _) => Dispatcher.InvokeAsync(() => {
                if (MainWindow is MainWindow bar)
                    bar.ShowBar();
            }),
            null,
            Timeout.Infinite,
            executeOnlyOnce: false);
    }

    /// <summary>UI thread: almost every error lands here. We can keep the app alive.</summary>
    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e) {
        CrashLog.Write("Dispatcher", e.Exception);
        e.Handled = true;

        var now = DateTime.Now;
        if (now - _uiErrorWindowStart > TimeSpan.FromSeconds(10)) {
            _uiErrorWindowStart = now;
            _uiErrorCount = 0;
        }
        _uiErrorCount++;
        if (_uiErrorCount > 3)
            return;

        try {
            AppToast.ShowError("Unexpected error (details in crash.log)");
        } catch {}
    }

    /// <summary>Any other thread: the process is going down, we can only leave a trace.</summary>
    private static void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e) {
        CrashLog.Write(e.IsTerminating ? "AppDomain (fatal)" : "AppDomain", e.ExceptionObject as Exception);

        if (e.IsTerminating) {
            try {
                FlushStores();
            }
            catch {
            }
        }
    }

    /// <summary>Faulted Task that nobody awaited (e.g. the AppIndex Task.Run above).</summary>
    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e) {
        CrashLog.Write("Task", e.Exception);
        e.SetObserved();
    }


    /// <summary>Writes every store to disk. Used on normal exit and on a fatal crash.</summary>
    private static void FlushStores() {
        ClipboardHistory.Store.Flush();
        MemoBook.Store.Flush();
        ColorHistory.Store.Flush();
        CalendarBook.Store.Flush();
        SettingsBook.Store.Flush();
        WeatherCacheStore.Flush();
        WeatherLocationStore.Flush();
    }
}
