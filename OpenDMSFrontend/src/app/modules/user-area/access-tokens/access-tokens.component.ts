import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { GeneratedUserAccessTokenDTO, UserAccessTokenDTO, UserService } from '../../../generated/open-dms-backend';
import { StorageService } from '../../../services/storage.service';
import { UserPreferences, UserPreferencesService, defaultUserPreferences } from '../../../services/user-preferences.service';

/**
 * Lets the user generate, see and delete the access-tokens which a client (for example a script or an app) can use instead of a login.
 *
 * The permissions of a token (whether it is allowed to modify and whether it is allowed to retrieve sensitive data) are chosen when the token is
 * generated. They are shown in the list, but they can not be changed afterwards.
 *
 * The value of a token is shown only directly after it was generated, because the backend stores only its hash. All of this works only with the
 * access-token of a login, the backend rejects an access-token which a user generated for these actions.
 */
@Component({
  selector: 'app-access-tokens',
  standalone: false,
  templateUrl: './access-tokens.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './access-tokens.component.scss'
})
export class AccessTokensComponent implements OnInit {

  readonly displayedColumns: string[] = ['name', 'id', 'expiredMoment', 'isAllowedToModify', 'isAllowedToRetrieveSensitiveData', 'options'];

  /** The tokens of the user, without their values. */
  accessTokens: UserAccessTokenDTO[] = [];

  /** The name which the user entered for the next token. */
  name: string = '';

  /** The last day on which the next token is valid, as "yyyy-mm-dd", or an empty string if the token never expires. */
  validUntil: string = '';

  /** Whether the next token is allowed to be used for operations which modify data. */
  isAllowedToModify: boolean = false;

  /** Whether the next token is allowed to be used for operations which return sensitive data. */
  isAllowedToRetrieveSensitiveData: boolean = false;

  /** The preferences of the user, which define how the expiration-moments are shown. */
  preferences: UserPreferences = defaultUserPreferences;

  /** The token which was generated last, including its value, or null if no token was generated since the page was opened. */
  generatedAccessToken: GeneratedUserAccessTokenDTO | null = null;

  constructor(private userService: UserService, private storageService: StorageService, private userPreferencesService: UserPreferencesService) {
  }

  ngOnInit(): void {
    this.userPreferencesService.getPreferences().subscribe(preferences => this.preferences = preferences);
    this.userService.aPIV4UserControllerGetAccessTokensGet(this.storageService.getAccessToken()).subscribe((accessTokens: UserAccessTokenDTO[]) => {
      this.accessTokens = accessTokens;
    });
  }

  generateAccessToken(): void {
    const name: string | null = this.name.trim() === '' ? null : this.name.trim();
    this.userService.aPIV4UserControllerGenerateAccessTokenPost(this.storageService.getAccessToken(), { name: name, expiredMoment: toExpiredMoment(this.validUntil), isAllowedToModify: this.isAllowedToModify, isAllowedToRetrieveSensitiveData: this.isAllowedToRetrieveSensitiveData }).subscribe((generated: GeneratedUserAccessTokenDTO) => {
      this.generatedAccessToken = generated;
      this.accessTokens = [...this.accessTokens, generated.token!];
      this.name = '';
      this.validUntil = '';
      this.isAllowedToModify = false;
      this.isAllowedToRetrieveSensitiveData = false;
    });
  }

  deleteAccessToken(accessToken: UserAccessTokenDTO): void {
    this.userService.aPIV4UserControllerDeleteAccessTokenAccessTokenIdDelete(accessToken.id!, this.storageService.getAccessToken()).subscribe(() => {
      this.accessTokens = this.accessTokens.filter(existingAccessToken => existingAccessToken.id !== accessToken.id);
      if (this.generatedAccessToken?.token?.id === accessToken.id) {
        this.generatedAccessToken = null;
      }
    });
  }
}

/**
 * Returns the moment from which on a token which is valid until the given day (inclusive, in the time-zone of the user) is rejected, as ISO-8601-string,
 * or null if no day is given.
 */
export function toExpiredMoment(validUntil: string): string | null {
  if (validUntil === '') {
    return null;
  }
  const [year, month, day] = validUntil.split('-').map(part => Number(part));
  return new Date(year, month - 1, day + 1).toISOString();
}
