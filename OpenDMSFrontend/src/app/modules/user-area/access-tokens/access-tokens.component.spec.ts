import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTableModule } from '@angular/material/table';
import { MatTooltipModule } from '@angular/material/tooltip';
import { of } from 'rxjs';
import type { Mock } from 'vitest';
import { UserAccessTokenDTO, UserService } from '../../../generated/open-dms-backend';
import { StorageService } from '../../../services/storage.service';
import { UserPreferencesService, defaultUserPreferences } from '../../../services/user-preferences.service';
import { TimestampComponent } from '../timestamp/timestamp.component';
import { AccessTokensComponent, toExpiredMoment } from './access-tokens.component';

describe('AccessTokensComponent', () => {
  let component: AccessTokensComponent;
  let fixture: ComponentFixture<AccessTokensComponent>;
  let userService: {
    aPIV4UserControllerGetAccessTokensGet: Mock,
    aPIV4UserControllerGenerateAccessTokenPost: Mock,
    aPIV4UserControllerDeleteAccessTokenAccessTokenIdDelete: Mock,
  };
  const existingAccessTokens: UserAccessTokenDTO[] = [
    { id: 'id1', name: 'Phone', expiredMoment: '2027-01-01T00:00:00+00:00', isAllowedToModify: true, isAllowedToRetrieveSensitiveData: false },
    { id: 'id2', name: null, expiredMoment: null, isAllowedToModify: false, isAllowedToRetrieveSensitiveData: true },
  ];

  beforeEach(async () => {
    userService = {
      aPIV4UserControllerGetAccessTokensGet: vi.fn().mockReturnValue(of(existingAccessTokens)),
      aPIV4UserControllerGenerateAccessTokenPost: vi.fn().mockReturnValue(of({ token: { id: 'id3', name: 'Tablet', expiredMoment: null, isAllowedToModify: false, isAllowedToRetrieveSensitiveData: false }, value: 'opendms_0123' })),
      aPIV4UserControllerDeleteAccessTokenAccessTokenIdDelete: vi.fn().mockReturnValue(of(void 0)),
    };
    await TestBed.configureTestingModule({
      imports: [CommonModule, FormsModule, MatButtonModule, MatCheckboxModule, MatFormFieldModule, MatIconModule, MatInputModule, MatTableModule, MatTooltipModule],
      declarations: [AccessTokensComponent, TimestampComponent],
      providers: [
        { provide: UserService, useValue: userService },
        { provide: StorageService, useValue: { getAccessToken: () => 'at1' } },
        { provide: UserPreferencesService, useValue: { getPreferences: () => of(defaultUserPreferences) } },
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AccessTokensComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should show the access-tokens of the user', () => {
    expect(component.accessTokens).toEqual(existingAccessTokens);
    expect(userService.aPIV4UserControllerGetAccessTokensGet).toHaveBeenCalledExactlyOnceWith('at1');
  });

  it('should generate an access-token and show its value', () => {
    // arrange
    component.name = '  Tablet  ';
    component.validUntil = '';

    // act
    component.generateAccessToken();

    // assert
    expect(userService.aPIV4UserControllerGenerateAccessTokenPost).toHaveBeenCalledExactlyOnceWith('at1', { name: 'Tablet', expiredMoment: null, isAllowedToModify: false, isAllowedToRetrieveSensitiveData: false });
    expect(component.generatedAccessToken?.value).toBe('opendms_0123');
    expect(component.accessTokens.map(accessToken => accessToken.id)).toEqual(['id1', 'id2', 'id3']);
    expect(component.name).toBe('');
  });

  it('should show the id together with the value of a generated access-token, so that the user can assign the value to an entry of the list', () => {
    // act
    component.generateAccessToken();
    fixture.detectChanges();

    // assert
    const element: HTMLElement = fixture.nativeElement;
    expect(element.querySelector<HTMLInputElement>('.generated-access-token-id input')?.value).toBe('id3');
    expect(element.querySelector<HTMLInputElement>('.generated-access-token-value input')?.value).toBe('opendms_0123');
  });

  it('should generate an access-token with the chosen permissions and reset the choice afterwards', () => {
    // arrange
    component.isAllowedToModify = true;
    component.isAllowedToRetrieveSensitiveData = true;

    // act
    component.generateAccessToken();

    // assert
    expect(userService.aPIV4UserControllerGenerateAccessTokenPost).toHaveBeenCalledExactlyOnceWith('at1', { name: null, expiredMoment: null, isAllowedToModify: true, isAllowedToRetrieveSensitiveData: true });
    expect(component.isAllowedToModify).toBe(false);
    expect(component.isAllowedToRetrieveSensitiveData).toBe(false);
  });

  it('should show the permissions of every access-token in the list', () => {
    // act
    const rows: string[] = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('tr.mat-mdc-row')).map(row => Array.from(row.querySelectorAll('td')).map(cell => cell.textContent?.trim()).slice(3, 5).join(','));

    // assert
    expect(rows).toEqual(['Yes,No', 'No,Yes']);
  });

  it('should generate an access-token without a name if the name is empty', () => {
    component.name = ' ';

    component.generateAccessToken();

    expect(userService.aPIV4UserControllerGenerateAccessTokenPost).toHaveBeenCalledExactlyOnceWith('at1', { name: null, expiredMoment: null, isAllowedToModify: false, isAllowedToRetrieveSensitiveData: false });
  });

  it('should delete an access-token', () => {
    component.deleteAccessToken(existingAccessTokens[0]);

    expect(userService.aPIV4UserControllerDeleteAccessTokenAccessTokenIdDelete).toHaveBeenCalledExactlyOnceWith('id1', 'at1');
    expect(component.accessTokens.map(accessToken => accessToken.id)).toEqual(['id2']);
  });

  it('should not show the value of a generated access-token anymore after it was deleted', () => {
    component.generateAccessToken();

    component.deleteAccessToken({ id: 'id3' });

    expect(component.generatedAccessToken).toBeNull();
  });
});

describe('toExpiredMoment', () => {
  it('should return null without a day', () => {
    expect(toExpiredMoment('')).toBeNull();
  });

  it('should return the beginning of the following day in the time-zone of the user, so that the given day is included', () => {
    expect(toExpiredMoment('2026-12-31')).toBe(new Date(2027, 0, 1).toISOString());
  });
});
