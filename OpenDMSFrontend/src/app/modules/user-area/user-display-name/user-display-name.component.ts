import { Component, ChangeDetectionStrategy, Input } from '@angular/core';
import { NamesOfUser, getUserDisplayName } from './user-display-name';

/** Shows the display-name of a user. Every place of the user-interface which shows who a user is uses this component, so that a user is shown the same way everywhere. */
@Component({
  selector: 'app-user-display-name',
  standalone: false,
  templateUrl: './user-display-name.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
})
export class UserDisplayNameComponent {
  @Input() user: NamesOfUser | null | undefined = null;

  get displayName(): string {
    return getUserDisplayName(this.user);
  }
}
