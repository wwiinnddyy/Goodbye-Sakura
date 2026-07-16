using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GoodbyeSakura.Services;

namespace GoodbyeSakura.ViewModels;

public partial class OobeWindowViewModel : ViewModelBase
{
    public string Title { get; } = "OOBE";

    public string Headline { get; } = "欢迎";

    public string Description { get; } =
        "这是全屏 OOBE 类型窗口。后续可在此放置首次运行引导步骤。";

    [RelayCommand]
    private void Exit()
    {
        OobeWindowService.Close();
    }
}
