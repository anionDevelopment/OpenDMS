import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProfilePictureComponent } from '../profile-picture/profile-picture.component';
import { UserProfilePictureService } from '../../../services/user-profile-picture.service';

import { UserIconComponent } from './user-icon.component';
import { UserDataService } from '../../../services/user-data.service';
import { UserService } from '../../../generated/open-dms-backend';
import { of } from 'rxjs';
import { UserDisplayNameComponent } from '../user-display-name/user-display-name.component';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';

describe('UserIconComponent', () => {
  let component: UserIconComponent;
  let fixture: ComponentFixture<UserIconComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        MatIconModule,
        MatMenuModule,
        MatTooltipModule,
      ],
      declarations: [
        UserIconComponent,
        ProfilePictureComponent,
        UserDisplayNameComponent,
      ],
      providers: [
        { provide: UserProfilePictureService, useValue: { getProfilePicture: () => of(null) } },
        {
          provide: UserDataService,
          useValue: {
            getUserId: () => of("1"),
            getNamesOfUser: () => of({ name: "username" }),
          }
        },
        {
          provide: UserService,
          useValue: {}
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(UserIconComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
