import { Component, ChangeDetectionStrategy } from '@angular/core';
import { ProfilePictureService, UserService } from '../../../generated/open-dms-backend';
import { StorageService } from '../../../services/storage.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: false,
  templateUrl: './admin-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './admin-dashboard.component.scss'
})
export class AdminDashboardComponent {
  /** Whether somebody without an account is allowed to register one. */
  selfRegistrationIsEnabled = false;
  /** Whether the backend retrieves the profile-pictures of the users from Gravatar. */
  profilePicturesFromGravatarAreEnabled = false;

  constructor(private storageService: StorageService, private userService: UserService, private profilePictureService: ProfilePictureService) {
    this.profilePictureService.aPIV4ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet(this.storageService.getAccessToken()).subscribe(enabled => {
      this.profilePicturesFromGravatarAreEnabled = enabled;
    });
    this.userService.aPIV4UserControllerGetSelfRegistrationIsEnabledGet(this.storageService.getAccessToken()).subscribe(enabled => {
      this.selfRegistrationIsEnabled = enabled;
    });
  }

  onSelfRegistrationIsEnabledChanged(enabled: boolean): void {
    this.selfRegistrationIsEnabled = enabled;
    this.userService.aPIV4UserControllerSetSelfRegistrationIsEnabledPut(this.storageService.getAccessToken(), enabled).subscribe();
  }

  onProfilePicturesFromGravatarAreEnabledChanged(enabled: boolean): void {
    this.profilePicturesFromGravatarAreEnabled = enabled;
    this.profilePictureService.aPIV4ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut(this.storageService.getAccessToken(), enabled).subscribe();
  }
}
