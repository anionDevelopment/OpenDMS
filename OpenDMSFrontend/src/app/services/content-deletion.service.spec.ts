import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { ContentDeletionService, reasonOfDeletionByUser } from './content-deletion.service';
import { StorageService } from './storage.service';

describe('ContentDeletionService', () => {
  let service: ContentDeletionService;
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: StorageService, useValue: { getAccessToken: () => 'accesstoken1' } },
      ]
    });
    service = TestBed.inject(ContentDeletionService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  it('should send the reason of the deletion as json, because the backend rejects a deletion without it', () => {
    // arrange
    let isDeleted = false;

    // act
    service.softDelete('folder1').subscribe(() => isDeleted = true);

    // assert
    const testRequest = httpTestingController.expectOne(request => request.method === 'DELETE' && request.url.endsWith('/API/v4/OpenDMSBackend/SoftDelete/folder1'));
    expect(testRequest.request.headers.get('Content-Type')).toBe('application/json');
    expect(testRequest.request.headers.get('X-AccessToken')).toBe('accesstoken1');
    expect(JSON.parse(testRequest.request.serializeBody() as string)).toBe(reasonOfDeletionByUser);
    testRequest.flush(null);
    expect(isDeleted).toBe(true);
    httpTestingController.verify();
  });
});
