import { Component, ChangeDetectionStrategy, EventEmitter, Input, Output } from '@angular/core';

/**
 * Shows one setting of a user: its description, the control which changes it and the state of the setting.
 *
 * Every setting of a user is optional. A setting which the user did not choose shows which value applies
 * instead; a setting which the user chose offers to remove that choice again. The control itself is passed in
 * as content, because every setting has a control of its own.
 */
@Component({
  selector: 'app-user-setting',
  standalone: false,
  templateUrl: './user-setting.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './user-setting.component.scss'
})
export class UserSettingComponent {

  /** The description of the setting. */
  @Input({ required: true }) label!: string;

  /** Whether the user chose a value for the setting. */
  @Input({ required: true }) isSet!: boolean;

  /** The description of the value which applies as long as the user did not choose one. */
  @Input({ required: true }) defaultValue!: string;

  /** Emits when the user wants to remove the chosen value. */
  @Output() unset: EventEmitter<void> = new EventEmitter<void>();
}
