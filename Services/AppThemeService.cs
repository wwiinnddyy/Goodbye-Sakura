using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using Avalonia.Threading;
using FluentAvalonia.Styling;

namespace GoodbyeSakura.Services;

public enum AppThemeMode
{
    System,
    Light,
    Dark,
}

/// <summary>
/// Applies app theme. FluentAvalonia's PreferSystemTheme must be toggled off
/// when forcing Light/Dark, otherwise system settings keep winning.
/// </summary>
public static class AppThemeService
{
    public static void Apply(AppThemeMode mode)
    {
        Dispatcher.UIThread.Post(() => ApplyCore(mode), DispatcherPriority.Background);
    }

    private static void ApplyCore(AppThemeMode mode)
    {
        var app = Application.Current;
        if (app is null)
            return;

        var faTheme = FindFluentAvaloniaTheme(app);
        if (faTheme is not null)
        {
            // Only follow OS when user explicitly chose "System".
            faTheme.PreferSystemTheme = mode == AppThemeMode.System;
        }

        app.RequestedThemeVariant = mode switch
        {
            AppThemeMode.Light => ThemeVariant.Light,
            AppThemeMode.Dark => ThemeVariant.Dark,
            _ => ThemeVariant.Default,
        };

        // Keep Win32 chrome (caption buttons / frame) in sync with the chosen theme.
        if (faTheme is not null
            && app.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop
            && desktop.MainWindow is Window window)
        {
            var forced = mode switch
            {
                AppThemeMode.Light => ThemeVariant.Light,
                AppThemeMode.Dark => ThemeVariant.Dark,
                _ => app.ActualThemeVariant,
            };

            faTheme.ForceWin32WindowToTheme(window, forced);
        }
    }

    private static FluentAvaloniaTheme? FindFluentAvaloniaTheme(Application app)
    {
        foreach (var style in app.Styles)
        {
            if (style is FluentAvaloniaTheme theme)
                return theme;
        }

        return null;
    }
}
