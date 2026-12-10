import { Component, ChangeDetectionStrategy } from '@angular/core';
import { UserService, UserStatisticsDTO } from '../../../generated/open-dms-backend';
import { StorageService } from '../../../services/storage.service';

@Component({
  selector: 'app-user-dashboard',
  standalone: false,
  templateUrl: './user-dashboard.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './user-dashboard.component.scss'
})
export class UserDashboardComponent {
  /** The figures about what the user can access; null until the backend delivered them. */
  statistics: UserStatisticsDTO | null = null;

  constructor(storageService: StorageService, userService: UserService) {
    userService.aPIV4UserControllerGetUserStatisticsGet(storageService.getAccessToken()).subscribe(statistics => {
      this.statistics = statistics;
    });
  }
}
