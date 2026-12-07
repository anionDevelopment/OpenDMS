import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, map, tap } from 'rxjs';
import { UserPreferencesDTO, UserService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';
import { TimeFormat, defaultTimeFormat, toTimeFormat } from '../modules/user-area/timestamp/time-format';

/** The preferences which a user chose for themselves. */
export interface UserPreferences {
  /** The format in which timestamps are shown. */
  timeFormat: TimeFormat;
  /** The id of the container which is the default-target for new documents, or null if the user has none. */
  defaultContainerId: string | null;
}

/** The preferences which apply as long as nothing else is known, for example because nobody is logged in. */
export const defaultUserPreferences: UserPreferences = { timeFormat: defaultTimeFormat, defaultContainerId: null };

/**
 * Provides the preferences of the logged-in user and stores a change of them in the backend.
 *
 * The preferences are loaded once per login and every subscriber is informed when they change, so that for
 * example a timestamp which is already shown follows a new time-format immediately.
 */
@Injectable({ providedIn: 'root' })
export class UserPreferencesService {

  private readonly preferences$: BehaviorSubject<UserPreferences> = new BehaviorSubject<UserPreferences>(defaultUserPreferences);

  /** The access-token of the login whose preferences were loaded. A different one means that another user logged in. */
  private accessTokenOfLoadedPreferences: string | null = null;

  constructor(private userService: UserService, private storageService: StorageService) {
  }

  /** Returns the preferences of the logged-in user and every later change of them. Without a login these are the default-preferences. */
  getPreferences(): Observable<UserPreferences> {
    this.ensureLoaded();
    return this.preferences$.asObservable();
  }

  /** Stores the given preferences for the logged-in user. */
  setPreferences(preferences: UserPreferences): Observable<void> {
    const dto: UserPreferencesDTO = { timeFormat: preferences.timeFormat, defaultContainerId: preferences.defaultContainerId };
    return this.userService.aPIV4UserControllerSetUserPreferencesPut(this.storageService.getAccessToken(), dto).pipe(
      tap(() => this.preferences$.next(preferences)),
      map(() => void 0));
  }

  private ensureLoaded(): void {
    if (!this.storageService.hasAccessToken()) {
      this.forgetPreferences(null);
      return;
    }
    const accessToken: string = this.storageService.getAccessToken();
    if (this.accessTokenOfLoadedPreferences === accessToken) {
      return;
    }
    this.forgetPreferences(accessToken);
    this.userService.aPIV4UserControllerGetUserPreferencesGet(accessToken).subscribe((preferences: UserPreferencesDTO) => {
      this.preferences$.next({ timeFormat: toTimeFormat(preferences.timeFormat), defaultContainerId: preferences.defaultContainerId ?? null });
    });
  }

  private forgetPreferences(accessTokenOfNextPreferences: string | null): void {
    if (this.accessTokenOfLoadedPreferences !== accessTokenOfNextPreferences) {
      this.accessTokenOfLoadedPreferences = accessTokenOfNextPreferences;
      this.preferences$.next(defaultUserPreferences);
    }
  }
}
