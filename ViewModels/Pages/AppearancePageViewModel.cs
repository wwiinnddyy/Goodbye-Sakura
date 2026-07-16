using CommunityToolkit.Mvvm.ComponentModel;
using GoodbyeSakura.Services;

namespace GoodbyeSakura.ViewModels.Pages;

public partial class AppearancePageViewModel : PageViewModelBase
{
    public override string Title => "外观";

    public string[] ThemeOptions { get; } = ["跟随系统", "浅色", "深色"];

    [ObservableProperty]
    private string _selectedTheme = "跟随系统";

    [ObservableProperty]
    private bool _useMicaBackdrop = true;

    [ObservableProperty]
    private bool _useTransparencyEffects = true;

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
