using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Windowing;
using GoodbyeSakura.ViewModels;

namespace GoodbyeSakura.Views;

public partial class MainWindow : FAAppWindow
{
    private const double TitleBarHeight = 40;
    private const double CaptionButtonsWidth = 140;

    public MainWindow()
    {
        InitializeComponent();

        // Immersive: app chrome draws under system caption buttons.
        TitleBar.ExtendsContentIntoTitleBar = true;
        TitleBar.Height = TitleBarHeight;
        TitleBar.ShowFullScreenButton = false;

        // Caption chrome stays transparent so our full-width title band shows through
        // all the way under min / max / close.
        TitleBar.BackgroundColor = Colors.Transparent;
        TitleBar.InactiveBackgroundColor = Colors.Transparent;
        TitleBar.ButtonBackgroundColor = Colors.Transparent;
        TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

        // Do not push NavigationView down; title bar is an overlay band.
        TemplateSettings.ContentMargin = new Thickness(0);
        TemplateSettings.TitleBarHeight = TitleBarHeight;
        TemplateSettings.IsTitleBarContentVisible = false;

        Opened += OnOpened;
    }

    private void OnOpened(object? sender, EventArgs e)
    {
        TemplateSettings.ContentMargin = new Thickness(0);
        TemplateSettings.TitleBarHeight = TitleBarHeight;
    }

    private void TitleBarDrag_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            return;

        // Extra safety: never start a drag when the pointer is over caption buttons.
        var x = e.GetPosition(this).X;
        if (x >= Bounds.Width - CaptionButtonsWidth)
            return;

        BeginMoveDrag(e);
    }

    private void TitleBarDrag_OnDoubleTapped(object? sender, TappedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized
            ? WindowState.Normal
            : WindowState.Maximized;
    }

    private void NavView_OnSelectionChanged(object? sender, FANavigationViewSelectionChangedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm)
            return;

        if (e.SelectedItem is FANavigationViewItem item)
            vm.NavigateTo(item.Tag?.ToString());
    }
}
