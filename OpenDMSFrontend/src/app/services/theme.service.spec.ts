import { TestBed } from '@angular/core/testing';
import { signal, WritableSignal } from '@angular/core';
import { of } from 'rxjs';
import type { Mock } from 'vitest';
import { NgxDarkmodeService, ThemeMode } from '@aniondev/ngx-darkmode-toggle-button';

import { ThemeService } from './theme.service';
import { UserService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';

describe('ThemeService', () => {
  let service: ThemeService;
  let mode: WritableSignal<ThemeMode>;
  let userServiceMock: { aPIV4UserControllerGetThemeGet: Mock, aPIV4UserControllerSetThemePut: Mock };

  beforeEach(() => {
    mode = signal<ThemeMode>('system');
    userServiceMock = {
      aPIV4UserControllerGetThemeGet: vi.fn().mockReturnValue(of({ value: null })),
      aPIV4UserControllerSetThemePut: vi.fn().mockReturnValue(of(null)),
    };
    TestBed.configureTestingModule({
      providers: [
        { provide: NgxDarkmodeService, useValue: { mode: mode } },
        { provide: UserService, useValue: userServiceMock },
        { provide: StorageService, useValue: { getAccessToken: () => 'accesstoken1', hasAccessToken: () => true } },
      ]
    });
    service = TestBed.inject(ThemeService);
  });

  it('should apply the default without storing it when the user did not choose a color-scheme', () => {
    // act
    service.loadModeOfUser();
    TestBed.tick();

    // assert
    expect(service.modeOfUser()).toBeNull();
    expect(mode()).toBe('system');
    expect(userServiceMock.aPIV4UserControllerSetThemePut).not.toHaveBeenCalled();
  });

  it('should apply the color-scheme which the user chose without storing it again', () => {
    // arrange
    userServiceMock.aPIV4UserControllerGetThemeGet.mockReturnValue(of({ value: 'dark' }));

    // act
    service.loadModeOfUser();
    TestBed.tick();

    // assert
    expect(service.modeOfUser()).toBe('dark');
    expect(mode()).toBe('dark');
    expect(userServiceMock.aPIV4UserControllerSetThemePut).not.toHaveBeenCalled();
  });

  it('should store a color-scheme which the user chooses', () => {
    // arrange
    service.loadModeOfUser();
    TestBed.tick();

    // act
    mode.set('light');
    TestBed.tick();

    // assert
    expect(service.modeOfUser()).toBe('light');
    expect(userServiceMock.aPIV4UserControllerSetThemePut).toHaveBeenCalledExactlyOnceWith('accesstoken1', { value: 'light' });
  });

  it('should remove the color-scheme of the user and apply the default when it is unset', () => {
    // arrange
    userServiceMock.aPIV4UserControllerGetThemeGet.mockReturnValue(of({ value: 'dark' }));
    service.loadModeOfUser();
    TestBed.tick();

    // act
    service.unsetModeOfUser();
    TestBed.tick();

    // assert
    expect(service.modeOfUser()).toBeNull();
    expect(mode()).toBe('system');
    expect(userServiceMock.aPIV4UserControllerSetThemePut).toHaveBeenCalledExactlyOnceWith('accesstoken1', { value: null });
  });
});
