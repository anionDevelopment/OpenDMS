import { defaultTimeFormat, formatTimestamp, toTimeFormat } from './time-format';

describe('time-format', () => {
  //the timestamps are built from local values, so the expected texts do not depend on the time-zone the testcases run in. Only the offset does, so it is checked by its form.
  const afternoon: Date = new Date(2026, 11, 7, 14, 5, 9);
  const offsetPattern = '[+-]\\d{2}:\\d{2}';

  it('should format ISO 8601 as year-month-day and a 24-hour-time with seconds and the offset', () => {
    expect(formatTimestamp(afternoon, 'Iso8601')).toMatch(new RegExp(`^2026-12-07 14:05:09 ${offsetPattern}$`));
  });

  it('should format the american format as month/day/year and a 12-hour-time with the offset', () => {
    expect(formatTimestamp(afternoon, 'American')).toMatch(new RegExp(`^12/07/2026 02:05 PM ${offsetPattern}$`));
  });

  it('should format the european format as day.month.year and a 24-hour-time with the offset', () => {
    expect(formatTimestamp(afternoon, 'European')).toMatch(new RegExp(`^07\\.12\\.2026 14:05 ${offsetPattern}$`));
  });

  it('should show midnight and noon as 12 in the american format', () => {
    expect(formatTimestamp(new Date(2026, 0, 2, 0, 30, 0), 'American')).toMatch(new RegExp(`^01/02/2026 12:30 AM ${offsetPattern}$`));
    expect(formatTimestamp(new Date(2026, 0, 2, 12, 30, 0), 'American')).toMatch(new RegExp(`^01/02/2026 12:30 PM ${offsetPattern}$`));
  });

  it('should show the offset of the time-zone of the device', () => {
    // arrange
    const offsetInMinutes: number = -afternoon.getTimezoneOffset();
    const hours: string = String(Math.floor(Math.abs(offsetInMinutes) / 60)).padStart(2, '0');
    const minutes: string = String(Math.abs(offsetInMinutes) % 60).padStart(2, '0');

    // act
    const formattedTimestamp: string = formatTimestamp(afternoon, 'Iso8601');

    // assert
    expect(formattedTimestamp.endsWith(` ${offsetInMinutes < 0 ? '-' : '+'}${hours}:${minutes}`)).toBe(true);
  });

  it('should take a known format as it is and replace everything else by the default-format', () => {
    expect(toTimeFormat('European')).toBe('European');
    expect(toTimeFormat('unknown')).toBe(defaultTimeFormat);
    expect(toTimeFormat(null)).toBe(defaultTimeFormat);
    expect(toTimeFormat(undefined)).toBe(defaultTimeFormat);
    expect(defaultTimeFormat).toBe('Iso8601');
  });
});
