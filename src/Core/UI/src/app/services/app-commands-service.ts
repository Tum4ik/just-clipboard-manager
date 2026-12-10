import { Service } from '@angular/core';
import { create, createRegistry, DescMessage, enumFromJson, fromJson, Message, toJson } from '@bufbuild/protobuf';
import { GenMessage } from '@bufbuild/protobuf/codegenv2';
import { Any, anyPack, anyUnpack } from '@bufbuild/protobuf/wkt';
import { AppCommandRequestSchema } from '@gen/commands/app_command_request_pb';
import { AppCommandResultSchema } from '@gen/commands/app_command_result_pb';
import { GetProductNameResultSchema } from '@gen/commands/get_product_name/get_product_name_result_pb';
import { EmptySchema } from '@gen/common/empty_pb';
import { IpcMessage, IpcMessage_MessageType, IpcMessage_MessageTypeSchema, IpcMessageSchema } from '@gen/common/ipc_message_pb';
import { SelectedLanguageSettingSchema } from '@gen/settings/selected_language_setting_pb';
import { SelectedThemeModeSettingSchema, ThemeMode } from '@gen/settings/selected_theme_mode_setting_pb';

@Service()
export class AppCommandsService {
  private readonly webview = (window.chrome as any).webview;
  private readonly pendingRequests = new Map<string, { resolve: (value: Any) => void; resultSchema: DescMessage; }>();

  constructor() {
    this.webview.addEventListener('message', (e: MessageEvent<IpcMessage>) => {
      const messageId = e.data.id;
      if (!messageId || !this.pendingRequests.has(messageId)) {
        return;
      }
      const ipcMessageType = enumFromJson(IpcMessage_MessageTypeSchema, e.data.type);
      if (ipcMessageType !== IpcMessage_MessageType.COMMAND_RESULT) {
        return;
      }

      const handler = this.pendingRequests.get(messageId)!;
      const ipcMessage = fromJson(IpcMessageSchema, e.data as any, {
        registry: createRegistry(AppCommandResultSchema, handler.resultSchema)
      });
      const commandResult = anyUnpack(ipcMessage.body!, AppCommandResultSchema)!;

      handler?.resolve(commandResult.result!);
      this.pendingRequests.delete(messageId);
    });
  }


  async getProductNameAsync(): Promise<string> {
    const result = await this.executeCommandAsync(
      'GetProductNameCommand',
      EmptySchema, create(EmptySchema),
      GetProductNameResultSchema
    );
    return result.productName;
  }

  async getSelectedLanguageAsync(): Promise<string> {
    const result = await this.executeCommandAsync(
      'GetSelectedLanguageCommand',
      EmptySchema, create(EmptySchema),
      SelectedLanguageSettingSchema
    );
    return result.languageCode;
  }

  async setSelectedLanguageAsync(languageCode: string): Promise<void> {
    await this.executeCommandAsync(
      'SetSelectedLanguageCommand',
      SelectedLanguageSettingSchema, create(SelectedLanguageSettingSchema, { languageCode: languageCode }),
      EmptySchema
    );
  }

  async getSelectedThemeModeAsync(): Promise<ThemeMode> {
    const result = await this.executeCommandAsync(
      'GetSelectedThemeModeCommand',
      EmptySchema, create(EmptySchema),
      SelectedThemeModeSettingSchema
    );
    return result.themeMode as ThemeMode;
  }

  async setSelectedThemeModeAsync(themeMode: ThemeMode): Promise<void> {
    await this.executeCommandAsync(
      'SetSelectedThemeModeCommand',
      SelectedThemeModeSettingSchema, create(SelectedThemeModeSettingSchema, { themeMode: themeMode }),
      EmptySchema
    );
  }


  private async executeCommandAsync<TParameter extends Message, TResult extends Message>(
    commandName: string,
    commandParameterSchema: DescMessage,
    commandParameter: TParameter,
    resultSchema: GenMessage<TResult>
  ): Promise<TResult> {
    const messageId = crypto.randomUUID();

    const appCommandRequest = create(AppCommandRequestSchema, {
      name: commandName,
      parameter: anyPack(commandParameterSchema, commandParameter)
    });
    const outgoingIpcMessage = create(IpcMessageSchema, {
      type: IpcMessage_MessageType.COMMAND_REQUEST,
      id: messageId,
      body: anyPack(AppCommandRequestSchema, appCommandRequest)
    });
    const outgoingIpcMessageJson = toJson(IpcMessageSchema, outgoingIpcMessage, {
      registry: createRegistry(AppCommandRequestSchema, commandParameterSchema)
    });

    const packedCommandResult = await new Promise<Any>(resolve => {
      this.pendingRequests.set(messageId, {
        resolve: resolve,
        resultSchema: resultSchema
      });
      this.webview.postMessage(outgoingIpcMessageJson);
    });

    const commandResult = anyUnpack(packedCommandResult, resultSchema)!;
    return commandResult;
  }
}
