import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserDashboardComponent } from './user-dashboard.component';
import { UserDataService } from '../../../services/user-data.service';
import { of } from 'rxjs';
import { UserDisplayNameComponent } from '../user-display-name/user-display-name.component';
import { HomePageModule } from '../../home-page/home-page.module';
import { Component, ChangeDetectionStrategy } from '@angular/core';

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

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [
        HomePageModule,
      ],
      declarations: [
        MockUserAreaContainerComponent,
        UserDashboardComponent,
        UserDisplayNameComponent,
      ],
      providers: [
        {
          provide: UserDataService,
          useValue: {
            getNamesOfUser: () => of({ name: "username" }),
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

  it('should separate the greeting from the display-name of the user by a space', () => {
    // act
    const renderedText: string = fixture.nativeElement.textContent;

    // assert
    expect(renderedText).toContain('Hello username');
  });
});
