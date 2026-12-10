import { Service } from '@angular/core';
import { createRegistry, enumFromJson, fromJson, Message, Registry } from '@bufbuild/protobuf';
import { GenMessage } from '@bufbuild/protobuf/codegenv2';
import { anyIs, anyUnpack } from '@bufbuild/protobuf/wkt';
import { IpcMessage_MessageType, IpcMessage_MessageTypeSchema, IpcMessageSchema } from '@gen/common/ipc_message_pb';
import { AppEventSchema } from '@gen/events/app_event_pb';
import { SelectedLanguageSettingSchema } from '@gen/settings/selected_language_setting_pb';
import { SelectedThemeModeSettingSchema } from '@gen/settings/selected_theme_mode_setting_pb';
import { Observable, Subject } from 'rxjs';


const EventsMap = {
  languageChanged: { schema: SelectedLanguageSettingSchema },
  themeModeChanged: { schema: SelectedThemeModeSettingSchema },
} satisfies Record<string, AppEvent<any>>;


export interface AppEventsService extends Readonly<{
  [K in keyof EventPayloads]: Observable<EventPayloads[K]>;
}> { }


@Service()
export class AppEventsService {
  private readonly subjects = new Map<keyof EventPayloads, Subject<any>>();

  constructor() {
    for (const key of Object.keys(EventsMap) as (keyof EventPayloads)[]) {
      const subject = new Subject<any>();
      this.subjects.set(key, subject);

      Object.defineProperty(this, key, {
        value: subject.asObservable(),
        writable: false,
        enumerable: true,
      });
    }

    (window.chrome as any).webview.addEventListener('message', (e: MessageEvent<any>) => {
      const ipcMessageType = enumFromJson(IpcMessage_MessageTypeSchema, e.data.type);
      if (ipcMessageType !== IpcMessage_MessageType.EVENT) {
        return;
      }

      const ipcMessage = fromJson(IpcMessageSchema, e.data, { registry: this.getRegistry() });
      const appEvent = anyUnpack(ipcMessage.body!, AppEventSchema)!;
      const payload = appEvent.payload;
      if (!payload) {
        return;
      }

      for (const key of Object.keys(EventsMap) as (keyof EventPayloads)[]) {
        const schema = EventsMap[key].schema;
        if (anyIs(payload, schema)) {
          const eventPayload = anyUnpack(payload, schema)!;
          this.emit(key, eventPayload);
          break;
        }
      }
    });
  }

  private registry?: Registry;

  private getRegistry(): Registry {
    if (!this.registry) {
      const schemas = (Object.keys(EventsMap) as (keyof EventPayloads)[])
        .map((key) => EventsMap[key].schema);
      this.registry = createRegistry(AppEventSchema, ...schemas);
    }
    return this.registry;
  }

  private emit<K extends keyof EventPayloads>(event: K, payload: EventPayloads[K]): void {
    this.subjects.get(event)?.next(payload);
  }
}


interface AppEvent<T extends Message> {
  schema: GenMessage<T>;
}

type EventPayloads = {
  [K in keyof typeof EventsMap]: (typeof EventsMap)[K] extends AppEvent<infer T> ? T : never;
};
