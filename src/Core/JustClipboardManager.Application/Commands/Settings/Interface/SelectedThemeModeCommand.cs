using JustClipboardManager.Application.Common.Abstractions;
using JustClipboardManager.Application.IPC.Settings;
using JustClipboardManager.Application.Services;

namespace JustClipboardManager.Application.Commands.Settings.Interface;

internal class GetSelectedThemeModeCommand : GetSettingCommand<SelectedThemeModeSetting>
{
  public GetSelectedThemeModeCommand(ISettingsService settingsService) : base(settingsService)
  {
  }

  protected override SelectedThemeModeSetting GetSetting(UserSettings userSettings)
  {
    return new() { ThemeMode = userSettings.SelectedThemeMode };
  }
}


internal class SetSelectedThemeModeCommand : SetSettingCommand<SelectedThemeModeSetting>
{
  private readonly IThemeService _themeService;

  public SetSelectedThemeModeCommand(ISettingsService settingsService,
                                     IEventsPublisher eventsPublisher,
                                     IThemeService themeService)
    : base(settingsService, eventsPublisher)
  {
    _themeService = themeService;
  }

  protected override void SetSetting(UserSettings userSettings, SelectedThemeModeSetting setting)
  {
    userSettings.SelectedThemeMode = setting.ThemeMode;
    _themeService.SetThemeMode(setting.ThemeMode);
  }

  protected override bool PublishEvent => true;
}
