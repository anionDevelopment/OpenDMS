import { TestBed } from '@angular/core/testing';
import type { Mock } from 'vitest';
import { firstValueFrom, of } from 'rxjs';
import { ProfilePictureService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';
import { UserProfilePictureService } from './user-profile-picture.service';

describe('UserProfilePictureService', () => {
  let service: UserProfilePictureService;
  let getProfilePicture: Mock;
  let accessToken: string;

  beforeEach(() => {
    accessToken = 'accesstoken1';
    getProfilePicture = vi.fn().mockReturnValue(of({ pictureAsBase64: 'cGljdHVyZQ==', mimeType: 'image/png' }));
    TestBed.configureTestingModule({
      providers: [
        { provide: ProfilePictureService, useValue: { aPIV4ProfilePictureControllerGetProfilePictureGet: getProfilePicture } },
        { provide: StorageService, useValue: { getAccessToken: () => accessToken } },
      ]
    });
    service = TestBed.inject(UserProfilePictureService);
  });

  it('should deliver the picture of the backend as a data-url', async () => {
    // act
    const picture = await firstValueFrom(service.getProfilePicture('user1'));

    // assert
    expect(picture).toBe('data:image/png;base64,cGljdHVyZQ==');
    expect(getProfilePicture).toHaveBeenCalledExactlyOnceWith('accesstoken1', 'user1');
  });

  it('should deliver no picture when the backend has none', async () => {
    // arrange
    getProfilePicture.mockReturnValue(of({ pictureAsBase64: null, mimeType: null }));

    // act
    const picture = await firstValueFrom(service.getProfilePicture('user1'));

    // assert
    expect(picture).toBeNull();
  });

  it('should request the picture of a user only once per access-token', async () => {
    // arrange
    await firstValueFrom(service.getProfilePicture('user1'));

    // act
    await firstValueFrom(service.getProfilePicture('user1'));

    // assert
    expect(getProfilePicture).toHaveBeenCalledTimes(1);
  });

  it('should request the picture again after another login', async () => {
    // arrange
    await firstValueFrom(service.getProfilePicture('user1'));
    accessToken = 'accesstoken2';

    // act
    await firstValueFrom(service.getProfilePicture('user1'));

    // assert
    expect(getProfilePicture).toHaveBeenCalledTimes(2);
    expect(getProfilePicture).toHaveBeenLastCalledWith('accesstoken2', 'user1');
  });
});
