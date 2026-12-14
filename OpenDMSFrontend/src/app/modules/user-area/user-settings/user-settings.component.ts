import { Component, ChangeDetectionStrategy, Signal, inject } from '@angular/core';
import { NgxCultureOption } from '@aniondev/ngx-culture-selector';
import { ThemeMode } from '@aniondev/ngx-darkmode-toggle-button';
import { UserPreferences, UserPreferencesService, defaultUserPreferences } from '../../../services/user-preferences.service';
import { ContainerOption, ContainerOptionsService } from '../../../services/container-options.service';
import { ThemeService } from '../../../services/theme.service';
import { TimeFormat } from '../timestamp/time-format';

/**
 * Shows the settings which a user can change for themselves.
 *
 * Every setting is optional: a setting which the user did not choose is shown as not set together with the value
 * which applies instead, and a setting which the user chose can be removed again.
 */
@Component({
  selector: 'app-user-settings',
  standalone: false,
  templateUrl: './user-settings.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './user-settings.component.scss'
})
export class UserSettingsComponent {

  /**
   * The cultures which the culture-selector offers. This list is fixed on purpose and independent of the
   * translations which the application actually contains, because it currently only serves to try out the
   * culture-selector.
   */
  cultures: NgxCultureOption[] = [
    { culture: 'en', label: 'English' },
    { culture: 'de', label: 'German' },
    { culture: 'es', label: 'Spanish' },
  ];

  /** The culture which applies as long as the user did not choose one. The choice is not applied to the application yet. */
  readonly defaultCulture = 'en';

  /** The preferences of the user as they are stored. */
  preferences: UserPreferences = defaultUserPreferences;

  /** The containers which can be chosen as default-target for new documents. */
  containerOptions: ContainerOption[] = [];

  /** A fixed point in time which shows the user what a time-format looks like. */
  readonly exampleTimestamp = '2026-12-31T14:05:09Z';

  private readonly themeService = inject(ThemeService);

  /** The color-scheme which the user chose, or null if the user did not choose one. */
  readonly colorScheme: Signal<ThemeMode | null> = this.themeService.modeOfUser;

  constructor(private userPreferencesService: UserPreferencesService, containerOptionsService: ContainerOptionsService) {
    this.userPreferencesService.getPreferences().subscribe(preferences => this.preferences = preferences);
    containerOptionsService.getContainerOptions().subscribe(containerOptions => this.containerOptions = containerOptions);
  }

  /** The text which is shown for the culture which applies as long as the user did not choose one. */
  get labelOfDefaultCulture(): string {
    return this.cultures.find(culture => culture.culture === this.defaultCulture)?.label ?? this.defaultCulture;
  }

  colorSchemeUnset(): void {
    this.themeService.unsetModeOfUser();
  }

  /** Stores the given time-format. Null removes the choice of the user. */
  timeFormatSelected(timeFormat: TimeFormat | null): void {
    this.userPreferencesService.setPreferences({ ...this.preferences, timeFormat: timeFormat }).subscribe();
  }

  /** Stores the given default-container. Null removes the choice of the user. */
  defaultContainerSelected(defaultContainerId: string | null): void {
    this.userPreferencesService.setPreferences({ ...this.preferences, defaultContainerId: defaultContainerId }).subscribe();
  }

  /** Stores the given culture. Null removes the choice of the user. */
  cultureSelected(culture: string | null): void {
    this.userPreferencesService.setPreferences({ ...this.preferences, culture: culture }).subscribe();
  }
}
