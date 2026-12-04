using System.Windows;
using System.Windows.Input;
using SlashBar.Modules;
using SlashBar.Modules.Apps;

namespace SlashBar;

public partial class MainWindow : Window {

    private readonly ModuleRegistry _modules = new();

    public MainWindow() {
        InitializeComponent();

        InitShortcuts();
        PositionAtBottom();

        Loaded += OnLoaded;

        PreviewKeyDown += (_, e) => {
            if (e.Key == Key.Escape) {
                AnimateClose();
                e.Handled = true;
            }
            else if (e.Key == Key.Tab) {
                if (AcceptCompletion())
                    e.Handled = true;
            }
            else if (e.Key == Key.Down) {
                if (CycleCompletion(reverse: false) || NavigateHistory(reverse: false))
                    e.Handled = true;
            }
            else if (e.Key == Key.Up) {
                if (CycleCompletion(reverse: true) || NavigateHistory(reverse: true))
                    e.Handled = true;
            }
        };

        SearchBox.KeyDown += (_, e) => {
            if (e.Key == Key.Enter) {
                SubmitCommand();
                e.Handled = true;
            }
        };

        SearchBox.TextChanged += (_, _) => {
            if (_applyingCompletion)
                return;

            // manual typing → exit history navigation
            if (_historyIndex >= 0)
                ResetHistoryNavigation();

            _completionIndex = 0;
            UpdateSuggestions();
        };
    }

    private void SubmitCommand() {
        // Enter runs the highlighted line
        if (SelectedApp is { } app) {
            LaunchApp(app);
            return;
        }

        // a module is highlighted but not fully typed ("ca") → complete it, like Tab
        if (_moduleCompletions.Count > 0 && !_modules.TryResolve(SearchBox.Text, out _, out _)) {
            AcceptCompletion();
            return;
        }

        ExecuteShortcut(SearchBox.Text);
    }

    private async void ExecuteShortcut(string command) {
        try {
            var (ok, result) = await _modules.TryExecuteAsync(command);
            if (!ok)
                return;

            ShowResult(command, result);
        }
        catch (Exception ex) {
            AppToast.ShowError(ex.Message);
            AnimateClose();
        }
    }

    private void LaunchApp(AppEntry app) {
        try {
            ShowResult(app.Name, AppLauncher.Launch(app));
        }
        catch (Exception ex) {
            AppToast.ShowError(ex.Message);
            AnimateClose();
        }
    }

    private void ShowResult(string historyEntry, ModuleResult result) {
        _commandHistory.Add(historyEntry);

        if (result.Kind == ModuleResultKind.Success)
            AppToast.ShowSuccess(result.Message, result.Detail, result.DurationMs ?? 1600);
        else if (result.Kind == ModuleResultKind.Fail)
            AppToast.ShowError(result.Message);

        AnimateClose();
    }
}
