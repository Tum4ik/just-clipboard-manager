using JustClipboardManager.Application.IPC.Settings;

namespace JustClipboardManager.Application.Services;

public interface IThemeService
{
  event Action<ThemeMode>? ThemeModeChanged;
  ThemeMode CurrentThemeMode { get; }
  void SetThemeMode(ThemeMode themeMode);
}


internal class ThemeService : IThemeService
{
  private readonly ISettingsService _settingsService;

  public ThemeService(ISettingsService settingsService)
  {
    _settingsService = settingsService;
  }

  public event Action<ThemeMode>? ThemeModeChanged;

  public ThemeMode CurrentThemeMode => _settingsService.UserSettings.SelectedThemeMode;

  public void SetThemeMode(ThemeMode themeMode)
  {
    ThemeModeChanged?.Invoke(themeMode);
  }
}
