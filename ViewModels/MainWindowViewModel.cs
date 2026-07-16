using CommunityToolkit.Mvvm.ComponentModel;
using GoodbyeSakura.ViewModels.Pages;

namespace GoodbyeSakura.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly HomePageViewModel _homePage = new();
    private readonly AppearancePageViewModel _appearancePage = new();
    private readonly GeneralPageViewModel _generalPage = new();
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
            "Appearance" => _appearancePage,
            "General" => _generalPage,
            "About" => _aboutPage,
            _ => _homePage,
        };
    }
}
