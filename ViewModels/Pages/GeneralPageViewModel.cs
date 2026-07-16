using CommunityToolkit.Mvvm.ComponentModel;

namespace GoodbyeSakura.ViewModels.Pages;

public partial class GeneralPageViewModel : PageViewModelBase
{
    public override string Title => "常规";

    public string[] LanguageOptions { get; } = ["简体中文", "English", "日本語"];

    [ObservableProperty]
    private string _selectedLanguage = "简体中文";

    [ObservableProperty]
    private bool _launchOnStartup;

    [ObservableProperty]
    private bool _minimizeToTray = true;

    [ObservableProperty]
    private bool _checkUpdatesOnStart = true;
}
