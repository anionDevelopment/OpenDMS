import { Injectable } from '@angular/core';
import { Observable, map, shareReplay } from 'rxjs';
import { ProfilePictureService } from '../generated/open-dms-backend';
import { StorageService } from './storage.service';

/**
 * Provides the profile-pictures of users. A picture always comes from the backend, which delivers it out of its database;
 * the application never contacts a profile-picture-provider itself.
 */
@Injectable({
  providedIn: 'root'
})
export class UserProfilePictureService {
  /* The pictures which were requested already, so that a user who is shown at several places is requested once per access-token. */
  private readonly pictures = new Map<string, Observable<string | null>>();
  private accessTokenOfPictures: string | null = null;

  constructor(private profilePictureService: ProfilePictureService, private storageService: StorageService) {
  }

  /** Returns the profile-picture of the given user as a data-url, or null if the backend has no picture for that user. */
  getProfilePicture(userId: string): Observable<string | null> {
    const accessToken = this.storageService.getAccessToken();
    if (this.accessTokenOfPictures !== accessToken) {
      this.pictures.clear();
      this.accessTokenOfPictures = accessToken;
    }
    let picture = this.pictures.get(userId);
    if (picture === undefined) {
      picture = this.profilePictureService.aPIV4ProfilePictureControllerGetProfilePictureGet(accessToken, userId).pipe(
        map(profilePicture => profilePicture.pictureAsBase64 && profilePicture.mimeType ? `data:${profilePicture.mimeType};base64,${profilePicture.pictureAsBase64}` : null),
        shareReplay(1),
      );
      this.pictures.set(userId, picture);
    }
    return picture;
  }
}
