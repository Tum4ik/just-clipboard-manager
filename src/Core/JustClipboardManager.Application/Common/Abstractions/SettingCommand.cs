using Google.Protobuf;
using JustClipboardManager.Application.IPC.Common;
using JustClipboardManager.Application.Services;

namespace JustClipboardManager.Application.Common.Abstractions;

internal abstract class GetSettingCommand<TSetting> : AppCommand<Empty, TSetting>
  where TSetting : class, IMessage<TSetting>, new()
{
  private readonly ISettingsService _settingsService;

  protected GetSettingCommand(ISettingsService settingsService)
  {
    _settingsService = settingsService;
  }

  protected sealed override Task<TSetting> ExecuteAsync(Empty parameter,
                                                        CancellationToken cancellationToken = default)
  {
    return Task.FromResult(GetSetting(_settingsService.UserSettings));
  }

  protected abstract TSetting GetSetting(UserSettings userSettings);
}


internal abstract class SetSettingCommand<TSetting> : AppCommand<TSetting, Empty>
  where TSetting : class, IMessage<TSetting>, new()
{
  private readonly ISettingsService _settingsService;
  private readonly IEventsPublisher _eventsPublisher;

  public SetSettingCommand(ISettingsService settingsService,
                           IEventsPublisher eventsPublisher)
  {
    _settingsService = settingsService;
    _eventsPublisher = eventsPublisher;
  }

  protected sealed override async Task<Empty> ExecuteAsync(TSetting parameter,
                                                           CancellationToken cancellationToken = default)
  {
    SetSetting(_settingsService.UserSettings, parameter);
    await _settingsService.SaveChangesAsync();
    if (PublishEvent)
    {
      await _eventsPublisher.PublishAsync(parameter);
    }

    return new();
  }

  protected abstract void SetSetting(UserSettings userSettings, TSetting setting);
  protected abstract bool PublishEvent { get; }
}
