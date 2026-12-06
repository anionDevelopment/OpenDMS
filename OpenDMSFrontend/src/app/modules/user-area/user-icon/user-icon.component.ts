import { Component, ChangeDetectionStrategy } from '@angular/core';
import { UserDataService } from '../../../services/user-data.service';
import { UserService } from '../../../generated/open-dms-backend';
import { StorageService } from '../../../services/storage.service';
import { Router } from '@angular/router';
import { NamesOfUser, getUserDisplayName } from '../user-display-name/user-display-name';

@Component({
  selector: 'app-user-icon',
  standalone: false,
  templateUrl: './user-icon.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './user-icon.component.scss'
})
export class UserIconComponent {
  userId: string | null = null;
  namesOfUser: NamesOfUser | null = null;
  constructor(private userDataService: UserDataService, private storageService: StorageService, private router: Router, private userService: UserService) {
    userDataService.getUserId().subscribe(userId => {
      this.userId = userId;
    });
    userDataService.getNamesOfUser().subscribe(namesOfUser => {
      this.namesOfUser = namesOfUser;
    });
  }
  /** The display-name as a text, for the places which take a text and can not contain a component (the tooltip). */
  get userDisplayName(): string {
    return getUserDisplayName(this.namesOfUser);
  }
  logout() {
    this.userService.aPIV4UserControllerLogoutPut(this.storageService.getAccessToken()).subscribe(() => {
      this.userDataService.unloadUserData();
      this.router.navigate(['']);
    });
  }
}
