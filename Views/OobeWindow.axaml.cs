using Avalonia.Media;
using FluentAvalonia.UI.Windowing;

namespace GoodbyeSakura.Views;

public partial class OobeWindow : FAAppWindow
{
    public OobeWindow()
    {
        InitializeComponent();

        // Borderless fullscreen OOBE shell.
        TitleBar.ExtendsContentIntoTitleBar = true;
        TitleBar.Height = 0;
        TitleBar.ShowFullScreenButton = false;
        TitleBar.BackgroundColor = Colors.Transparent;
        TitleBar.InactiveBackgroundColor = Colors.Transparent;
        TitleBar.ButtonBackgroundColor = Colors.Transparent;
        TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

        TemplateSettings.ContentMargin = default;
        TemplateSettings.TitleBarHeight = 0;
        TemplateSettings.IsTitleBarContentVisible = false;

        WindowState = Avalonia.Controls.WindowState.FullScreen;
    }
}
