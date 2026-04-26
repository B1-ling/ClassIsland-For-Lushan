using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using ClassIsland.Helpers;
using ClassIsland.ViewModels;
using ClassIsland.Views.WelcomePages;

namespace ClassIsland.Views.WelcomePages;

public partial class LushanSettingsPage : UserControl, IWelcomePage
{
    public WelcomeViewModel ViewModel { get; set; } = null!;

    public LushanSettingsPage()
    {
        InitializeComponent();
    }

    private async void ButtonAccept_OnClick(object? sender, RoutedEventArgs e)
    {
        ApplyLushanPresetSettings();

        var welcomeWindow = TopLevel.GetTopLevel(this) as WelcomeWindow;
        if (welcomeWindow == null) return;

        try
        {
            if (OperatingSystem.IsWindows())
            {
                await welcomeWindow.CreateShortcutsWindows();
            }
            else if (OperatingSystem.IsLinux())
            {
                await welcomeWindow.CreateShortcutsFreedesktop();
            }
        }
        catch
        {
        }

        welcomeWindow.ViewModel.IsFromPresetPage = true;
        var finishPageType = welcomeWindow.Pages[^1];
        welcomeWindow.ViewModel.CurrentPage = finishPageType;
        welcomeWindow.MainFrame.Navigate(finishPageType);
        WelcomeWindow.FinishWelcomeWizardCommand.Execute(null);
    }

    private void ButtonCustom_OnClick(object? sender, RoutedEventArgs e)
    {
        WelcomeWindow.WelcomeNavigateForwardCommand.Execute(this);
    }

    private void ApplyLushanPresetSettings()
    {
        var settings = ViewModel.SettingsService.Settings;

        settings.SingleWeekStartTime = ChineseLunarHelper.CalculateSemesterStartTime(DateTime.Today);

        settings.Theme = 2;

        settings.Scale = 1.40;
        settings.Opacity = 0.50;
        settings.RadiusX = 8.0;
        settings.RadiusY = 8.0;

        ViewModel.CreateStartupShortcut = true;
        ViewModel.CreateDesktopShortcut = true;
        ViewModel.CreateStartMenuShortcut = true;
        ViewModel.RegisterUrlScheme = true;
        ViewModel.CreateClassSwapShortcut = false;
    }
}