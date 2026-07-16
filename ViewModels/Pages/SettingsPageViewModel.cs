using CommunityToolkit.Mvvm.ComponentModel;
using GoodbyeSakura.Services;

namespace GoodbyeSakura.ViewModels.Pages;

public partial class SettingsPageViewModel : PageViewModelBase
{
    public override string Title => "设置";

    public string[] ThemeOptions { get; } = ["跟随系统", "浅色", "深色"];

    [ObservableProperty]
    private string _selectedTheme = "跟随系统";

    [ObservableProperty]
    private bool _useMicaBackdrop = true;

    [ObservableProperty]
    private bool _useTransparencyEffects = true;

    public string[] LanguageOptions { get; } = ["简体中文", "English", "日本語"];

    [ObservableProperty]
    private string _selectedLanguage = "简体中文";

    [ObservableProperty]
    private bool _launchOnStartup;

    [ObservableProperty]
    private bool _minimizeToTray = true;

    [ObservableProperty]
    private bool _checkUpdatesOnStart = true;

    partial void OnSelectedThemeChanged(string value)
    {
        var mode = value switch
        {
            "浅色" => AppThemeMode.Light,
            "深色" => AppThemeMode.Dark,
            _ => AppThemeMode.System,
        };

        AppThemeService.Apply(mode);
    }
}
