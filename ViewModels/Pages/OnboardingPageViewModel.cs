namespace GoodbyeSakura.ViewModels.Pages;

public partial class OnboardingPageViewModel : PageViewModelBase
{
    public override string Title => "迎新管理";

    public string Description { get; } =
        "在此管理与首启动体验（OOBE）相关的迎新步骤与文案。";
}
