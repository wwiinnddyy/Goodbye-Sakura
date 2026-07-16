namespace GoodbyeSakura.ViewModels.Pages;

public partial class AppManagementPageViewModel : PageViewModelBase
{
    public override string Title => "应用管理";

    public string Description { get; } =
        "在此管理已安装 / 可安装的应用。后续可接入真实的包与安装逻辑。";
}
