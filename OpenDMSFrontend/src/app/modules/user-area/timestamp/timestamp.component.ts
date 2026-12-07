import { Component, ChangeDetectionStrategy, Input } from '@angular/core';
import { formatTimestamp, toTimeFormat } from './time-format';

/**
 * Shows a timestamp in the format which the user prefers. Every place of the user-interface which shows a point in
 * time uses this component, so that a timestamp is shown the same way everywhere.
 *
 * The format is passed in and not looked up here, so that the component does not depend on a logged-in user. Without
 * a format (nobody is logged in, or the user did not choose one) the timestamp is shown as ISO 8601.
 */
@Component({
  selector: 'app-timestamp',
  standalone: false,
  templateUrl: './timestamp.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
})
export class TimestampComponent {
  /** The point in time as it is delivered by the backend (ISO 8601 with an offset). Nothing is shown without one. */
  @Input() timestamp: string | null | undefined = null;

  /** The format which the user prefers: "Iso8601", "American" or "European". */
  @Input() timeFormat: string | null | undefined = null;

  get formattedTimestamp(): string {
    if (!this.timestamp) {
      return '';
    }
    return formatTimestamp(new Date(this.timestamp), toTimeFormat(this.timeFormat));
  }
}
