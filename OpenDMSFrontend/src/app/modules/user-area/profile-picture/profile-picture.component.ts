import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import { Observable, of } from 'rxjs';
import { UserProfilePictureService } from '../../../services/user-profile-picture.service';

/** Shows the profile-picture of a user, or the pictogram of a user when no picture is available for that user. */
@Component({
  selector: 'app-profile-picture',
  standalone: false,
  templateUrl: './profile-picture.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './profile-picture.component.scss'
})
export class ProfilePictureComponent {
  /** The picture as a data-url; null as long as the user is unknown and when no picture is available. */
  picture$: Observable<string | null> = of(null);

  constructor(private userProfilePictureService: UserProfilePictureService) {
  }

  /** The id of the user whose profile-picture is shown. */
  @Input()
  set userId(userId: string | null) {
    this.picture$ = userId === null ? of(null) : this.userProfilePictureService.getProfilePicture(userId);
  }
}
