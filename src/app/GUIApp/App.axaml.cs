using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using GUIApp.Services;
using GUIApp.ViewModels;
using GUIApp.Views;

namespace GUIApp;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();
            var viewModel = new MainViewModel(new FileDialogService(window));
            window.DataContext = viewModel;
            desktop.MainWindow = window;

            // Błąd w wątku UI (np. w poleceniu) jest pokazywany w oknie zamiast zamykać aplikację.
            Dispatcher.UIThread.UnhandledException += (_, e) =>
            {
                viewModel.ReportError(e.Exception);
                e.Handled = true;
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
