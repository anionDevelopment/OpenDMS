import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { RequestSpinnerComponent } from './request-spinner.component';
import { PendingRequestsService } from '../../../services/pending-requests.service';

describe('RequestSpinnerComponent', () => {
  let fixture: ComponentFixture<RequestSpinnerComponent>;
  let pendingRequestsService: PendingRequestsService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MatProgressSpinnerModule],
      declarations: [RequestSpinnerComponent],
    }).compileComponents();
    pendingRequestsService = TestBed.inject(PendingRequestsService);
    fixture = TestBed.createComponent(RequestSpinnerComponent);
    fixture.detectChanges();
  });

  function getSpinner(): Element | null {
    return fixture.nativeElement.querySelector('mat-progress-spinner');
  }

  it('should show the spinner only while a request is pending', () => {
    // act & assert
    expect(getSpinner()).toBeNull();
    pendingRequestsService.onRequestStarted();
    fixture.detectChanges();
    expect(getSpinner()?.getAttribute('aria-label')).toBe('Please wait');
    pendingRequestsService.onRequestFinished();
    fixture.detectChanges();
    expect(getSpinner()).toBeNull();
  });
});
