using CommunityToolkit.Mvvm.Input;
using GoodbyeSakura.Services;

namespace GoodbyeSakura.ViewModels.Pages;

public partial class HomePageViewModel : PageViewModelBase
{
    public override string Title => "主页";

    public string Subtitle { get; } = "欢迎使用 Goodbye, Sakura";

    public string Description { get; } =
        "这是基于 Avalonia 12.1 与 FluentAvalonia 的设置风格主界面。左侧侧边栏可折叠为汉堡菜单小图标。";

    [RelayCommand]
    private void OpenOobe()
    {
        OobeWindowService.Show();
    }
}
