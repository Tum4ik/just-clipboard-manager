using JustClipboardManager.Application.Common.Abstractions;
using JustClipboardManager.Application.IPC.Settings;
using JustClipboardManager.Application.Services;

namespace JustClipboardManager.Application.Commands.Settings.Interface;

internal class GetSelectedLanguageCommand : GetSettingCommand<SelectedLanguageSetting>
{
  public GetSelectedLanguageCommand(ISettingsService settingsService) : base(settingsService)
  {
  }

  protected override SelectedLanguageSetting GetSetting(UserSettings userSettings)
  {
    return new() { LanguageCode = userSettings.SelectedLanguageCode };
  }
}


internal class SetSelectedLanguageCommand : SetSettingCommand<SelectedLanguageSetting>
{
  public SetSelectedLanguageCommand(ISettingsService settingsService, IEventsPublisher eventsPublisher)
    : base(settingsService, eventsPublisher)
  {
  }

  protected override void SetSetting(UserSettings userSettings, SelectedLanguageSetting setting)
  {
    userSettings.SelectedLanguageCode = setting.LanguageCode;
  }

  protected override bool PublishEvent => true;
}
