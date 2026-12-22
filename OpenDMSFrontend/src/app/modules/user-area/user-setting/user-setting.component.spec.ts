import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatButtonModule } from '@angular/material/button';
import { UserSettingComponent } from './user-setting.component';

describe('UserSettingComponent', () => {
  let component: UserSettingComponent;
  let fixture: ComponentFixture<UserSettingComponent>;

  function render(isSet: boolean): HTMLElement {
    fixture.componentRef.setInput('label', 'Time format');
    fixture.componentRef.setInput('isSet', isSet);
    fixture.componentRef.setInput('defaultValue', 'ISO 8601');
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MatButtonModule],
      declarations: [UserSettingComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(UserSettingComponent);
    component = fixture.componentInstance;
  });

  it('should show which value applies and no way to remove a value when the setting is not set', () => {
    // act
    const element: HTMLElement = render(false);

    // assert
    expect(element.querySelector('.setting-label')?.textContent).toBe('Time format');
    expect(element.querySelector('.setting-default')?.textContent).toContain('ISO 8601');
    expect(element.querySelector('.setting-unset')).toBeNull();
  });

  it('should offer to remove the value and show no default when the setting is set', () => {
    // arrange
    const unset = vi.fn();
    component.unset.subscribe(unset);

    // act
    const element: HTMLElement = render(true);
    (element.querySelector('.setting-unset') as HTMLButtonElement).click();

    // assert
    expect(element.querySelector('.setting-default')).toBeNull();
    expect(unset).toHaveBeenCalledTimes(1);
  });
});
