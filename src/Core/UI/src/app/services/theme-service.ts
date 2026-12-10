import { inject, Service, signal } from '@angular/core';
import { ThemeMode } from '@gen/settings/selected_theme_mode_setting_pb';
import { PrimeNG } from 'primeng/config';
import { AppCommandsService } from './app-commands-service';
import { AppEventsService } from './app-events-service';

@Service()
export class ThemeService {
  private readonly commandsService = inject(AppCommandsService);
  private readonly eventsService = inject(AppEventsService);
  private readonly primeNg = inject(PrimeNG);

  constructor() {
    this.eventsService.themeModeChanged.subscribe(themeModeSetting => {
      this.setThemeMode(ThemeMode[themeModeSetting.themeMode] as keyof typeof ThemeMode);
    });
    this.commandsService.getSelectedThemeModeAsync().then(themeMode => {
      this.setThemeMode(ThemeMode[themeMode] as keyof typeof ThemeMode);
    });
  }


  readonly themeModes: readonly (keyof typeof ThemeMode)[] = ['SYSTEM', 'LIGHT', 'DARK'];

  private readonly _selectedThemeMode = signal<keyof typeof ThemeMode | undefined>(undefined);
  readonly selectedThemeMode = this._selectedThemeMode.asReadonly();


  async setThemeModeAsync(themeMode: keyof typeof ThemeMode): Promise<void> {
    await this.commandsService.setSelectedThemeModeAsync(ThemeMode[themeMode]);
  }


  private setThemeMode(themeMode: keyof typeof ThemeMode): void {
    const currentTheme = this.primeNg.theme();
    const htmlElement = document.querySelector('html');
    switch (themeMode) {
      case 'LIGHT':
        currentTheme.options.darkModeSelector = 'none';
        htmlElement?.classList?.remove(DARK_MODE_SELECTOR);
        break;
      case 'DARK':
        currentTheme.options.darkModeSelector = `.${DARK_MODE_SELECTOR}`;
        htmlElement?.classList?.add(DARK_MODE_SELECTOR);
        break;
      default:
        currentTheme.options.darkModeSelector = 'system';
        htmlElement?.classList?.remove(DARK_MODE_SELECTOR);
    }

    this.primeNg.onThemeChange(currentTheme);
    this._selectedThemeMode.set(themeMode);
  }
}


const DARK_MODE_SELECTOR = 'dark-mode';
