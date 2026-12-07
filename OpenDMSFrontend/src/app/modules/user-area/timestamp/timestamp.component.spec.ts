import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TimestampComponent } from './timestamp.component';
import { formatTimestamp } from './time-format';

describe('TimestampComponent', () => {
  let component: TimestampComponent;
  let fixture: ComponentFixture<TimestampComponent>;
  const timestamp = '2026-12-07T14:05:09+01:00';

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [
        TimestampComponent,
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(TimestampComponent);
    component = fixture.componentInstance;
  });

  it('should show the timestamp in the given format', () => {
    // arrange
    component.timestamp = timestamp;
    component.timeFormat = 'European';

    // act
    fixture.detectChanges();

    // assert
    expect(fixture.nativeElement.textContent).toBe(formatTimestamp(new Date(timestamp), 'European'));
  });

  it('should show the timestamp as ISO 8601 when no format is given', () => {
    // arrange
    component.timestamp = timestamp;
    component.timeFormat = null;

    // act
    fixture.detectChanges();

    // assert
    expect(fixture.nativeElement.textContent).toBe(formatTimestamp(new Date(timestamp), 'Iso8601'));
  });

  it('should show nothing without a timestamp', () => {
    // arrange
    component.timestamp = null;

    // act
    fixture.detectChanges();

    // assert
    expect(fixture.nativeElement.textContent).toBe('');
  });
});
