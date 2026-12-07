import { ComponentFixture, TestBed } from '@angular/core/testing';
import { UsersListComponent } from './users-list.component';
import { FrameWorkComponent } from '../../home-page/frame-work/frame-work.component';
import { AdminAreaContainerComponent } from '../admin-area-container/admin-area-container.component';
import { CommonModule } from '@angular/common';
import { HomePageModule } from '../../home-page/home-page.module';
import { NoopAnimationsModule } from '@angular/platform-browser/animations';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDividerModule } from '@angular/material/divider';
import { MatCardModule } from '@angular/material/card';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { AdminDashboardComponent } from '../admin-dashboard/admin-dashboard.component';
import { Router } from '@angular/router';
import { provideHttpClient, withXhr } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { StorageService } from '../../../services/storage.service';
import { UserDisplayNameComponent } from '../../user-area/user-display-name/user-display-name.component';

describe('UsersListComponent', () => {
  let component: UsersListComponent;
  let fixture: ComponentFixture<UsersListComponent>;

  beforeEach(async () => {
    new StorageService().setAccessToken('test-access-token');
    await TestBed.configureTestingModule({
      imports: [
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
        UsersListComponent,
        UserDisplayNameComponent,
      ],
      providers: [
        {
          provide: Router,
          useValue: {
            url: "admin/dashboard",
          },
        },
        provideHttpClient(withXhr()),
        provideHttpClientTesting(),
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(UsersListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    new StorageService().removeAccessToken();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should list every user with its group-memberships when the backend delivers the roles as a list', () => {
    // arrange: the backend serializes the roles as a list, even though the generated type declares a set.
    component.allRoles = ['Administrators', 'Users'];
    component.users = [
      { id: '1', name: 'jane', roles: ['Administrators', 'Users'] as unknown as Set<string> },
      { id: '2', name: 'john', roles: ['Users'] as unknown as Set<string> },
    ];

    // act
    fixture.detectChanges();

    // assert
    const rows: HTMLTableRowElement[] = Array.from(fixture.nativeElement.querySelectorAll('.users-table tbody tr'));
    const checkedBoxesPerRow: boolean[][] = rows.map(row => Array.from(row.querySelectorAll('input')).map(checkbox => checkbox.checked));
    expect(rows.map(row => row.cells[0].textContent!.trim())).toEqual(['jane', 'john']);
    expect(checkedBoxesPerRow).toEqual([[true, true], [false, true]]);
  });
});
