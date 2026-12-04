import { inject, Service } from '@angular/core';
import { PrimeNG } from 'primeng/config';
import { BehaviorSubject } from 'rxjs';
import { AppCommandsService } from './app-commands-service';
import { AppEventsService } from './app-events-service';

@Service()
export class ThemeService {
  private readonly commandsService = inject(AppCommandsService);
  private readonly eventsService = inject(AppEventsService);
  private readonly primeNg = inject(PrimeNG);

  constructor() {
    this.eventsService.themeModeChanged.subscribe(themeModeSetting => {
      this.setThemeMode(themeModeSetting.themeMode as ThemeMode);
    });
    this.commandsService.getSelectedThemeModeAsync().then(themeMode => {
      this.setThemeMode(themeMode);
    });
  }


  readonly themeModes: readonly ThemeMode[] = ['system', 'light', 'dark'];

  private readonly selectedThemeModeSubject = new BehaviorSubject<ThemeMode>('system');
  readonly selectedThemeMode = this.selectedThemeModeSubject.asObservable();


  async setThemeModeAsync(themeMode: ThemeMode): Promise<void> {
    await this.commandsService.setSelectedThemeModeAsync(themeMode);
  }


  private setThemeMode(themeMode: ThemeMode): void {
    const currentTheme = this.primeNg.theme();
    const htmlElement = document.querySelector('html');
    switch (themeMode) {
      case 'system':
        currentTheme.options.darkModeSelector = 'system';
        htmlElement?.classList?.remove(DARK_MODE_SELECTOR);
        break;
      case 'light':
        currentTheme.options.darkModeSelector = 'none';
        htmlElement?.classList?.remove(DARK_MODE_SELECTOR);
        break;
      case 'dark':
        currentTheme.options.darkModeSelector = `.${DARK_MODE_SELECTOR}`;
        htmlElement?.classList?.add(DARK_MODE_SELECTOR);
        break;
    }

    this.primeNg.onThemeChange(currentTheme);
    this.selectedThemeModeSubject.next(themeMode);
  }
}


export type ThemeMode = 'system' | 'light' | 'dark';
const DARK_MODE_SELECTOR = 'dark-mode';
