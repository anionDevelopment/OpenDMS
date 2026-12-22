import { ComponentFixture, TestBed } from '@angular/core/testing';
import type { Mock } from 'vitest';

import { UserDashboardComponent } from './user-dashboard.component';
import { of } from 'rxjs';
import { HomePageModule } from '../../home-page/home-page.module';
import { Component, ChangeDetectionStrategy } from '@angular/core';
import { UserService } from '../../../generated/open-dms-backend';
import { StorageService } from '../../../services/storage.service';

@Component({
  selector: 'app-user-area-container',
  standalone: false,
  changeDetection: ChangeDetectionStrategy.Eager,
  template: '<span>app-user-area-container-mock</span><ng-content></ng-content>'
})
class MockUserAreaContainerComponent { }

describe('UserDashboardComponent', () => {
  let component: UserDashboardComponent;
  let fixture: ComponentFixture<UserDashboardComponent>;
  let getUserStatistics: Mock;

  beforeEach(async () => {
    getUserStatistics = vi.fn().mockReturnValue(of({ amountOfAccessibleDocuments: 128, amountOfAccessibleStorageLocations: 4, amountOfOwnedStorageLocations: 2 }));
    await TestBed.configureTestingModule({
      imports: [
        HomePageModule,
      ],
      declarations: [
        MockUserAreaContainerComponent,
        UserDashboardComponent,
      ],
      providers: [
        {
          provide: UserService,
          useValue: {
            aPIV4UserControllerGetUserStatisticsGet: getUserStatistics,
          }
        },
        {
          provide: StorageService,
          useValue: {
            getAccessToken: () => 'accesstoken1',
            hasAccessToken: () => false,
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(UserDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show how many documents and storage-locations the user can access and how many storage-locations the user owns', () => {
    // act
    const element: HTMLElement = fixture.nativeElement;

    // assert
    expect(getUserStatistics).toHaveBeenCalledExactlyOnceWith('accesstoken1');
    expect(element.querySelector('.accessible-documents')?.textContent).toBe('128');
    expect(element.querySelector('.accessible-storage-locations')?.textContent).toBe('4');
    expect(element.querySelector('.owned-storage-locations')?.textContent).toBe('2');
  });

  it('should not greet the user anymore', () => {
    // act
    const renderedText: string = fixture.nativeElement.textContent;

    // assert
    expect(renderedText).not.toContain('Hello');
  });
});
