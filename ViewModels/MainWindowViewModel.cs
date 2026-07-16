using CommunityToolkit.Mvvm.ComponentModel;
using GoodbyeSakura.ViewModels.Pages;

namespace GoodbyeSakura.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly HomePageViewModel _homePage = new();
    private readonly AppManagementPageViewModel _appManagementPage = new();
    private readonly OnboardingPageViewModel _onboardingPage = new();
    private readonly SettingsPageViewModel _settingsPage = new();
    private readonly AboutPageViewModel _aboutPage = new();

    public MainWindowViewModel()
    {
        CurrentPage = _homePage;
    }

    [ObservableProperty]
    private PageViewModelBase _currentPage;

    public void NavigateTo(string? tag)
    {
        CurrentPage = tag switch
        {
            "AppManagement" => _appManagementPage,
            "Onboarding" => _onboardingPage,
            "Settings" => _settingsPage,
            "About" => _aboutPage,
            _ => _homePage,
        };
    }
}
