import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { finalize } from 'rxjs';
import { PendingRequestsService } from '../services/pending-requests.service';

/** Reports every request to the {@link PendingRequestsService}, so that the user sees that the application is waiting without any component having to care about it. */
export const pendingRequestsInterceptor: HttpInterceptorFn = (req, next) => {
  const pendingRequestsService: PendingRequestsService = inject(PendingRequestsService);
  pendingRequestsService.onRequestStarted();
  return next(req).pipe(finalize(() => pendingRequestsService.onRequestFinished()));
};
