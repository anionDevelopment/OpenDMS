import { effect, inject, Injectable, Signal, signal, untracked } from '@angular/core';
import { NgxDarkmodeService, ThemeMode } from '@aniondev/ngx-darkmode-toggle-button';
import { OptionalStringValueDTO, UserService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';

/** The color-scheme which applies as long as the user did not choose one. It follows the operating-system. */
export const defaultThemeMode: ThemeMode = 'system';

/**
 * Keeps the color-scheme which the user chose in the backend.
 *
 * The component itself already stores the chosen mode in the localStorage of the browser, which is what makes it
 * work immediately and without a reload. Storing it additionally in the user-settings of the backend is what makes
 * the choice belong to the user instead of to one browser: it is applied again after a new login and on another
 * device. The setting is optional: a user who did not choose a color-scheme has none stored, and
 * {@link defaultThemeMode} applies.
 */
@Injectable({ providedIn: 'root' })
export class ThemeService {

  private readonly darkmodeService = inject(NgxDarkmodeService);
  private readonly userService = inject(UserService);
  private readonly storageService = inject(StorageService);

  /** The mode which is currently stored in the backend, or null if the user did not choose one. */
  private readonly modeOfBackend = signal<ThemeMode | null>(null);

  /** Whether the mode of the user was loaded already. Before that nothing is sent to the backend. */
  private modeOfBackendWasLoaded = false;

  /** The mode which the user chose, or null if the user did not choose one. */
  public readonly modeOfUser: Signal<ThemeMode | null> = this.modeOfBackend.asReadonly();

  public constructor() {
    effect(() => {
      const mode: ThemeMode = this.darkmodeService.mode();
      // Nothing is sent before the stored mode was loaded, because the value of the component is only its
      // default until then and would overwrite the choice of the user in the backend. And a mode which the
      // component only shows because it was just loaded or because it is the default of a user without a
      // choice is not sent back either.
      const modeWhichIsShown: ThemeMode = untracked(this.modeOfBackend) ?? defaultThemeMode;
      if (this.modeOfBackendWasLoaded && mode !== modeWhichIsShown) {
        this.storeMode(mode);
      }
    });
  }

  /** Loads the mode of the logged-in user and applies it. Does nothing if nobody is logged in. */
  public loadModeOfUser(): void {
    if (!this.storageService.hasAccessToken()) {
      return;
    }
    this.userService.aPIV4UserControllerGetThemeGet(this.storageService.getAccessToken()).subscribe((theme: OptionalStringValueDTO) => {
      this.modeOfBackend.set((theme.value ?? null) as ThemeMode | null);
      this.modeOfBackendWasLoaded = true;
      this.darkmodeService.mode.set(this.modeOfBackend() ?? defaultThemeMode);
    });
  }

  /** Removes the choice of the logged-in user, so that the default applies again. Does nothing if nobody is logged in. */
  public unsetModeOfUser(): void {
    if (!this.storageService.hasAccessToken()) {
      return;
    }
    this.modeOfBackend.set(null);
    this.darkmodeService.mode.set(defaultThemeMode);
    this.userService.aPIV4UserControllerSetThemePut(this.storageService.getAccessToken(), { value: null }).subscribe();
  }

  /** Forgets what is known about the user. To be called when a user logs out. */
  public unloadModeOfUser(): void {
    this.modeOfBackend.set(null);
    this.modeOfBackendWasLoaded = false;
  }

  private storeMode(mode: ThemeMode): void {
    if (!this.storageService.hasAccessToken()) {
      return;
    }
    this.modeOfBackend.set(mode);
    this.userService.aPIV4UserControllerSetThemePut(this.storageService.getAccessToken(), { value: mode }).subscribe();
  }
}
