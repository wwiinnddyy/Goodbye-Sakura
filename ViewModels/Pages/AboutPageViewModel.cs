using System.Reflection;

namespace GoodbyeSakura.ViewModels.Pages;

public partial class AboutPageViewModel : PageViewModelBase
{
    public override string Title => "关于";

    public string AppName { get; } = "Goodbye, Sakura";

    public string Version { get; } =
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

    public string Framework { get; } = "Avalonia 12.1 + FluentAvaloniaUI 3.0";

    public string Description { get; } =
        "一个使用 Fluent Design 设置风格作为主界面的 Avalonia 桌面应用模板。";
}
