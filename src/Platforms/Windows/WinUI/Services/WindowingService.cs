using System;
using System.Collections.Immutable;
using System.IO;
using System.Threading.Tasks;
using JustClipboardManager.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using Windows.Win32;
using Windows.Win32.Foundation;
using WinRT.Interop;
using static Windows.Win32.UI.WindowsAndMessaging.SHOW_WINDOW_CMD;

namespace JustClipboardManager.Services;

internal class WindowingService : IWindowingService
{
  private readonly DispatcherQueue _dispatcherQueue;

  /// <summary>
  /// At least one window must always be created for the application to function normally.
  /// </summary>
  private readonly PasteWindow _pasteWindow;
  private readonly IServiceProvider _serviceProvider;
  private readonly ICommandsService _commandsService;

  public WindowingService(PasteWindow pasteWindow,
                          IServiceProvider serviceProvider,
                          ICommandsService commandsService)
  {
    _pasteWindow = pasteWindow;
    _serviceProvider = serviceProvider;
    _commandsService = commandsService;
    _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
  }


  public void ShowPasteWindow()
  {
    ShowOnMainThread(ShowPasteWindowInternal);
  }


  public void ShowMainWindow()
  {
    ShowOnMainThread(ShowMainWindowInternal);
  }


  public async Task PublishEventForMainWindowAsync(string appEventJson)
  {
    if (_mainWindow is null)
    {
      return;
    }

    await PostEventAsync(_mainWindow, appEventJson);
  }


  private void ShowPasteWindowInternal()
  {
    _pasteWindow.AppWindow.Show();
  }


  private IServiceScope? _mainWindowScope;
  private MainWindow? _mainWindow;

  private async void ShowMainWindowInternal()
  {
    var window = _mainWindow;
    if (window is null)
    {
      _mainWindowScope = _serviceProvider.CreateScope();
      window = _mainWindowScope.ServiceProvider.GetRequiredService<MainWindow>();
      _mainWindow = window;
      window.Closed += OnMainWindowClosed;

      var webView = window.WebView;
      await webView.EnsureCoreWebView2Async();
      if (!ReferenceEquals(_mainWindow, window))
      {
        return;
      }

      MapVirtualHostNameToUiFolder(webView, "main-window");
      webView.CoreWebView2.WebMessageReceived += OnMainWindowCommandReceived;
    }

    BringToForeground(window);
  }


  private void OnMainWindowClosed(object sender, WindowEventArgs args)
  {
    _mainWindow?.Closed -= OnMainWindowClosed;
    _mainWindow?.WebView.CoreWebView2?.WebMessageReceived -= OnMainWindowCommandReceived;
    _mainWindow = null;

    _mainWindowScope?.Dispose();
    _mainWindowScope = null;
  }


  private void ShowOnMainThread(Action action)
  {
    if (_dispatcherQueue != null && !_dispatcherQueue.HasThreadAccess)
    {
      _dispatcherQueue.TryEnqueue(new(action));
      return;
    }
    action();
  }


  private static async Task PostEventAsync<TWindow>(TWindow window, string appEventJson)
    where TWindow : Window, IAppWindow
  {
    var webView = window.WebView;
    await webView.EnsureCoreWebView2Async();
    webView.CoreWebView2.PostWebMessageAsJson(appEventJson);
  }


  private static void BringToForeground(Window window)
  {
    window.Activate();
    var hwnd = (HWND)WindowNative.GetWindowHandle(window);
    if (PInvoke.IsIconic(hwnd))
    {
      PInvoke.ShowWindow(hwnd, SW_RESTORE);
    }
    PInvoke.SetForegroundWindow(hwnd);
  }


  private static void MapVirtualHostNameToUiFolder(WebView2 webView, string windowUiRoute)
  {
    var uiFolder = Path.Join(AppContext.BaseDirectory, "Resources", "UI");
    webView.CoreWebView2.SetVirtualHostNameToFolderMapping(
      "angularapp",
      uiFolder,
      CoreWebView2HostResourceAccessKind.Allow
    );
#if DEBUG
    webView.CoreWebView2.Navigate($"http://localhost:4200/#{windowUiRoute}");
#else
    webView.CoreWebView2.Navigate($"http://angularapp/index.html#{windowUiRoute}");
#endif
  }


  private async void OnMainWindowCommandReceived(CoreWebView2 sender, CoreWebView2WebMessageReceivedEventArgs args)
  {
    var commandResultJson = await _commandsService.ExecuteCommandAsync(args.WebMessageAsJson, _mainWindowScope);
    sender.PostWebMessageAsJson(commandResultJson);
  }
}
