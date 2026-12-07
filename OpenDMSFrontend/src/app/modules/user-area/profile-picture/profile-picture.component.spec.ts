import { ComponentFixture, TestBed } from '@angular/core/testing';
import type { Mock } from 'vitest';
import { of } from 'rxjs';
import { MatIconModule } from '@angular/material/icon';
import { ProfilePictureComponent } from './profile-picture.component';
import { UserProfilePictureService } from '../../../services/user-profile-picture.service';

describe('ProfilePictureComponent', () => {
  const picture = 'data:image/png;base64,cGljdHVyZQ==';
  let fixture: ComponentFixture<ProfilePictureComponent>;
  let getProfilePicture: Mock;

  beforeEach(async () => {
    getProfilePicture = vi.fn().mockReturnValue(of(picture));
    await TestBed.configureTestingModule({
      imports: [
        MatIconModule,
      ],
      declarations: [
        ProfilePictureComponent,
      ],
      providers: [
        { provide: UserProfilePictureService, useValue: { getProfilePicture: getProfilePicture } },
      ]
    }).compileComponents();
    fixture = TestBed.createComponent(ProfilePictureComponent);
  });

  it('should show the picture of the user when one is available', () => {
    // act
    fixture.componentRef.setInput('userId', 'user1');
    fixture.detectChanges();

    // assert
    expect(getProfilePicture).toHaveBeenCalledExactlyOnceWith('user1');
    expect(fixture.nativeElement.querySelector('img.profile-picture').getAttribute('src')).toBe(picture);
    expect(fixture.nativeElement.querySelector('mat-icon')).toBeNull();
  });

  it('should show the pictogram when no picture is available', () => {
    // arrange
    getProfilePicture.mockReturnValue(of(null));

    // act
    fixture.componentRef.setInput('userId', 'user1');
    fixture.detectChanges();

    // assert
    expect(fixture.nativeElement.querySelector('img')).toBeNull();
    expect(fixture.nativeElement.querySelector('mat-icon').textContent).toContain('account_circle');
  });

  it('should show the pictogram and request nothing as long as the user is unknown', () => {
    // act
    fixture.componentRef.setInput('userId', null);
    fixture.detectChanges();

    // assert
    expect(getProfilePicture).not.toHaveBeenCalled();
    expect(fixture.nativeElement.querySelector('mat-icon')).not.toBeNull();
  });
});
