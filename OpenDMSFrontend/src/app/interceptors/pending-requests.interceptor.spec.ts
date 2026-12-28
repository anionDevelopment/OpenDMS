import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { pendingRequestsInterceptor } from './pending-requests.interceptor';
import { PendingRequestsService } from '../services/pending-requests.service';

describe('pendingRequestsInterceptor', () => {
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;
  let pendingRequestsService: PendingRequestsService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([pendingRequestsInterceptor])),
        provideHttpClientTesting(),
      ]
    });
    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    pendingRequestsService = TestBed.inject(PendingRequestsService);
  });

  it('should report a request as pending until its response arrives', () => {
    // arrange
    expect(pendingRequestsService.requestIsPending()).toBe(false);

    // act & assert
    httpClient.delete('/folder1').subscribe();
    expect(pendingRequestsService.requestIsPending()).toBe(true);
    httpTestingController.expectOne('/folder1').flush(null);
    expect(pendingRequestsService.requestIsPending()).toBe(false);
  });

  it('should report a pending request as long as one of multiple requests is pending', () => {
    // act & assert
    httpClient.get('/first').subscribe();
    httpClient.get('/second').subscribe();
    httpTestingController.expectOne('/first').flush(null);
    expect(pendingRequestsService.requestIsPending()).toBe(true);
    httpTestingController.expectOne('/second').flush(null);
    expect(pendingRequestsService.requestIsPending()).toBe(false);
  });

  it('should not report a failed request as pending', () => {
    // act
    httpClient.delete('/folder1').subscribe({ error: () => void 0 });
    httpTestingController.expectOne('/folder1').flush(null, { status: 400, statusText: 'Bad Request' });

    // assert
    expect(pendingRequestsService.requestIsPending()).toBe(false);
  });

  it('should not report a cancelled request as pending', () => {
    // act
    httpClient.get('/folder1').subscribe().unsubscribe();

    // assert
    expect(pendingRequestsService.requestIsPending()).toBe(false);
  });
});
