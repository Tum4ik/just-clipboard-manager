using JustClipboardManager.Application.IPC.Settings;

namespace JustClipboardManager.Application.Services;

public interface ISettingsService
{
  UserSettings UserSettings { get; }

  Task LoadSettingsAsync();
  Task SaveChangesAsync();
}


public class UserSettings
{
  public string SelectedLanguageCode { get; set; } = "en";
  public ThemeMode SelectedThemeMode { get; set; } = ThemeMode.System;
}
