import { ComponentFixture, TestBed } from '@angular/core/testing';
import type { Mock } from 'vitest';
import { of } from 'rxjs';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { ProfilePictureService, UserService } from '../../../generated/open-dms-backend';
import { StorageService } from '../../../services/storage.service';

import { AdminDashboardComponent } from './admin-dashboard.component';
import { FrameWorkComponent } from '../../home-page/frame-work/frame-work.component';
import { AdminAreaContainerComponent } from '../admin-area-container/admin-area-container.component';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { HomePageModule } from '../../home-page/home-page.module';

describe('AdminDashboardComponent', () => {
  let component: AdminDashboardComponent;
  let fixture: ComponentFixture<AdminDashboardComponent>;

  let userServiceMock: { aPIV4UserControllerGetSelfRegistrationIsEnabledGet: Mock, aPIV4UserControllerSetSelfRegistrationIsEnabledPut: Mock };

  let profilePictureServiceMock: { aPIV4ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet: Mock, aPIV4ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut: Mock };

  beforeEach(async () => {
    profilePictureServiceMock = {
      aPIV4ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet: vi.fn().mockReturnValue(of(true)),
      aPIV4ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut: vi.fn().mockReturnValue(of(null)),
    };
    userServiceMock = {
      aPIV4UserControllerGetSelfRegistrationIsEnabledGet: vi.fn().mockReturnValue(of(true)),
      aPIV4UserControllerSetSelfRegistrationIsEnabledPut: vi.fn().mockReturnValue(of(null)),
    };
    await TestBed.configureTestingModule({
      imports: [
        MatCheckboxModule,
        CommonModule,
        HomePageModule,
        NoopAnimationsModule,
        ReactiveFormsModule,
        FormsModule,
        MatFormFieldModule,
        MatDividerModule,
        MatCardModule,
        MatInputModule,
        MatButtonModule,
        MatIconModule,
      ],
      declarations: [
        FrameWorkComponent,
        AdminAreaContainerComponent,
        AdminDashboardComponent,
      ],
      providers: [
        {
          provide: UserService,
          useValue: userServiceMock,
        },
        {
          provide: ProfilePictureService,
          useValue: profilePictureServiceMock,
        },
        {
          provide: StorageService,
          useValue: {
            getAccessToken: () => 'accesstoken1',
            hasAccessToken: () => false,
          }
        },
        {
          provide: Router,
          useValue: {
            url: "admin/dashboard",
          },
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show whether self-registration is enabled', () => {
    // assert
    expect(component.selfRegistrationIsEnabled).toBe(true);
    expect(fixture.nativeElement.querySelector('.self-registration input').checked).toBe(true);
  });

  it('should store a change of the self-registration in the backend', () => {
    // act
    component.onSelfRegistrationIsEnabledChanged(false);

    // assert
    expect(component.selfRegistrationIsEnabled).toBe(false);
    expect(userServiceMock.aPIV4UserControllerSetSelfRegistrationIsEnabledPut).toHaveBeenCalledExactlyOnceWith('accesstoken1', false);
  });

  it('should show whether the profile-pictures are retrieved from Gravatar', () => {
    // assert
    expect(component.profilePicturesFromGravatarAreEnabled).toBe(true);
    expect(fixture.nativeElement.querySelector('.profile-pictures-from-gravatar input').checked).toBe(true);
  });

  it('should store a change of the retrieval of profile-pictures from Gravatar in the backend', () => {
    // act
    component.onProfilePicturesFromGravatarAreEnabledChanged(false);

    // assert
    expect(component.profilePicturesFromGravatarAreEnabled).toBe(false);
    expect(profilePictureServiceMock.aPIV4ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut).toHaveBeenCalledExactlyOnceWith('accesstoken1', false);
  });
});
