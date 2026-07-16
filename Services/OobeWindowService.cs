using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using GoodbyeSakura.ViewModels;
using GoodbyeSakura.Views;

namespace GoodbyeSakura.Services;

public static class OobeWindowService
{
    private static OobeWindow? _current;

    public static void Show()
    {
        if (_current is { IsVisible: true })
        {
            _current.Activate();
            return;
        }

        var window = new OobeWindow
        {
            DataContext = new OobeWindowViewModel(),
        };

        _current = window;
        window.Closed += (_, _) =>
        {
            if (ReferenceEquals(_current, window))
                _current = null;
        };

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
            && desktop.MainWindow is not null)
        {
            window.Show(desktop.MainWindow);
        }
        else
        {
            window.Show();
        }
    }

    public static void Close()
    {
        _current?.Close();
        _current = null;
    }
}
