import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProfilePictureComponent } from '../profile-picture/profile-picture.component';
import { UserProfilePictureService } from '../../../services/user-profile-picture.service';
import type { Mock } from 'vitest';
import { TimestampComponent } from '../timestamp/timestamp.component';
import { UserPreferencesService, defaultUserPreferences } from '../../../services/user-preferences.service';
import { ContainerOptionsService } from '../../../services/container-options.service';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { UserSettingsComponent } from './user-settings.component';
import { CommonModule } from '@angular/common';
import { MatDividerModule } from '@angular/material/divider';
import { MatMenuModule } from '@angular/material/menu';
import { MatTooltipModule } from '@angular/material/tooltip';
import { HomePageModule } from '../../home-page/home-page.module';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatButtonModule } from '@angular/material/button';
import { MatTabsModule } from '@angular/material/tabs';
import { UserService } from '../../../generated/open-dms-backend';
import { Router } from '@angular/router';
import { StorageService } from '../../../services/storage.service';
import { of } from 'rxjs';
import { UserIconComponent } from '../user-icon/user-icon.component';
import { UserDisplayNameComponent } from '../user-display-name/user-display-name.component';
import { Component, ChangeDetectionStrategy } from '@angular/core';
import { NgxDarkmodeToggleButtonComponent } from '@aniondev/ngx-darkmode-toggle-button';
import { NgxCultureSelectorComponent } from '@aniondev/ngx-culture-selector';

@Component({
  selector: 'app-user-area-container',
  standalone: false,
  changeDetection: ChangeDetectionStrategy.Eager,
  template: '<ng-content></ng-content>'
})
class MockUserAreaContainerComponent { }

//the tag-management is tested by its own testcases; here it is only replaced so that the settings-page can be rendered.
@Component({
  selector: 'app-tag-management',
  standalone: false,
  changeDetection: ChangeDetectionStrategy.Eager,
  template: ''
})
class MockTagManagementComponent { }

describe('UserSettingsComponent', () => {
  let component: UserSettingsComponent;
  let fixture: ComponentFixture<UserSettingsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        MatSelectModule,
        MatFormFieldModule,
        CommonModule,
        MatDividerModule,
        MatMenuModule,
        MatTooltipModule,
        HomePageModule,
        MatIconModule,
        MatSidenavModule,
        MatButtonModule,
        MatTabsModule,
        NgxDarkmodeToggleButtonComponent,
        NgxCultureSelectorComponent,
      ],
      declarations: [
        TimestampComponent,
        UserIconComponent,
        ProfilePictureComponent,
        UserDisplayNameComponent,
        MockUserAreaContainerComponent,
        MockTagManagementComponent,
        UserSettingsComponent,
      ],
      providers: [
        { provide: UserProfilePictureService, useValue: { getProfilePicture: () => of(null) } },
        {
          provide: UserPreferencesService,
          useValue: {
            getPreferences: () => of(defaultUserPreferences),
          }
        },
        {
          provide: ContainerOptionsService,
          useValue: {
            getContainerOptions: () => of([{ id: 'container1', path: ['Storage location', 'Folder'] }]),
          }
        },
        {
          provide: StorageService,
          useValue: {
            getAccessToken: () => "accesstoken1",
            hasAccessToken: () => false,
          }
        },
        {
          provide: UserService,
          useValue: {
            aPIV4UserControllerGetUserInformationGet: () => of({
              id: "id1",
              name: "admin",
              isAdmin: true,
            })
          }
        },
        {
          provide: Router,
          useValue: {
            url: 'user/settings'
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(UserSettingsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should store the chosen time-format together with the other preferences', () => {
    // arrange
    const userPreferencesService = TestBed.inject(UserPreferencesService) as unknown as { setPreferences: Mock };
    userPreferencesService.setPreferences = vi.fn().mockReturnValue(of(void 0));
    component.preferences = { timeFormat: 'Iso8601', defaultContainerId: 'container1' };

    // act
    component.timeFormatSelected('European');

    // assert
    expect(userPreferencesService.setPreferences).toHaveBeenCalledExactlyOnceWith({ timeFormat: 'European', defaultContainerId: 'container1' });
  });

  it('should store the chosen default-container together with the other preferences', () => {
    // arrange
    const userPreferencesService = TestBed.inject(UserPreferencesService) as unknown as { setPreferences: Mock };
    userPreferencesService.setPreferences = vi.fn().mockReturnValue(of(void 0));
    component.preferences = { timeFormat: 'American', defaultContainerId: null };

    // act
    component.defaultContainerSelected('container1');

    // assert
    expect(userPreferencesService.setPreferences).toHaveBeenCalledExactlyOnceWith({ timeFormat: 'American', defaultContainerId: 'container1' });
  });
});
