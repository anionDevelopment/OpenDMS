import { ChangeDetectionStrategy, Component, inject, Signal } from '@angular/core';
import { PendingRequestsService } from '../../../services/pending-requests.service';

/**
 * Shows a spinner as long as the application is waiting for the response of a request, so that the user sees that something is happening.
 *
 * It is part of the root of the application and reacts to every request, so a component which sends a request does not have to do anything for it.
 */
@Component({
  selector: 'app-request-spinner',
  standalone: false,
  templateUrl: './request-spinner.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './request-spinner.component.scss'
})
export class RequestSpinnerComponent {
  readonly requestIsPending: Signal<boolean> = inject(PendingRequestsService).requestIsPending;
}
