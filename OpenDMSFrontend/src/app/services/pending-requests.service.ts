import { computed, Injectable, Signal, signal } from '@angular/core';

/** Knows whether the application is waiting for the response of at least one request. */
@Injectable({ providedIn: 'root' })
export class PendingRequestsService {

  private readonly amountOfPendingRequests = signal<number>(0);

  /** Whether at least one request was sent whose response did not arrive yet. */
  readonly requestIsPending: Signal<boolean> = computed(() => this.amountOfPendingRequests() > 0);

  onRequestStarted(): void {
    this.amountOfPendingRequests.update(amount => amount + 1);
  }

  /** Must be called exactly once for every started request, regardless of whether it succeeded, failed or was cancelled. */
  onRequestFinished(): void {
    this.amountOfPendingRequests.update(amount => amount - 1);
  }
}
