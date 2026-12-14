import { TestBed } from '@angular/core/testing';
import { firstValueFrom, of } from 'rxjs';
import type { Mock } from 'vitest';

import { UserPreferences, UserPreferencesService, defaultUserPreferences } from './user-preferences.service';
import { UserService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';

describe('UserPreferencesService', () => {
  let service: UserPreferencesService;
  let userServiceMock: { aPIV4UserControllerGetUserPreferencesGet: Mock, aPIV4UserControllerSetUserPreferencesPut: Mock };
  let storageServiceMock: { getAccessToken: Mock, hasAccessToken: Mock };

  beforeEach(() => {
    userServiceMock = {
      aPIV4UserControllerGetUserPreferencesGet: vi.fn().mockReturnValue(of({ timeFormat: 'American', defaultContainerId: 'container1', culture: 'de' })),
      aPIV4UserControllerSetUserPreferencesPut: vi.fn().mockReturnValue(of(null)),
    };
    storageServiceMock = {
      getAccessToken: vi.fn().mockReturnValue('accesstoken1'),
      hasAccessToken: vi.fn().mockReturnValue(true),
    };
    TestBed.configureTestingModule({
      providers: [
        { provide: UserService, useValue: userServiceMock },
        { provide: StorageService, useValue: storageServiceMock },
      ]
    });
    service = TestBed.inject(UserPreferencesService);
  });

  it('should provide the default-preferences without asking the backend when nobody is logged in', async () => {
    // arrange
    storageServiceMock.hasAccessToken.mockReturnValue(false);

    // act
    const preferences: UserPreferences = await firstValueFrom(service.getPreferences());

    // assert
    expect(preferences).toEqual(defaultUserPreferences);
    expect(userServiceMock.aPIV4UserControllerGetUserPreferencesGet).not.toHaveBeenCalled();
  });

  it('should load the preferences of the logged-in user only once', async () => {
    // act
    await firstValueFrom(service.getPreferences());
    const preferences: UserPreferences = await firstValueFrom(service.getPreferences());

    // assert
    expect(preferences).toEqual({ timeFormat: 'American', defaultContainerId: 'container1', culture: 'de' });
    expect(userServiceMock.aPIV4UserControllerGetUserPreferencesGet).toHaveBeenCalledTimes(1);
  });

  it('should treat a time-format which the application does not know as not chosen', async () => {
    // arrange
    userServiceMock.aPIV4UserControllerGetUserPreferencesGet.mockReturnValue(of({ timeFormat: 'Unknown', defaultContainerId: null }));

    // act
    const preferences: UserPreferences = await firstValueFrom(service.getPreferences());

    // assert
    expect(preferences).toEqual({ timeFormat: null, defaultContainerId: null, culture: null });
  });

  it('should store changed preferences in the backend and inform the subscribers about them', async () => {
    // arrange
    const receivedPreferences: UserPreferences[] = [];
    service.getPreferences().subscribe(preferences => receivedPreferences.push(preferences));

    // act
    await firstValueFrom(service.setPreferences({ timeFormat: 'European', defaultContainerId: null, culture: null }));

    // assert
    expect(userServiceMock.aPIV4UserControllerSetUserPreferencesPut).toHaveBeenCalledExactlyOnceWith('accesstoken1', { timeFormat: 'European', defaultContainerId: null, culture: null });
    expect(receivedPreferences[receivedPreferences.length - 1]).toEqual({ timeFormat: 'European', defaultContainerId: null, culture: null });
  });

  it('should load the preferences again when another user logged in', async () => {
    // arrange
    await firstValueFrom(service.getPreferences());
    storageServiceMock.getAccessToken.mockReturnValue('accesstoken2');
    userServiceMock.aPIV4UserControllerGetUserPreferencesGet.mockReturnValue(of({ timeFormat: 'European', defaultContainerId: null }));

    // act
    const preferences: UserPreferences = await firstValueFrom(service.getPreferences());

    // assert
    expect(preferences).toEqual({ timeFormat: 'European', defaultContainerId: null, culture: null });
    expect(userServiceMock.aPIV4UserControllerGetUserPreferencesGet).toHaveBeenCalledTimes(2);
  });
});
