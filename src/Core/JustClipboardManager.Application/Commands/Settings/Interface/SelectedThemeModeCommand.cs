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
  public SetSelectedThemeModeCommand(ISettingsService settingsService, IEventsPublisher eventsPublisher)
    : base(settingsService, eventsPublisher)
  {
  }

  protected override void SetSetting(UserSettings userSettings, SelectedThemeModeSetting setting)
  {
    userSettings.SelectedThemeMode = setting.ThemeMode;
  }

  protected override bool PublishEvent => true;
}
