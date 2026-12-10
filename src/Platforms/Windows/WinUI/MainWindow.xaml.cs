using JustClipboardManager.Application.IPC.Settings;
using JustClipboardManager.Application.Services;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Graphics;
using Windows.UI;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace JustClipboardManager;

/// <summary>
/// An empty window that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class MainWindow : Window, IAppWindow
{
  public MainWindow(IThemeService themeService)
  {
    InitializeComponent();
    ConfigureWindow();

    var currentThemeMode = themeService.CurrentThemeMode;
    if (Content is FrameworkElement root)
    {
      root.ActualThemeChanged += (sender, args) =>
      {
        ConfigureTitleBarButtons(sender.ActualTheme == ElementTheme.Dark);
      };
      SetRequestedTheme(root, currentThemeMode);
      themeService.ThemeModeChanged += themeMode => SetRequestedTheme(root, themeMode);
    }

    WebView = WebViewControl;
  }

  private static void SetRequestedTheme(FrameworkElement root, ThemeMode themeMode)
  {
    root.RequestedTheme = themeMode switch
    {
      ThemeMode.Light => ElementTheme.Light,
      ThemeMode.Dark => ElementTheme.Dark,
      _ => ElementTheme.Default
    };
  }


  public WebView2 WebView { get; }


  private void ConfigureWindow()
  {
    AppWindow.SetIcon("Resources/UI/assets/shared/icon.ico");
    AppWindow.Resize(new SizeInt32(1000, 700));

    var titleBar = AppWindow.TitleBar;
    titleBar.ExtendsContentIntoTitleBar = true;

    titleBar.ButtonBackgroundColor = Colors.Transparent;
    titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
  }


  private void ConfigureTitleBarButtons(bool isDarkTheme)
  {
    var titleBar = AppWindow.TitleBar;

    if (isDarkTheme)
    {
      titleBar.ButtonForegroundColor = Color.FromArgb(255, 243, 243, 243);

      titleBar.ButtonHoverBackgroundColor = Color.FromArgb(26, 255, 255, 255);
      titleBar.ButtonHoverForegroundColor = Colors.White;

      titleBar.ButtonPressedBackgroundColor = Color.FromArgb(18, 255, 255, 255);
      titleBar.ButtonPressedForegroundColor = Color.FromArgb(255, 208, 208, 208);

      titleBar.ButtonInactiveForegroundColor = Color.FromArgb(255, 130, 130, 130);
    }
    else
    {
      titleBar.ButtonForegroundColor = Color.FromArgb(255, 26, 26, 26);

      titleBar.ButtonHoverBackgroundColor = Color.FromArgb(18, 0, 0, 0);
      titleBar.ButtonHoverForegroundColor = Colors.Black;

      titleBar.ButtonPressedBackgroundColor = Color.FromArgb(31, 0, 0, 0);
      titleBar.ButtonPressedForegroundColor = Color.FromArgb(255, 51, 51, 51);

      titleBar.ButtonInactiveForegroundColor = Color.FromArgb(255, 140, 140, 140);
    }
  }
}
